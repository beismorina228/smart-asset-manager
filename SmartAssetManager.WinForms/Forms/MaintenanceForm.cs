using System.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class MaintenanceForm : ModuleFormBase
{
    private readonly ComboBox _assetComboBox;
    private readonly ComboBox _reportedByComboBox;
    private readonly TextBox _problemDescriptionTextBox;
    private readonly ComboBox _priorityComboBox;
    private readonly ComboBox _statusComboBox;
    private readonly DateTimePicker _openDatePicker;
    private readonly DateTimePicker _resolvedDatePicker;
    private readonly NumericUpDown _repairCostNumeric;
    private readonly TextBox _resolutionNotesTextBox;
    private readonly TextBox _searchTextBox;
    private readonly ComboBox _statusFilterComboBox;
    private readonly ComboBox _priorityFilterComboBox;
    private readonly DataGridView _grid;
    private int _selectedTicketId;

    public MaintenanceForm(ServiceRegistry services)
        : base(services, "Maintenance", "Manage repair tickets, servicing progress, and maintenance costs professionally.")
    {
        var refreshButton = new Button { Text = "Refresh" };
        UiTheme.ApplySecondaryButton(refreshButton);
        refreshButton.Click += (_, _) => LoadTickets();
        HeaderActions.Controls.Add(refreshButton);

        var workspace = CreateWorkspace(450);
        BodyPanel.Controls.Add(workspace);

        var editorCard = CreateSectionCard(
            "Maintenance Ticket",
            "Track reported faults, priorities, repair status, and costs for every affected asset.",
            out var editorBody);
        workspace.Controls.Add(editorCard, 0, 0);

        var editorScroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent
        };
        editorBody.Controls.Add(editorScroll);

        var editorLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        editorScroll.Controls.Add(editorLayout);

        var helperLabel = UiTheme.CreateSmallLabel("Problem description is required. Repair cost cannot be negative, and resolved tickets can capture a close date.");
        helperLabel.Margin = new Padding(0, 0, 0, 12);

        _assetComboBox = new ComboBox();
        _reportedByComboBox = new ComboBox();
        _problemDescriptionTextBox = new TextBox
        {
            Multiline = true,
            Height = 100,
            ScrollBars = ScrollBars.Vertical,
            PlaceholderText = "Describe the issue, failure pattern, or reported problem..."
        };
        _priorityComboBox = new ComboBox();
        _priorityComboBox.Items.AddRange(OptionLists.MaintenancePriorities.Cast<object>().ToArray());
        _priorityComboBox.SelectedIndex = 1;
        _statusComboBox = new ComboBox();
        _statusComboBox.Items.AddRange(OptionLists.MaintenanceStatuses.Cast<object>().ToArray());
        _statusComboBox.SelectedIndex = 0;
        _openDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        _resolvedDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, Enabled = false };
        _statusComboBox.SelectedIndexChanged += (_, _) => _resolvedDatePicker.Enabled = string.Equals(_statusComboBox.SelectedItem?.ToString(), "Resolved", StringComparison.OrdinalIgnoreCase);
        _repairCostNumeric = new NumericUpDown { DecimalPlaces = 2, Maximum = 100000, Minimum = 0, Increment = 25, ThousandsSeparator = true };
        _resolutionNotesTextBox = new TextBox
        {
            Multiline = true,
            Height = 94,
            ScrollBars = ScrollBars.Vertical,
            PlaceholderText = "Repair notes, parts replaced, or completion summary..."
        };

        var fieldsGrid = CreateFormGrid(2);
        AddFullWidthField(fieldsGrid, helperLabel, 0);
        AddFieldRow(fieldsGrid, 1,
            UiTheme.CreateFieldPanel("Asset", _assetComboBox),
            UiTheme.CreateFieldPanel("Reported By", _reportedByComboBox));
        AddFieldRow(fieldsGrid, 2,
            UiTheme.CreateFieldPanel("Priority", _priorityComboBox),
            UiTheme.CreateFieldPanel("Ticket Status", _statusComboBox));
        AddFieldRow(fieldsGrid, 3,
            UiTheme.CreateFieldPanel("Open Date", _openDatePicker),
            UiTheme.CreateFieldPanel("Resolved Date", _resolvedDatePicker));
        AddFieldRow(fieldsGrid, 4,
            UiTheme.CreateFieldPanel("Repair Cost", _repairCostNumeric),
            new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = Color.Transparent });
        AddFullWidthField(fieldsGrid, UiTheme.CreateFieldPanel("Problem Description", _problemDescriptionTextBox, 150), 5);
        AddFullWidthField(fieldsGrid, UiTheme.CreateFieldPanel("Resolution Notes", _resolutionNotesTextBox, 150), 6);

        var buttonRow = CreateActionRow();
        var addButton = new Button { Text = "Add" };
        var updateButton = new Button { Text = "Update" };
        var deleteButton = new Button { Text = "Delete" };
        var clearButton = new Button { Text = "Clear" };
        UiTheme.ApplyPrimaryButton(addButton);
        UiTheme.ApplySecondaryButton(updateButton);
        UiTheme.ApplyDangerButton(deleteButton);
        UiTheme.ApplySecondaryButton(clearButton);
        addButton.Click += (_, _) => SaveTicket(false);
        updateButton.Click += (_, _) => SaveTicket(true);
        deleteButton.Click += (_, _) => DeleteTicket();
        clearButton.Click += (_, _) => ClearForm();
        buttonRow.Controls.AddRange(new Control[] { addButton, updateButton, deleteButton, clearButton });

        editorLayout.Controls.Add(fieldsGrid, 0, 0);
        editorLayout.Controls.Add(buttonRow, 0, 1);

        var gridCard = CreateSectionCard(
            "Maintenance Queue",
            "Search tickets by issue text, asset, priority, or current repair status.",
            out var gridBody,
            scrollableBody: false);
        workspace.Controls.Add(gridCard, 1, 0);

        var gridLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        gridLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        gridBody.Controls.Add(gridLayout);

        var filterRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 44,
            ColumnCount = 3,
            BackColor = Color.Transparent
        };
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

        _searchTextBox = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Search asset or issue..." };
        _statusFilterComboBox = new ComboBox { Dock = DockStyle.Fill };
        _priorityFilterComboBox = new ComboBox { Dock = DockStyle.Fill };
        UiTheme.ApplyInputStyle(_searchTextBox);
        UiTheme.ApplyInputStyle(_statusFilterComboBox);
        UiTheme.ApplyInputStyle(_priorityFilterComboBox);
        _searchTextBox.TextChanged += (_, _) => LoadTickets();

        _statusFilterComboBox.Items.Add("All Statuses");
        _statusFilterComboBox.Items.AddRange(OptionLists.MaintenanceStatuses.Cast<object>().ToArray());
        _priorityFilterComboBox.Items.Add("All Priorities");
        _priorityFilterComboBox.Items.AddRange(OptionLists.MaintenancePriorities.Cast<object>().ToArray());

        filterRow.Controls.Add(_searchTextBox, 0, 0);
        filterRow.Controls.Add(_statusFilterComboBox, 1, 0);
        filterRow.Controls.Add(_priorityFilterComboBox, 2, 0);

        _grid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(_grid);
        _grid.SelectionChanged += (_, _) => LoadSelectedTicket();
        _statusFilterComboBox.SelectedIndexChanged += (_, _) => LoadTickets();
        _priorityFilterComboBox.SelectedIndexChanged += (_, _) => LoadTickets();
        _statusFilterComboBox.SelectedIndex = 0;
        _priorityFilterComboBox.SelectedIndex = 0;

        gridLayout.Controls.Add(filterRow, 0, 0);
        gridLayout.Controls.Add(_grid, 0, 1);

        LoadLookups();
        LoadTickets();
    }

    private void LoadLookups()
    {
        _assetComboBox.DisplayMember = "Name";
        _assetComboBox.ValueMember = "Id";
        _assetComboBox.DataSource = Services.Assets.GetAssetLookup();

        _reportedByComboBox.DisplayMember = "Name";
        _reportedByComboBox.ValueMember = "Id";
        _reportedByComboBox.DataSource = Services.Users.GetUserLookup();
        _reportedByComboBox.SelectedValue = SessionManager.CurrentUser?.UserId ?? 0;
    }

    private void LoadTickets()
    {
        var status = _statusFilterComboBox.SelectedIndex <= 0 ? string.Empty : _statusFilterComboBox.SelectedItem?.ToString() ?? string.Empty;
        var priority = _priorityFilterComboBox.SelectedIndex <= 0 ? string.Empty : _priorityFilterComboBox.SelectedItem?.ToString() ?? string.Empty;
        _grid.DataSource = Services.Maintenance.GetTickets(status, priority, _searchTextBox.Text);
        UiTheme.ApplyStatusColors(_grid, "TicketStatus");
        UiTheme.ApplyStatusColors(_grid, "Priority");
    }

    private void LoadSelectedTicket()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _selectedTicketId = Convert.ToInt32(rowView["TicketId"]);
        _assetComboBox.SelectedValue = Convert.ToInt32(rowView["AssetId"]);
        _reportedByComboBox.SelectedValue = Convert.ToInt32(rowView["ReportedByUserId"]);
        _problemDescriptionTextBox.Text = rowView["ProblemDescription"].ToString();
        _priorityComboBox.SelectedItem = rowView["Priority"].ToString();
        _statusComboBox.SelectedItem = rowView["TicketStatus"].ToString();
        _openDatePicker.Value = Convert.ToDateTime(rowView["OpenDate"]);
        _resolvedDatePicker.Value = rowView["ResolvedDate"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(rowView["ResolvedDate"]);
        _resolvedDatePicker.Enabled = string.Equals(_statusComboBox.SelectedItem?.ToString(), "Resolved", StringComparison.OrdinalIgnoreCase);
        _repairCostNumeric.Value = Convert.ToDecimal(rowView["RepairCost"]);
        _resolutionNotesTextBox.Text = rowView["ResolutionNotes"].ToString();
    }

    private void SaveTicket(bool isUpdate)
    {
        if (!ValidationHelper.HasValue(_problemDescriptionTextBox.Text))
        {
            MessageBox.Show("Problem description is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidationHelper.IsNonNegativeDecimal(_repairCostNumeric.Value))
        {
            MessageBox.Show("Repair cost cannot be negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (isUpdate && _selectedTicketId == 0)
        {
            MessageBox.Show("Select a maintenance ticket to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var assetId = GetSelectedInt(_assetComboBox);
            var reportedByUserId = GetSelectedInt(_reportedByComboBox);
            if (assetId == 0 || reportedByUserId == 0)
            {
                MessageBox.Show("Select valid asset and reporter values before saving.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var status = _statusComboBox.SelectedItem?.ToString() ?? "Open";
            var ticket = new MaintenanceTicketRecord
            {
                TicketId = _selectedTicketId,
                AssetId = assetId,
                ReportedByUserId = reportedByUserId,
                ProblemDescription = _problemDescriptionTextBox.Text.Trim(),
                Priority = _priorityComboBox.SelectedItem?.ToString() ?? "Medium",
                TicketStatus = status,
                OpenDate = _openDatePicker.Value.Date,
                ResolvedDate = string.Equals(status, "Resolved", StringComparison.OrdinalIgnoreCase) ? _resolvedDatePicker.Value.Date : null,
                RepairCost = _repairCostNumeric.Value,
                ResolutionNotes = _resolutionNotesTextBox.Text.Trim()
            };

            if (isUpdate)
            {
                Services.Maintenance.UpdateTicket(ticket, SessionManager.CurrentUser!.UserId);
            }
            else
            {
                Services.Maintenance.AddTicket(ticket, SessionManager.CurrentUser!.UserId);
            }

            LoadTickets();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Maintenance Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteTicket()
    {
        if (_selectedTicketId == 0)
        {
            MessageBox.Show("Select a ticket to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete this maintenance ticket?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Services.Maintenance.DeleteTicket(_selectedTicketId, SessionManager.CurrentUser!.UserId);
            LoadTickets();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Maintenance Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedTicketId = 0;
        if (_assetComboBox.Items.Count > 0)
        {
            _assetComboBox.SelectedIndex = 0;
        }

        _reportedByComboBox.SelectedValue = SessionManager.CurrentUser?.UserId ?? 0;
        _problemDescriptionTextBox.Clear();
        _priorityComboBox.SelectedIndex = 1;
        _statusComboBox.SelectedIndex = 0;
        _openDatePicker.Value = DateTime.Today;
        _resolvedDatePicker.Value = DateTime.Today;
        _resolvedDatePicker.Enabled = false;
        _repairCostNumeric.Value = 0;
        _resolutionNotesTextBox.Clear();
        _grid.ClearSelection();
    }

    private static void AddFieldRow(TableLayoutPanel grid, int row, Control first, Control second)
    {
        while (grid.RowCount <= row)
        {
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowCount++;
        }

        grid.Controls.Add(first, 0, row);
        grid.Controls.Add(second, 1, row);
    }

    private static void AddFullWidthField(TableLayoutPanel grid, Control control, int row)
    {
        while (grid.RowCount <= row)
        {
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowCount++;
        }

        grid.Controls.Add(control, 0, row);
        grid.SetColumnSpan(control, 2);
    }
}
