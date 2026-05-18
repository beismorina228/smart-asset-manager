using System.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class UsersForm : ModuleFormBase
{
    private readonly DataGridView _grid;
    private readonly TextBox _usernameTextBox;
    private readonly TextBox _fullNameTextBox;
    private readonly TextBox _passwordTextBox;
    private readonly ComboBox _roleComboBox;
    private readonly CheckBox _activeCheckBox;
    private int _selectedUserId;

    public UsersForm(ServiceRegistry services)
        : base(services, "Users", "Manage system accounts, roles, and access settings for presentation-ready demos.")
    {
        var refreshButton = new Button { Text = "Refresh" };
        UiTheme.ApplySecondaryButton(refreshButton);
        refreshButton.Click += (_, _) => LoadUsers();
        HeaderActions.Controls.Add(refreshButton);

        var workspace = CreateWorkspace(490);
        BodyPanel.Controls.Add(workspace);

        var editorCard = CreateSectionCard(
            "User Account",
            "Create or update application access with clear role boundaries for Admin, Staff, and Viewer.",
            out var editorBody,
            scrollableBody: false);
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

        var helperLabel = UiTheme.CreateSmallLabel("Leave the password blank on update if you want to keep the existing one.");
        helperLabel.MaximumSize = new Size(430, 0);
        helperLabel.Margin = new Padding(0, 0, 0, 12);

        _usernameTextBox = new TextBox { PlaceholderText = "Username" };
        _fullNameTextBox = new TextBox { PlaceholderText = "Full name" };
        _passwordTextBox = new TextBox { PlaceholderText = "Password", UseSystemPasswordChar = true };
        _roleComboBox = new ComboBox();
        _roleComboBox.Items.AddRange(OptionLists.Roles.Cast<object>().ToArray());
        _roleComboBox.SelectedIndex = 1;
        _activeCheckBox = new CheckBox { Text = "Active account", Checked = true };
        UiTheme.ApplyInputStyle(_activeCheckBox);

        var fieldsGrid = CreateFormGrid(2);
        AddFullWidthField(fieldsGrid, helperLabel, 0);
        AddFieldRow(fieldsGrid, 1,
            UiTheme.CreateFieldPanel("Username", _usernameTextBox),
            UiTheme.CreateFieldPanel("Full Name", _fullNameTextBox));
        AddFieldRow(fieldsGrid, 2,
            UiTheme.CreateFieldPanel("Role", _roleComboBox),
            UiTheme.CreateFieldPanel("Password", _passwordTextBox));
        AddFullWidthField(fieldsGrid, UiTheme.CreateFieldPanel("Status", _activeCheckBox, 70), 3);

        var buttonRow = CreateActionRow();
        var addButton = new Button { Text = "Add" };
        var updateButton = new Button { Text = "Update" };
        var deleteButton = new Button { Text = "Delete" };
        var clearButton = new Button { Text = "Clear" };
        UiTheme.ApplyPrimaryButton(addButton);
        UiTheme.ApplySecondaryButton(updateButton);
        UiTheme.ApplyDangerButton(deleteButton);
        UiTheme.ApplySecondaryButton(clearButton);
        addButton.Click += (_, _) => SaveUser(false);
        updateButton.Click += (_, _) => SaveUser(true);
        deleteButton.Click += (_, _) => DeleteUser();
        clearButton.Click += (_, _) => ClearForm();
        buttonRow.Controls.AddRange(new Control[] { addButton, updateButton, deleteButton, clearButton });

        editorLayout.Controls.Add(fieldsGrid, 0, 0);
        editorLayout.Controls.Add(buttonRow, 0, 1);

        var gridCard = CreateSectionCard(
            "User Directory",
            "Review active accounts, roles, creation dates, and last sign-in activity.",
            out var gridBody,
            scrollableBody: false);
        workspace.Controls.Add(gridCard, 1, 0);

        _grid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(_grid);
        _grid.SelectionChanged += (_, _) => LoadSelectedUser();
        gridBody.Controls.Add(_grid);

        LoadUsers();
    }

    private void LoadUsers()
    {
        _grid.DataSource = Services.Users.GetUsers();
        UiTheme.ApplyStatusColors(_grid, "Role");
    }

    private void LoadSelectedUser()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _selectedUserId = Convert.ToInt32(rowView["UserId"]);
        _usernameTextBox.Text = rowView["Username"].ToString();
        _fullNameTextBox.Text = rowView["FullName"].ToString();
        _passwordTextBox.Clear();
        _roleComboBox.SelectedItem = rowView["Role"].ToString();
        _activeCheckBox.Checked = Convert.ToBoolean(rowView["IsActive"]);
    }

    private void SaveUser(bool isUpdate)
    {
        if (!ValidationHelper.HasValue(_usernameTextBox.Text) || !ValidationHelper.HasValue(_fullNameTextBox.Text))
        {
            MessageBox.Show("Username and full name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!isUpdate && !ValidationHelper.HasValue(_passwordTextBox.Text))
        {
            MessageBox.Show("Password is required when creating a new user.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (isUpdate && _selectedUserId == 0)
        {
            MessageBox.Show("Select a user to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var user = new UserRecord
            {
                UserId = _selectedUserId,
                Username = _usernameTextBox.Text.Trim(),
                FullName = _fullNameTextBox.Text.Trim(),
                Password = _passwordTextBox.Text,
                Role = _roleComboBox.SelectedItem?.ToString() ?? "Staff",
                IsActive = _activeCheckBox.Checked
            };

            if (isUpdate)
            {
                Services.Users.UpdateUser(user, SessionManager.CurrentUser!.UserId);
            }
            else
            {
                Services.Users.AddUser(user, SessionManager.CurrentUser!.UserId);
            }

            LoadUsers();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "User Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteUser()
    {
        if (_selectedUserId == 0)
        {
            MessageBox.Show("Select a user to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_selectedUserId == SessionManager.CurrentUser?.UserId)
        {
            MessageBox.Show("The signed-in account cannot be deleted from this screen.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Services.Users.DeleteUser(_selectedUserId, SessionManager.CurrentUser!.UserId);
            LoadUsers();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "User Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedUserId = 0;
        _usernameTextBox.Clear();
        _fullNameTextBox.Clear();
        _passwordTextBox.Clear();
        _roleComboBox.SelectedIndex = 1;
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
