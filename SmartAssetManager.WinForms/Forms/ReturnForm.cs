using System.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class ReturnForm : ModuleFormBase
{
    private readonly DataGridView _grid;
    private readonly Label _selectedLoanLabel;
    private readonly DateTimePicker _returnDatePicker;
    private readonly ComboBox _returnConditionComboBox;
    private readonly TextBox _returnNotesTextBox;
    private readonly ComboBox _maintenancePriorityComboBox;
    private readonly TextBox _maintenanceProblemTextBox;
    private readonly CardPanel _maintenanceCard;
    private int _selectedLoanId;

    public ReturnForm(ServiceRegistry services)
        : base(services, "Returns", "Process borrowed asset returns and route service issues into maintenance cleanly.")
    {
        var refreshButton = new Button { Text = "Refresh" };
        UiTheme.ApplySecondaryButton(refreshButton);
        refreshButton.Click += (_, _) => LoadBorrowedLoans();
        HeaderActions.Controls.Add(refreshButton);

        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            BackColor = UiTheme.BackgroundColor
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
        BodyPanel.Controls.Add(workspace);

        var gridCard = CreateSectionCard(
            "Borrowed Assets",
            "Select an active loan from the list to process its return.",
            out var gridBody,
            scrollableBody: false);
        workspace.Controls.Add(gridCard, 0, 0);

        _grid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(_grid);
        _grid.SelectionChanged += (_, _) => LoadSelectedLoan();
        gridBody.Controls.Add(_grid);

        var actionCard = CreateSectionCard(
            "Return Details",
            "Choose the return condition and add notes. Maintenance follow-up appears only when required.",
            out var actionBody);
        workspace.Controls.Add(actionCard, 1, 0);

        var actionScroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent
        };
        actionBody.Controls.Add(actionScroll);

        var actionLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        actionScroll.Controls.Add(actionLayout);

        var selectedLoanCard = new CardPanel
        {
            Dock = DockStyle.Top,
            BackColor = UiTheme.Tint(UiTheme.AccentColor, 0.92),
            BorderColor = UiTheme.BorderColor,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 0, 14)
        };
        _selectedLoanLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(360, 0),
            Text = "Selected loan: none",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = UiTheme.TextColor
        };
        selectedLoanCard.Controls.Add(_selectedLoanLabel);

        _returnDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        _returnConditionComboBox = new ComboBox();
        _returnConditionComboBox.Items.AddRange(OptionLists.ReturnConditions.Cast<object>().ToArray());
        _returnConditionComboBox.SelectedIndex = 0;
        _returnConditionComboBox.SelectedIndexChanged += (_, _) => UpdateMaintenanceVisibility();
        _returnNotesTextBox = new TextBox
        {
            Multiline = true,
            Height = 120,
            ScrollBars = ScrollBars.Vertical,
            PlaceholderText = "Return notes, condition remarks, or receiving details..."
        };
        _maintenancePriorityComboBox = new ComboBox();
        _maintenancePriorityComboBox.Items.AddRange(OptionLists.MaintenancePriorities.Cast<object>().ToArray());
        _maintenancePriorityComboBox.SelectedIndex = 1;
        _maintenanceProblemTextBox = new TextBox
        {
            Multiline = true,
            Height = 94,
            ScrollBars = ScrollBars.Vertical,
            PlaceholderText = "Describe the service issue reported during return."
        };

        _maintenanceCard = UiTheme.CreateCardPanel("Maintenance Follow-up", "This section appears when the asset needs service.");
        _maintenanceCard.Dock = DockStyle.Top;
        _maintenanceCard.Margin = new Padding(0, 0, 0, 14);
        var maintenanceBody = UiTheme.GetCardBody(_maintenanceCard);
        var maintenanceLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        maintenanceLayout.Controls.Add(UiTheme.CreateFieldPanel("Maintenance Priority", _maintenancePriorityComboBox), 0, 0);
        maintenanceLayout.Controls.Add(UiTheme.CreateFieldPanel("Service Problem Description", _maintenanceProblemTextBox, 152), 0, 1);
        maintenanceBody.Controls.Add(maintenanceLayout);

        var buttonRow = CreateActionRow();
        var processButton = new Button { Text = "Process Return" };
        var clearButton = new Button { Text = "Clear" };
        var reloadButton = new Button { Text = "Reload Loans" };
        UiTheme.ApplyPrimaryButton(processButton);
        UiTheme.ApplySecondaryButton(clearButton);
        UiTheme.ApplySecondaryButton(reloadButton);
        processButton.Click += (_, _) => ProcessReturn();
        clearButton.Click += (_, _) => ClearForm();
        reloadButton.Click += (_, _) => LoadBorrowedLoans();
        buttonRow.Controls.AddRange(new Control[] { processButton, clearButton, reloadButton });

        actionLayout.Controls.Add(selectedLoanCard, 0, 0);
        actionLayout.Controls.Add(UiTheme.CreateFieldPanel("Return Date", _returnDatePicker), 0, 1);
        actionLayout.Controls.Add(UiTheme.CreateFieldPanel("Return Condition", _returnConditionComboBox), 0, 2);
        actionLayout.Controls.Add(UiTheme.CreateFieldPanel("Return Notes", _returnNotesTextBox, 166), 0, 3);
        actionLayout.Controls.Add(_maintenanceCard, 0, 4);
        actionLayout.Controls.Add(buttonRow, 0, 5);

        UpdateMaintenanceVisibility();
        LoadBorrowedLoans();
    }

    private void LoadBorrowedLoans()
    {
        _grid.DataSource = Services.Loans.GetBorrowedLoansForReturn();
        if (_grid.Columns.Contains("DaysOverdue"))
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (Convert.ToInt32(row.Cells["DaysOverdue"].Value ?? 0) > 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 247);
                }
            }
        }
    }

    private void LoadSelectedLoan()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _selectedLoanId = Convert.ToInt32(rowView["LoanId"]);
        _selectedLoanLabel.Text = $"Selected loan: {rowView["Asset"]} -> {rowView["Borrower"]}";
    }

    private void UpdateMaintenanceVisibility()
    {
        var needsService = string.Equals(_returnConditionComboBox.SelectedItem?.ToString(), "Needs Service", StringComparison.OrdinalIgnoreCase);
        _maintenanceCard.Visible = needsService;
    }

    private void ProcessReturn()
    {
        if (_selectedLoanId == 0)
        {
            MessageBox.Show("Select a borrowed asset to return.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_maintenanceCard.Visible && !ValidationHelper.HasValue(_maintenanceProblemTextBox.Text))
        {
            MessageBox.Show("Provide a service problem description for maintenance follow-up.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var request = new ReturnRequest
            {
                LoanId = _selectedLoanId,
                ReturnDate = _returnDatePicker.Value.Date,
                ReturnCondition = _returnConditionComboBox.SelectedItem?.ToString() ?? "Good",
                ReturnNotes = _returnNotesTextBox.Text.Trim(),
                CreateMaintenanceTicket = _maintenanceCard.Visible,
                MaintenancePriority = _maintenancePriorityComboBox.SelectedItem?.ToString() ?? "Medium",
                MaintenanceProblemDescription = _maintenanceProblemTextBox.Text.Trim()
            };

            Services.Loans.ReturnAsset(request, SessionManager.CurrentUser!.UserId);
            MessageBox.Show("Return processed successfully.", "Return Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadBorrowedLoans();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Return Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedLoanId = 0;
        _selectedLoanLabel.Text = "Selected loan: none";
        _returnDatePicker.Value = DateTime.Today;
        _returnConditionComboBox.SelectedIndex = 0;
        _returnNotesTextBox.Clear();
        _maintenancePriorityComboBox.SelectedIndex = 1;
        _maintenanceProblemTextBox.Clear();
        _grid.ClearSelection();
        UpdateMaintenanceVisibility();
    }
}
