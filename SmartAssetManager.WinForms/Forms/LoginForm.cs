using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class LoginForm : Form
{
    private readonly ServiceRegistry _services;
    private readonly TextBox _usernameTextBox;
    private readonly TextBox _passwordTextBox;
    private readonly Label _statusLabel;
    private readonly Button _loginButton;

    public LoginForm(ServiceRegistry services)
    {
        _services = services;
        UiTheme.ApplyModernTheme(this);

        Text = "Smart Asset Manager";
        ClientSize = new Size(1366, 768);
        MinimumSize = new Size(1200, 720);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;

        var rootHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.BackgroundColor,
            Padding = new Padding(StyleHelpers.ShellPadding)
        };
        Controls.Add(rootHost);

        var shellCard = new CardPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0),
            CornerRadius = 24,
            BackColor = Color.White,
            BorderColor = Color.FromArgb(209, 218, 233)
        };
        rootHost.Controls.Add(shellCard);

        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0),
            BackColor = UiTheme.BackgroundColor
        };
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
        shellCard.Controls.Add(rootLayout);

        rootLayout.Controls.Add(BuildBrandingPanel(), 0, 0);
        rootLayout.Controls.Add(BuildSignInHost(), 1, 0);

        _usernameTextBox = new TextBox { Name = "UsernameTextBox", AccessibleName = "Username", PlaceholderText = "Enter username" };
        _passwordTextBox = new TextBox { Name = "PasswordTextBox", AccessibleName = "Password", PlaceholderText = "Enter password", UseSystemPasswordChar = true };
        _statusLabel = UiTheme.CreateMutedLabel(string.Empty);
        _statusLabel.AutoSize = true;
        _statusLabel.MaximumSize = new Size(360, 0);
        _statusLabel.Visible = false;
        _loginButton = new Button { Name = "LoginButton", AccessibleName = "Login", Text = "Login" };
        UiTheme.ApplyPrimaryButton(_loginButton);
        _loginButton.Width = 138;
        _loginButton.Click += (_, _) => AuthenticateUser();

        PopulateSignInCard();
        AcceptButton = _loginButton;
    }

    private CardPanel? _signInCard;

    private Control BuildBrandingPanel()
    {
        var brandingPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.SidebarColor,
            Padding = new Padding(40, 34, 34, 30),
            AutoScroll = true
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        brandingPanel.Controls.Add(layout);

        var badge = new Label
        {
            AutoSize = false,
            Size = new Size(86, 86),
            Text = "SAM",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 18f, FontStyle.Bold, GraphicsUnit.Point),
            BackColor = UiTheme.AccentColor,
            ForeColor = Color.White,
            Margin = new Padding(0, 0, 0, 26)
        };
        badge.Resize += (_, _) => UiTheme.RoundControl(badge, 18);

        var titleLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(360, 0),
            Text = "Smart Asset Manager",
            Font = new Font("Segoe UI", 26f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.White,
            Margin = new Padding(0, 0, 0, 12)
        };

        var subtitleLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(360, 0),
            Text = "A modern school operations dashboard for assets, loans, returns, maintenance, reports, and user management.",
            Font = new Font("Segoe UI", 11f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(214, 225, 247),
            Margin = new Padding(0, 0, 0, 18)
        };

        var featuresCard = new Panel
        {
            Dock = DockStyle.Top,
            BackColor = Color.FromArgb(22, 58, 112),
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 0, 14)
        };
        featuresCard.Resize += (_, _) => UiTheme.RoundControl(featuresCard, 18);

        var featuresLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        featuresLayout.Controls.Add(CreateBrandSectionTitle("Core capabilities"), 0, 0);
        featuresLayout.Controls.Add(CreateBrandLine("- Asset inventory with categories and status control"), 0, 1);
        featuresLayout.Controls.Add(CreateBrandLine("- Borrower records, loans, returns, and validation"), 0, 2);
        featuresLayout.Controls.Add(CreateBrandLine("- Maintenance tickets, charts, and CSV reporting"), 0, 3);
        featuresLayout.Controls.Add(CreateBrandLine("- Role-based access for Admin, Staff, and Viewer"), 0, 4);
        featuresCard.Controls.Add(featuresLayout);

        var accountsCard = new Panel
        {
            Dock = DockStyle.Top,
            BackColor = Color.FromArgb(22, 58, 112),
            Padding = new Padding(18),
            Margin = new Padding(0)
        };
        accountsCard.Resize += (_, _) => UiTheme.RoundControl(accountsCard, 18);

        var accountsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        accountsLayout.Controls.Add(CreateBrandSectionTitle("Demo accounts"), 0, 0);
        accountsLayout.Controls.Add(CreateBrandLine("admin / admin123"), 0, 1);
        accountsLayout.Controls.Add(CreateBrandLine("staff / staff123"), 0, 2);
        accountsLayout.Controls.Add(CreateBrandLine("viewer / viewer123"), 0, 3);
        accountsCard.Controls.Add(accountsLayout);

        var footerLabel = new Label
        {
            AutoSize = true,
            Text = "Windows Forms | ADO.NET | SQL Server LocalDB",
            Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(177, 198, 232),
            Margin = new Padding(0, 12, 0, 0)
        };

        layout.Controls.Add(badge, 0, 0);
        layout.Controls.Add(titleLabel, 0, 1);
        layout.Controls.Add(subtitleLabel, 0, 2);
        layout.Controls.Add(featuresCard, 0, 3);
        layout.Controls.Add(accountsCard, 0, 4);
        layout.Controls.Add(footerLabel, 0, 5);

        return brandingPanel;
    }

    private Control BuildSignInHost()
    {
        var host = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.BackgroundColor,
            Padding = new Padding(24),
            AutoScroll = true
        };

        var centerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        centerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        centerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 460f));
        centerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        centerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        centerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 500f));
        centerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        host.Controls.Add(centerLayout);

        _signInCard = new CardPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30, 28, 30, 24),
            Margin = new Padding(0)
        };
        centerLayout.Controls.Add(_signInCard, 1, 1);
        return host;
    }

    private void PopulateSignInCard()
    {
        if (_signInCard is null)
        {
            return;
        }

        var scrollHost = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent
        };
        _signInCard.Controls.Add(scrollHost);

        var cardLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        scrollHost.Controls.Add(cardLayout);

        var signInTitle = new Label
        {
            AutoSize = true,
            Text = "Sign in",
            Font = new Font("Segoe UI", 22f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = UiTheme.TextColor,
            Margin = new Padding(0, 0, 0, 8)
        };

        var signInSubtitle = UiTheme.CreateMutedLabel("Use your account to open the Smart Asset Manager workspace.");
        signInSubtitle.MaximumSize = new Size(360, 0);
        signInSubtitle.Margin = new Padding(0, 0, 0, 18);

        var usernamePanel = UiTheme.CreateFieldPanel("Username", _usernameTextBox, 72);
        var passwordPanel = UiTheme.CreateFieldPanel("Password", _passwordTextBox, 72);

        var buttonRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 4, 0, 12)
        };
        buttonRow.Controls.Add(_loginButton);

        var footerLabel = UiTheme.CreateSmallLabel("Built for Visual Studio Community presentation demos.");
        footerLabel.Margin = new Padding(0, 12, 0, 0);

        cardLayout.Controls.Add(signInTitle, 0, 0);
        cardLayout.Controls.Add(signInSubtitle, 0, 1);
        cardLayout.Controls.Add(usernamePanel, 0, 2);
        cardLayout.Controls.Add(passwordPanel, 0, 3);
        cardLayout.Controls.Add(buttonRow, 0, 4);
        cardLayout.Controls.Add(_statusLabel, 0, 5);
        cardLayout.Controls.Add(footerLabel, 0, 6);
    }

    private Label CreateBrandSectionTitle(string text)
    {
        return new Label
        {
            AutoSize = true,
            Text = text,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.White,
            Margin = new Padding(0, 0, 0, 10)
        };
    }

    private Label CreateBrandLine(string text)
    {
        return new Label
        {
            AutoSize = true,
            MaximumSize = new Size(360, 0),
            Text = text,
            Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(221, 232, 249),
            Margin = new Padding(0, 0, 0, 8)
        };
    }

    private void AuthenticateUser()
    {
        _statusLabel.Visible = true;
        _statusLabel.ForeColor = UiTheme.MutedTextColor;

        if (!ValidationHelper.HasValue(_usernameTextBox.Text) || !ValidationHelper.HasValue(_passwordTextBox.Text))
        {
            _statusLabel.ForeColor = UiTheme.DangerColor;
            _statusLabel.Text = "Enter both username and password to continue.";
            MessageBox.Show("Enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _statusLabel.ForeColor = UiTheme.AccentColor;
            _statusLabel.Text = "Signing in...";

            var user = _services.Auth.Authenticate(_usernameTextBox.Text, _passwordTextBox.Text);
            if (user is null)
            {
                _statusLabel.ForeColor = UiTheme.DangerColor;
                _statusLabel.Text = "Login failed. Check your username and password.";
                MessageBox.Show("Invalid login details.", "Authentication", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SessionManager.SignIn(user);
            Hide();

            using var dashboard = new DashboardForm(_services);
            dashboard.ShowDialog(this);

            if (dashboard.LogoutRequested)
            {
                SessionManager.SignOut();
                _passwordTextBox.Clear();
                _statusLabel.Visible = true;
                _statusLabel.ForeColor = UiTheme.MutedTextColor;
                _statusLabel.Text = "Signed out. You can log in again.";
                Show();
                Activate();
                _passwordTextBox.Focus();
                return;
            }

            Close();
        }
        catch (Exception ex)
        {
            _statusLabel.ForeColor = UiTheme.DangerColor;
            _statusLabel.Text = ex.Message;
            MessageBox.Show(ex.Message, "Authentication Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
