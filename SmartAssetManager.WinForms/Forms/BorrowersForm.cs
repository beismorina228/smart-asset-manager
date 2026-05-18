using System.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class BorrowersForm : ModuleFormBase
{
    private readonly TextBox _searchTextBox;
    private readonly ComboBox _typeFilterComboBox;
    private readonly DataGridView _grid;
    private readonly TextBox _firstNameTextBox;
    private readonly TextBox _lastNameTextBox;
    private readonly ComboBox _borrowerTypeComboBox;
    private readonly TextBox _emailTextBox;
    private readonly TextBox _phoneTextBox;
    private readonly TextBox _departmentTextBox;
    private readonly CheckBox _activeCheckBox;
    private int _selectedBorrowerId;

    public BorrowersForm(ServiceRegistry services)
        : base(services, "Borrowers", "Manage students, teachers, staff, and external contacts who borrow school assets.")
    {
        var refreshButton = new Button { Text = "Refresh" };
        UiTheme.ApplySecondaryButton(refreshButton);
        refreshButton.Click += (_, _) => LoadBorrowers();
        HeaderActions.Controls.Add(refreshButton);

        var workspace = CreateWorkspace(420);
        BodyPanel.Controls.Add(workspace);

        var editorCard = CreateSectionCard(
            "Borrower Profile",
            "Record clean contact details so loan history and accountability stay presentation-ready.",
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

        var helperLabel = UiTheme.CreateSmallLabel("First name, last name, and a valid email format are enforced by validation.");
        helperLabel.Margin = new Padding(0, 0, 0, 12);

        _firstNameTextBox = new TextBox { PlaceholderText = "First name" };
        _lastNameTextBox = new TextBox { PlaceholderText = "Last name" };
        _borrowerTypeComboBox = new ComboBox();
        _borrowerTypeComboBox.Items.AddRange(OptionLists.BorrowerTypes.Cast<object>().ToArray());
        _borrowerTypeComboBox.SelectedIndex = 0;
        _emailTextBox = new TextBox { PlaceholderText = "name@school.edu" };
        _phoneTextBox = new TextBox { PlaceholderText = "Phone number" };
        _departmentTextBox = new TextBox { PlaceholderText = "Class or department" };
        _activeCheckBox = new CheckBox { Text = "Active borrower", Checked = true };
        UiTheme.ApplyInputStyle(_activeCheckBox);

        var fieldsGrid = CreateFormGrid(2);
        AddFullWidthField(fieldsGrid, helperLabel, 0);
        AddFieldRow(fieldsGrid, 1,
            UiTheme.CreateFieldPanel("First Name", _firstNameTextBox),
            UiTheme.CreateFieldPanel("Last Name", _lastNameTextBox));
        AddFieldRow(fieldsGrid, 2,
            UiTheme.CreateFieldPanel("Borrower Type", _borrowerTypeComboBox),
            UiTheme.CreateFieldPanel("Email", _emailTextBox));
        AddFieldRow(fieldsGrid, 3,
            UiTheme.CreateFieldPanel("Phone", _phoneTextBox),
            UiTheme.CreateFieldPanel("Class / Department", _departmentTextBox));
        AddFullWidthField(fieldsGrid, UiTheme.CreateFieldPanel("Status", _activeCheckBox, 70), 4);

        var buttonRow = CreateActionRow();
        var addButton = new Button { Text = "Add" };
        var updateButton = new Button { Text = "Update" };
        var deleteButton = new Button { Text = "Delete" };
        var clearButton = new Button { Text = "Clear" };
        UiTheme.ApplyPrimaryButton(addButton);
        UiTheme.ApplySecondaryButton(updateButton);
        UiTheme.ApplyDangerButton(deleteButton);
        UiTheme.ApplySecondaryButton(clearButton);
        addButton.Click += (_, _) => SaveBorrower(false);
        updateButton.Click += (_, _) => SaveBorrower(true);
        deleteButton.Click += (_, _) => DeleteBorrower();
        clearButton.Click += (_, _) => ClearForm();
        buttonRow.Controls.AddRange(new Control[] { addButton, updateButton, deleteButton, clearButton });

        editorLayout.Controls.Add(fieldsGrid, 0, 0);
        editorLayout.Controls.Add(buttonRow, 0, 1);

        var gridCard = CreateSectionCard(
            "Borrower Register",
            "Search by name, email, class, department, or borrower type.",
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
            ColumnCount = 2,
            Height = 44,
            BackColor = Color.Transparent
        };
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));

        _searchTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = "Search borrowers..."
        };
        UiTheme.ApplyInputStyle(_searchTextBox);
        _searchTextBox.TextChanged += (_, _) => LoadBorrowers();

        _typeFilterComboBox = new ComboBox { Dock = DockStyle.Fill };
        _typeFilterComboBox.Items.Add("All Types");
        _typeFilterComboBox.Items.AddRange(OptionLists.BorrowerTypes.Cast<object>().ToArray());
        _typeFilterComboBox.SelectedIndex = 0;
        UiTheme.ApplyInputStyle(_typeFilterComboBox);
        _typeFilterComboBox.SelectedIndexChanged += (_, _) => LoadBorrowers();

        filterRow.Controls.Add(_searchTextBox, 0, 0);
        filterRow.Controls.Add(_typeFilterComboBox, 1, 0);

        _grid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(_grid);
        _grid.SelectionChanged += (_, _) => LoadSelectedBorrower();

        gridLayout.Controls.Add(filterRow, 0, 0);
        gridLayout.Controls.Add(_grid, 0, 1);

        LoadBorrowers();
    }

    private void LoadBorrowers()
    {
        var selectedType = _typeFilterComboBox.SelectedIndex <= 0 ? string.Empty : _typeFilterComboBox.SelectedItem?.ToString() ?? string.Empty;
        _grid.DataSource = Services.Borrowers.GetBorrowers(_searchTextBox.Text, selectedType);
    }

    private void LoadSelectedBorrower()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _selectedBorrowerId = Convert.ToInt32(rowView["BorrowerId"]);
        _firstNameTextBox.Text = rowView["FirstName"].ToString();
        _lastNameTextBox.Text = rowView["LastName"].ToString();
        _borrowerTypeComboBox.SelectedItem = rowView["BorrowerType"].ToString();
        _emailTextBox.Text = rowView["Email"].ToString();
        _phoneTextBox.Text = rowView["Phone"].ToString();
        _departmentTextBox.Text = rowView["ClassOrDepartment"].ToString();
        _activeCheckBox.Checked = Convert.ToBoolean(rowView["IsActive"]);
    }

    private void SaveBorrower(bool isUpdate)
    {
        if (!ValidationHelper.HasValue(_firstNameTextBox.Text) || !ValidationHelper.HasValue(_lastNameTextBox.Text))
        {
            MessageBox.Show("First name and last name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidationHelper.IsValidEmail(_emailTextBox.Text))
        {
            MessageBox.Show("Enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (isUpdate && _selectedBorrowerId == 0)
        {
            MessageBox.Show("Select a borrower to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var borrower = new BorrowerRecord
            {
                BorrowerId = _selectedBorrowerId,
                FirstName = _firstNameTextBox.Text.Trim(),
                LastName = _lastNameTextBox.Text.Trim(),
                BorrowerType = _borrowerTypeComboBox.SelectedItem?.ToString() ?? "Student",
                Email = _emailTextBox.Text.Trim(),
                Phone = _phoneTextBox.Text.Trim(),
                ClassOrDepartment = _departmentTextBox.Text.Trim(),
                IsActive = _activeCheckBox.Checked
            };

            if (isUpdate)
            {
                Services.Borrowers.UpdateBorrower(borrower, SessionManager.CurrentUser!.UserId);
            }
            else
            {
                Services.Borrowers.AddBorrower(borrower, SessionManager.CurrentUser!.UserId);
            }

            LoadBorrowers();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Borrower Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteBorrower()
    {
        if (_selectedBorrowerId == 0)
        {
            MessageBox.Show("Select a borrower to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete this borrower?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Services.Borrowers.DeleteBorrower(_selectedBorrowerId, SessionManager.CurrentUser!.UserId);
            LoadBorrowers();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Borrower Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedBorrowerId = 0;
        _firstNameTextBox.Clear();
        _lastNameTextBox.Clear();
        _borrowerTypeComboBox.SelectedIndex = 0;
        _emailTextBox.Clear();
        _phoneTextBox.Clear();
        _departmentTextBox.Clear();
        _activeCheckBox.Checked = true;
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
