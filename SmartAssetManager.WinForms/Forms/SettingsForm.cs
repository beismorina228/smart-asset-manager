using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class SettingsForm : ModuleFormBase
{
    private readonly TextBox _currentPasswordTextBox;
    private readonly TextBox _newPasswordTextBox;
    private readonly TextBox _confirmPasswordTextBox;

    public SettingsForm(ServiceRegistry services)
        : base(services, "Settings", "Manage account preferences, support utilities, and demo-ready system information.")
    {
        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56f));
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        BodyPanel.Controls.Add(workspace);

        var leftColumn = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 10, 0),
            AutoScroll = true
        };
        workspace.Controls.Add(leftColumn, 0, 0);

        var leftStack = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        leftColumn.Controls.Add(leftStack);

        var rightColumn = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(10, 0, 0, 0),
            AutoScroll = true
        };
        workspace.Controls.Add(rightColumn, 1, 0);

        var rightStack = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        rightColumn.Controls.Add(rightStack);

        var passwordCard = CreateSectionCard(
            "Password Management",
            "Update your password securely without leaving the application.",
            out var passwordBody,
            scrollableBody: false);
        passwordCard.Height = 388;
        passwordCard.Margin = new Padding(0, 0, 0, 16);
        leftStack.Controls.Add(passwordCard, 0, 0);

        var passwordLayout = CreateFormGrid(2);
        passwordLayout.Dock = DockStyle.Top;
        passwordBody.Controls.Add(passwordLayout);

        _currentPasswordTextBox = new TextBox { UseSystemPasswordChar = true, PlaceholderText = "Current password" };
        _newPasswordTextBox = new TextBox { UseSystemPasswordChar = true, PlaceholderText = "New password" };
        _confirmPasswordTextBox = new TextBox { UseSystemPasswordChar = true, PlaceholderText = "Confirm new password" };

        var helperLabel = UiTheme.CreateSmallLabel("Passwords should be memorable for live demos but still distinct across Admin, Staff, and Viewer accounts.");
        helperLabel.MaximumSize = new Size(540, 0);
        helperLabel.Margin = new Padding(0, 0, 0, 12);

        var changeButton = new Button { Text = "Update Password" };
        UiTheme.ApplyPrimaryButton(changeButton);
        changeButton.Margin = new Padding(0, 8, 0, 0);
        changeButton.Click += (_, _) => ChangePassword();

        passwordLayout.Controls.Add(helperLabel, 0, 0);
        passwordLayout.SetColumnSpan(helperLabel, 2);
        passwordLayout.Controls.Add(UiTheme.CreateFieldPanel("Current Password", _currentPasswordTextBox), 0, 1);
        passwordLayout.Controls.Add(UiTheme.CreateFieldPanel("New Password", _newPasswordTextBox), 1, 1);
        var confirmPanel = UiTheme.CreateFieldPanel("Confirm New Password", _confirmPasswordTextBox);
        passwordLayout.Controls.Add(confirmPanel, 0, 2);
        passwordLayout.SetColumnSpan(confirmPanel, 2);
        passwordLayout.Controls.Add(changeButton, 0, 3);
        passwordLayout.SetColumnSpan(changeButton, 2);

        var preferencesCard = CreateSectionCard(
            "Theme & Session",
            "Presentation-friendly environment information for classroom walkthroughs.",
            out var preferencesBody,
            scrollableBody: false);
        preferencesCard.Height = 188;
        leftStack.Controls.Add(preferencesCard, 0, 1);

        var preferencesLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        preferencesBody.Controls.Add(preferencesLayout);

        var preferencesChipFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 12)
        };
        preferencesChipFlow.Controls.Add(UiTheme.CreateMetricChip("Professional Light UI", UiTheme.AccentColor));
        preferencesChipFlow.Controls.Add(UiTheme.CreateMetricChip("DPI Aware", UiTheme.SuccessColor));
        preferencesChipFlow.Controls.Add(UiTheme.CreateMetricChip("LocalDB Connected", UiTheme.WarningColor));

        var currentUser = SessionManager.CurrentUser?.FullName ?? "Unknown User";
        var currentRole = SessionManager.CurrentUser?.Role ?? "Viewer";
        var sessionLabel = UiTheme.CreateMutedLabel($"Signed in as {currentUser} ({currentRole}).\nThis screen is safe to present during live demos and settings walkthroughs.");
        sessionLabel.MaximumSize = new Size(540, 0);

        preferencesLayout.Controls.Add(preferencesChipFlow, 0, 0);
        preferencesLayout.Controls.Add(sessionLabel, 0, 1);

        var infoCard = CreateSectionCard(
            "Application Info",
            "Quick system facts for documentation, screenshots, and live presentations.",
            out var infoBody,
            scrollableBody: false);
        infoCard.Height = 206;
        infoCard.Margin = new Padding(0, 0, 0, 16);
        rightStack.Controls.Add(infoCard, 0, 0);

        var infoLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        infoBody.Controls.Add(infoLayout);
        infoLayout.Controls.Add(UiTheme.CreateSmallLabel("Project: Smart Asset Manager"), 0, 0);
        infoLayout.Controls.Add(UiTheme.CreateSmallLabel($"Database: {DbSettings.DatabaseName}"), 0, 1);
        infoLayout.Controls.Add(UiTheme.CreateSmallLabel($"SQL Instance: {DbSettings.LocalDbInstance}"), 0, 2);
        infoLayout.Controls.Add(UiTheme.CreateSmallLabel("Stack: Windows Forms + ADO.NET + SQL Server LocalDB"), 0, 3);

        var supportCard = CreateSectionCard(
            "Support Utilities",
            "Use these tools for admin demonstrations, backups, and environment checks.",
            out var supportBody,
            scrollableBody: false);
        supportCard.Height = 292;
        supportCard.Margin = new Padding(0, 0, 0, 16);
        rightStack.Controls.Add(supportCard, 0, 1);

        var supportLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        supportBody.Controls.Add(supportLayout);

        var backupInfo = UiTheme.CreateMutedLabel($"Default backup folder:\n{DbSettings.BackupDirectory}");
        backupInfo.MaximumSize = new Size(380, 0);
        backupInfo.Margin = new Padding(0, 0, 0, 12);

        var backupButton = new Button { Text = "Backup Database" };
        UiTheme.ApplySecondaryButton(backupButton);
        backupButton.Enabled = SessionManager.IsAdmin;
        backupButton.Click += (_, _) => BackupDatabase();

        var accessHint = UiTheme.CreateSmallLabel(SessionManager.IsAdmin
            ? "Administrators can create a timestamped LocalDB backup from this screen."
            : "Database backup is available to administrators only.");
        accessHint.MaximumSize = new Size(380, 0);
        accessHint.Margin = new Padding(0, 8, 0, 10);

        supportLayout.Controls.Add(backupInfo, 0, 0);
        supportLayout.Controls.Add(backupButton, 0, 1);
        supportLayout.Controls.Add(accessHint, 0, 2);

        var demoFlowCard = new CardPanel
        {
            Dock = DockStyle.Top,
            BackColor = UiTheme.Tint(UiTheme.AccentColor, 0.93),
            BorderColor = UiTheme.BorderColor,
            Padding = new Padding(16),
            Margin = new Padding(0, 4, 0, 0)
        };
        var demoFlowLabel = UiTheme.CreateMutedLabel("Recommended demo flow:\n1. Login and dashboard\n2. Assets and borrowers\n3. Loan and return workflow\n4. Maintenance and reports\n5. Users and settings");
        demoFlowLabel.MaximumSize = new Size(360, 0);
        demoFlowCard.Controls.Add(demoFlowLabel);
        supportLayout.Controls.Add(demoFlowCard, 0, 3);

        var futureCard = CreateSectionCard(
            "Future Settings",
            "Reserved space for enhancements beyond the current assignment scope.",
            out var futureBody,
            scrollableBody: false);
        futureCard.Height = 188;
        rightStack.Controls.Add(futureCard, 0, 2);

        var futureLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        futureBody.Controls.Add(futureLayout);
        futureLayout.Controls.Add(UiTheme.CreateSmallLabel("Planned improvements:"), 0, 0);
        futureLayout.Controls.Add(UiTheme.CreateSmallLabel("- Optional dark mode preferences"), 0, 1);
        futureLayout.Controls.Add(UiTheme.CreateSmallLabel("- Notification settings"), 0, 2);
        futureLayout.Controls.Add(UiTheme.CreateSmallLabel("- Printer/export defaults"), 0, 3);
        futureLayout.Controls.Add(UiTheme.CreateSmallLabel("- Institution branding options"), 0, 4);
    }

    private void ChangePassword()
    {
        if (!ValidationHelper.HasValue(_currentPasswordTextBox.Text) ||
            !ValidationHelper.HasValue(_newPasswordTextBox.Text) ||
            !ValidationHelper.HasValue(_confirmPasswordTextBox.Text))
        {
            MessageBox.Show("Complete all password fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_newPasswordTextBox.Text != _confirmPasswordTextBox.Text)
        {
            MessageBox.Show("New password and confirmation do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Services.Users.ChangePassword(SessionManager.CurrentUser!.UserId, _currentPasswordTextBox.Text, _newPasswordTextBox.Text);
            MessageBox.Show("Password updated successfully.", "Password Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _currentPasswordTextBox.Clear();
            _newPasswordTextBox.Clear();
            _confirmPasswordTextBox.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BackupDatabase()
    {
        try
        {
            var backupPath = Services.Settings.BackupDatabase(DbSettings.BackupDirectory);
            MessageBox.Show($"Backup created:\n{backupPath}", "Backup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
