using System.Data;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class DashboardForm : Form
{
    private const int SidebarWidth = 232;
    private const int DashboardCardWidth = 200;
    private const int DashboardCardHeight = 120;
    private const int DashboardCardGap = 14;

    private readonly ServiceRegistry _services;
    private readonly TableLayoutPanel _shellBodyLayout;
    private readonly Panel _contentPanel;
    private readonly DataGridView _activeLoansGrid;
    private readonly DataGridView _recentMaintenanceGrid;
    private readonly InsightChartControl _assetsByCategoryChart;
    private readonly FlowLayoutPanel _maintenancePriorityFlow;
    private readonly FlowLayoutPanel _dashboardCardsFlow;
    private readonly DashboardStatCard _totalAssetsCard;
    private readonly DashboardStatCard _availableAssetsCard;
    private readonly DashboardStatCard _borrowedAssetsCard;
    private readonly DashboardStatCard _maintenanceAssetsCard;
    private readonly DashboardStatCard _damagedAssetsCard;
    private readonly DashboardStatCard _overdueAssetsCard;
    private Label _headerUserLabel = null!;
    private Label _headerRoleLabel = null!;
    private Label _clockLabel = null!;
    private Label _sidebarTitleLabel = null!;
    private Label _sidebarSubtitleLabel = null!;
    private Label _sidebarFooterLabel = null!;
    private readonly Dictionary<string, SidebarNavItem> _navigationItems;
    private readonly Panel _dashboardHomePanel;
    private readonly System.Windows.Forms.Timer _clockTimer;
    private Func<Form>? _currentViewFactory;
    private string _currentViewKey = "Dashboard";

    public DashboardForm(ServiceRegistry services)
    {
        _services = services;
        _navigationItems = new Dictionary<string, SidebarNavItem>(StringComparer.OrdinalIgnoreCase);

        UiTheme.ApplyModernTheme(this);
        Text = "Smart Asset Manager";
        ClientSize = new Size(1440, 900);
        MinimumSize = new Size(1366, 768);
        BackColor = UiTheme.BackgroundColor;

        var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1440, 900);
        if (workingArea.Width < 1440 || workingArea.Height < 900)
        {
            WindowState = FormWindowState.Maximized;
        }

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

        var shellLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(0),
            BackColor = Color.White
        };
        shellLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70f));
        shellLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        shellCard.Controls.Add(shellLayout);

        shellLayout.Controls.Add(BuildHeaderPanel(), 0, 0);

        _shellBodyLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.White,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        _shellBodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, SidebarWidth));
        _shellBodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        shellLayout.Controls.Add(_shellBodyLayout, 0, 1);

        var sidebar = BuildSidebar();
        _shellBodyLayout.Controls.Add(sidebar, 0, 0);

        _contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.BackgroundColor,
            Padding = new Padding(20),
            Margin = new Padding(0)
        };
        _shellBodyLayout.Controls.Add(_contentPanel, 1, 0);

        _dashboardHomePanel = BuildDashboardHomePanel(
            out _dashboardCardsFlow,
            out _activeLoansGrid,
            out _recentMaintenanceGrid,
            out _assetsByCategoryChart,
            out _maintenancePriorityFlow,
            out _totalAssetsCard,
            out _availableAssetsCard,
            out _borrowedAssetsCard,
            out _maintenanceAssetsCard,
            out _damagedAssetsCard,
            out _overdueAssetsCard);

        var navigationLayout = BuildNavigationHost(sidebar);
        AddNavigationItems(navigationLayout);
        ActivateNavigation("Dashboard");
        ShowDashboardHome();

        Resize += (_, _) => UpdateDashboardCardLayout();

        UpdateUserSummary();
        _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();
        UpdateClock();
    }

    public bool LogoutRequested { get; private set; }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _clockTimer.Stop();
        _clockTimer.Dispose();
        base.OnFormClosed(e);
    }

    private Control BuildHeaderPanel()
    {
        var headerPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(30, 64, 112),
            Padding = new Padding(22, 10, 22, 10)
        };

        var headerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        headerPanel.Controls.Add(headerLayout);

        var titleLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            Text = "Smart Asset Manager",
            AutoEllipsis = true,
            Font = StyleHelpers.CreateFont(18.5f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0)
        };

        var rightLayout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Dock = DockStyle.Right,
            Margin = new Padding(0)
        };
        rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _headerUserLabel = new Label
        {
            AutoSize = true,
            Font = StyleHelpers.CreateFont(10f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = Color.FromArgb(235, 242, 252),
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0),
            MaximumSize = new Size(380, 0),
            TextAlign = ContentAlignment.MiddleRight
        };

        var metaFlow = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 2, 0, 0)
        };

        _headerRoleLabel = new Label
        {
            AutoSize = true,
            Font = StyleHelpers.CreateFont(9f),
            ForeColor = Color.FromArgb(214, 225, 247),
            Margin = new Padding(0, 10, 12, 0),
            Visible = false
        };

        _clockLabel = new Label
        {
            AutoSize = true,
            Font = StyleHelpers.CreateFont(9f),
            ForeColor = Color.FromArgb(214, 225, 247),
            Margin = new Padding(0, 10, 12, 0)
        };

        var refreshButton = new Button { Text = "Refresh" };
        UiTheme.ApplySecondaryButton(refreshButton);
        refreshButton.BackColor = Color.FromArgb(239, 244, 251);
        refreshButton.ForeColor = UiTheme.TextColor;
        refreshButton.Width = 94;
        refreshButton.Click += (_, _) => RefreshCurrentView();

        var logoutButton = new Button { Text = "Logout" };
        UiTheme.ApplyDangerButton(logoutButton);
        logoutButton.Width = 98;
        logoutButton.Click += (_, _) => Logout();

        metaFlow.Controls.Add(_headerRoleLabel);
        metaFlow.Controls.Add(_clockLabel);
        metaFlow.Controls.Add(refreshButton);
        metaFlow.Controls.Add(logoutButton);

        rightLayout.Controls.Add(_headerUserLabel, 0, 0);
        rightLayout.Controls.Add(metaFlow, 0, 1);

        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(rightLayout, 1, 0);
        return headerPanel;
    }

    private Panel BuildSidebar()
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.SidebarColor,
            Padding = new Padding(12)
        };

        var sidebarLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.Controls.Add(sidebarLayout);

        var sidebarHeader = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(2, 0, 2, 8)
        };
        sidebarHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebarHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _sidebarTitleLabel = new Label
        {
            AutoSize = true,
            Text = "Main Menu",
            Font = StyleHelpers.CreateFont(12f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = Color.White,
            Margin = new Padding(0, 0, 0, 4)
        };

        _sidebarSubtitleLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(190, 0),
            Text = "School asset operations and reporting",
            Font = StyleHelpers.CreateFont(8.75f),
            ForeColor = Color.FromArgb(177, 198, 232),
            Margin = new Padding(0, 0, 0, 0)
        };

        sidebarHeader.Controls.Add(_sidebarTitleLabel, 0, 0);
        sidebarHeader.Controls.Add(_sidebarSubtitleLabel, 0, 1);

        _sidebarFooterLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(190, 0),
            Text = "LocalDB | ADO.NET",
            Font = StyleHelpers.CreateFont(9f),
            ForeColor = Color.FromArgb(177, 198, 232),
            Margin = new Padding(4, 10, 4, 0),
            Visible = false
        };

        sidebarLayout.Controls.Add(sidebarHeader, 0, 0);
        sidebarLayout.Controls.Add(new Panel { Name = "NavigationPlaceholder", Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 1);
        sidebarLayout.Controls.Add(_sidebarFooterLabel, 0, 2);

        return sidebar;
    }

    private TableLayoutPanel BuildNavigationHost(Panel sidebar)
    {
        var sidebarLayout = (TableLayoutPanel)sidebar.Controls[0];
        var navigationHost = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 4, 0, 0)
        };

        var navigationLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        navigationHost.Controls.Add(navigationLayout);
        sidebarLayout.Controls.RemoveByKey("NavigationPlaceholder");
        sidebarLayout.Controls.Add(navigationHost, 0, 1);
        return navigationLayout;
    }

    private Panel BuildDashboardHomePanel(
        out FlowLayoutPanel cardsFlow,
        out DataGridView activeLoansGrid,
        out DataGridView recentMaintenanceGrid,
        out InsightChartControl assetsByCategoryChart,
        out FlowLayoutPanel maintenancePriorityFlow,
        out DashboardStatCard totalAssetsCard,
        out DashboardStatCard availableAssetsCard,
        out DashboardStatCard borrowedAssetsCard,
        out DashboardStatCard maintenanceAssetsCard,
        out DashboardStatCard damagedAssetsCard,
        out DashboardStatCard overdueAssetsCard)
    {
        var rootPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.BackgroundColor,
            AutoScroll = true
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        rootPanel.Controls.Add(layout);

        var introLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 14),
            Padding = new Padding(0)
        };
        var pageTitle = new Label
        {
            AutoSize = true,
            Text = "Dashboard",
            Font = StyleHelpers.CreateFont(22f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = UiTheme.TextColor,
            Margin = new Padding(0, 0, 0, 4)
        };
        var pageSubtitle = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(820, 0),
            Text = "Presentation-ready overview of school assets, active loans, maintenance activity, and operational risk.",
            Font = StyleHelpers.CreateFont(11.5f),
            ForeColor = UiTheme.MutedTextColor,
            Margin = new Padding(0)
        };
        introLayout.Controls.Add(pageTitle, 0, 0);
        introLayout.Controls.Add(pageSubtitle, 0, 1);

        var cardsFlowControl = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = DashboardCardHeight,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            AutoScroll = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 16),
            Padding = new Padding(0)
        };
        cardsFlowControl.SizeChanged += (_, _) => UpdateDashboardCardLayout(cardsFlowControl);
        cardsFlow = cardsFlowControl;

        totalAssetsCard = CreateDashboardCard("TA", "Total Assets", UiTheme.AccentColor);
        availableAssetsCard = CreateDashboardCard("AV", "Available", UiTheme.SuccessColor);
        borrowedAssetsCard = CreateDashboardCard("LN", "Borrowed", UiTheme.WarningColor);
        maintenanceAssetsCard = CreateDashboardCard("MT", "Maintenance", Color.FromArgb(244, 114, 182));
        damagedAssetsCard = CreateDashboardCard("DM", "Damaged", UiTheme.DangerColor);
        overdueAssetsCard = CreateDashboardCard("OD", "Overdue", Color.FromArgb(168, 85, 247));

        cardsFlowControl.Controls.AddRange(new Control[]
        {
            totalAssetsCard,
            availableAssetsCard,
            borrowedAssetsCard,
            maintenanceAssetsCard,
            damagedAssetsCard,
            overdueAssetsCard
        });

        var activeLoansCard = UiTheme.CreateCardPanel("Active Loans", "Current borrowed assets with expected return dates and overdue visibility.");
        activeLoansCard.Dock = DockStyle.Top;
        activeLoansCard.Height = 258;
        activeLoansCard.Margin = new Padding(0, 0, 0, 16);
        var activeLoansBody = UiTheme.GetCardBody(activeLoansCard);
        activeLoansGrid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(activeLoansGrid);
        activeLoansBody.Controls.Add(activeLoansGrid);

        var recentMaintenanceCard = UiTheme.CreateCardPanel("Recent Maintenance", "Latest tickets and their current repair status.");
        recentMaintenanceCard.Dock = DockStyle.Top;
        recentMaintenanceCard.Height = 214;
        recentMaintenanceCard.Margin = new Padding(0, 0, 0, 16);
        var recentMaintenanceBody = UiTheme.GetCardBody(recentMaintenanceCard);
        recentMaintenanceGrid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(recentMaintenanceGrid);
        recentMaintenanceBody.Controls.Add(recentMaintenanceGrid);

        var lowerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 1,
            Height = 220,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0, 0, 0, 0),
            Padding = new Padding(0)
        };
        lowerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
        lowerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));

        var categoryCard = UiTheme.CreateCardPanel("Assets by Category", "Inventory distribution by asset category.");
        var categoryBody = UiTheme.GetCardBody(categoryCard);
        assetsByCategoryChart = new InsightChartControl
        {
            Dock = DockStyle.Fill,
            ChartStyle = InsightChartStyle.HorizontalBar,
            ShowLegend = false,
            EmptyMessage = "No category data available."
        };
        categoryBody.Controls.Add(assetsByCategoryChart);

        var priorityCard = UiTheme.CreateCardPanel("Maintenance Priority", "Open maintenance priorities highlighted for quick review.");
        var priorityBody = UiTheme.GetCardBody(priorityCard);
        var priorityLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        priorityLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        priorityLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        var priorityHint = UiTheme.CreateMutedLabel("Priority chips reflect live ticket counts.");
        priorityHint.Margin = new Padding(0, 0, 0, 12);
        maintenancePriorityFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        priorityLayout.Controls.Add(priorityHint, 0, 0);
        priorityLayout.Controls.Add(maintenancePriorityFlow, 0, 1);
        priorityBody.Controls.Add(priorityLayout);

        lowerLayout.Controls.Add(CreateColumnWrapper(categoryCard, 0), 0, 0);
        lowerLayout.Controls.Add(CreateColumnWrapper(priorityCard, 1), 1, 0);

        layout.Controls.Add(introLayout, 0, 0);
        layout.Controls.Add(cardsFlowControl, 0, 1);
        layout.Controls.Add(activeLoansCard, 0, 2);
        layout.Controls.Add(recentMaintenanceCard, 0, 3);
        layout.Controls.Add(lowerLayout, 0, 4);

        return rootPanel;
    }

    private DashboardStatCard CreateDashboardCard(string shortCode, string title, Color accentColor)
    {
        return new DashboardStatCard(shortCode, title, accentColor)
        {
            Size = new Size(DashboardCardWidth, DashboardCardHeight),
            Margin = new Padding(0, 0, DashboardCardGap, DashboardCardGap)
        };
    }

    private static Panel CreateColumnWrapper(Control content, int column)
    {
        var wrapper = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(column == 0 ? 0 : 8, 0, column == 0 ? 8 : 0, 0),
            Margin = new Padding(0)
        };
        content.Dock = DockStyle.Fill;
        wrapper.Controls.Add(content);
        return wrapper;
    }

    private void AddNavigationItems(TableLayoutPanel navigationLayout)
    {
        AddNavigationItem(navigationLayout, "Dashboard", ShowDashboard);
        AddNavigationItem(navigationLayout, "Assets", OpenAssets);

        if (SessionManager.IsAdmin)
        {
            AddNavigationItem(navigationLayout, "Categories", OpenCategories);
        }

        if (SessionManager.IsAdmin || SessionManager.IsStaff)
        {
            AddNavigationItem(navigationLayout, "Borrowers", OpenBorrowers);
            AddNavigationItem(navigationLayout, "Loans", OpenLoans);
            AddNavigationItem(navigationLayout, "Returns", OpenReturns);
            AddNavigationItem(navigationLayout, "Maintenance", OpenMaintenance);
        }

        AddNavigationItem(navigationLayout, "Reports", OpenReports);

        if (SessionManager.IsAdmin)
        {
            AddNavigationItem(navigationLayout, "Users", OpenUsers);
        }

        AddNavigationItem(navigationLayout, "Settings", OpenSettings);
        AddNavigationItem(navigationLayout, "Logout", Logout, isDestructive: true, trackSelection: false);
    }

    private void AddNavigationItem(TableLayoutPanel navigationLayout, string key, Action action, bool isDestructive = false, bool trackSelection = true)
    {
        var navItem = new SidebarNavItem(key, isDestructive)
        {
            Dock = DockStyle.Top
        };

        navItem.Click += (_, _) => action();

        if (trackSelection)
        {
            _navigationItems[key] = navItem;
        }

        var rowIndex = navigationLayout.RowCount;
        navigationLayout.RowCount++;
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        navigationLayout.Controls.Add(navItem, 0, rowIndex);
    }

    private void ShowDashboard()
    {
        ActivateNavigation("Dashboard");
        ShowDashboardHome();
    }

    private void OpenAssets()
    {
        ActivateNavigation("Assets");
        OpenModule("Assets", () => new AssetsForm(_services));
    }

    private void OpenCategories()
    {
        ActivateNavigation("Categories");
        OpenModule("Categories", () => new CategoriesForm(_services));
    }

    private void OpenBorrowers()
    {
        ActivateNavigation("Borrowers");
        OpenModule("Borrowers", () => new BorrowersForm(_services));
    }

    private void OpenLoans()
    {
        ActivateNavigation("Loans");
        OpenModule("Loans", () => new LoansForm(_services));
    }

    private void OpenReturns()
    {
        ActivateNavigation("Returns");
        OpenModule("Returns", () => new ReturnForm(_services));
    }

    private void OpenMaintenance()
    {
        ActivateNavigation("Maintenance");
        OpenModule("Maintenance", () => new MaintenanceForm(_services));
    }

    private void OpenReports()
    {
        ActivateNavigation("Reports");
        OpenModule("Reports", () => new ReportsForm(_services));
    }

    private void OpenUsers()
    {
        ActivateNavigation("Users");
        OpenModule("Users", () => new UsersForm(_services));
    }

    private void OpenSettings()
    {
        ActivateNavigation("Settings");
        OpenModule("Settings", () => new SettingsForm(_services));
    }

    private void ShowDashboardHome()
    {
        CloseCurrentModuleIfAny();
        _currentViewFactory = null;
        _currentViewKey = "Dashboard";
        _contentPanel.Controls.Clear();
        _contentPanel.Controls.Add(_dashboardHomePanel);
        UpdateDashboardCardLayout();
        LoadDashboardData();
    }

    private void OpenModule(string key, Func<Form> factory)
    {
        CloseCurrentModuleIfAny();
        _currentViewKey = key;
        _currentViewFactory = factory;
        _contentPanel.Controls.Clear();

        var moduleForm = factory();
        _contentPanel.Controls.Add(moduleForm);
        moduleForm.Show();
    }

    private void RefreshCurrentView()
    {
        if (string.Equals(_currentViewKey, "Dashboard", StringComparison.OrdinalIgnoreCase))
        {
            LoadDashboardData();
            return;
        }

        if (_currentViewFactory is not null)
        {
            OpenModule(_currentViewKey, _currentViewFactory);
        }
    }

    private void CloseCurrentModuleIfAny()
    {
        if (_contentPanel.Controls.Count == 1 && _contentPanel.Controls[0] is Form openForm)
        {
            openForm.Close();
            openForm.Dispose();
        }
    }

    private void ActivateNavigation(string key)
    {
        foreach (var pair in _navigationItems)
        {
            pair.Value.IsActive = string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase);
        }
    }

    private void LoadDashboardData()
    {
        try
        {
            var stats = _services.Dashboard.GetStats();
            _totalAssetsCard.SetValue(stats.TotalAssets);
            _availableAssetsCard.SetValue(stats.AvailableAssets);
            _borrowedAssetsCard.SetValue(stats.BorrowedAssets);
            _maintenanceAssetsCard.SetValue(stats.MaintenanceAssets);
            _damagedAssetsCard.SetValue(stats.DamagedAssets);
            _overdueAssetsCard.SetValue(stats.OverdueAssets);

            _activeLoansGrid.DataSource = _services.Dashboard.GetActiveLoans();
            UiTheme.ApplyStatusColors(_activeLoansGrid, "LoanStatus");

            _recentMaintenanceGrid.DataSource = _services.Dashboard.GetRecentMaintenance();
            UiTheme.ApplyStatusColors(_recentMaintenanceGrid, "TicketStatus");
            UiTheme.ApplyStatusColors(_recentMaintenanceGrid, "Priority");

            LoadCategoryChart(_services.Dashboard.GetAssetsByCategory());
            LoadMaintenancePrioritySummary(_services.Dashboard.GetMaintenancePrioritySummary());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadCategoryChart(DataTable table)
    {
        var data = table.Rows
            .Cast<DataRow>()
            .Select((row, index) => new InsightChartPoint(
                row["Category"].ToString() ?? "Unknown",
                Convert.ToDecimal(row["AssetCount"]),
                index % 2 == 0 ? UiTheme.AccentColor : Color.FromArgb(14, 165, 233)))
            .ToArray();

        _assetsByCategoryChart.SetData(data);
    }

    private void LoadMaintenancePrioritySummary(DataTable table)
    {
        _maintenancePriorityFlow.Controls.Clear();

        if (table.Rows.Count == 0)
        {
            _maintenancePriorityFlow.Controls.Add(UiTheme.CreateMutedLabel("No maintenance tickets yet."));
            return;
        }

        foreach (DataRow row in table.Rows)
        {
            var priority = row["Priority"].ToString() ?? "Unknown";
            var count = Convert.ToInt32(row["TicketCount"]);
            var chip = UiTheme.CreateMetricChip($"{priority} {count}", UiTheme.GetStatusColor(priority));
            _maintenancePriorityFlow.Controls.Add(chip);
        }
    }

    private void UpdateDashboardCardLayout()
    {
        UpdateDashboardCardLayout(_dashboardCardsFlow);
    }

    private static void UpdateDashboardCardLayout(FlowLayoutPanel cardsFlow)
    {
        if (cardsFlow.Width <= 0)
        {
            return;
        }

        var availableWidth = Math.Max(DashboardCardWidth, cardsFlow.ClientSize.Width);
        var itemsPerRow = Math.Max(1, (availableWidth + DashboardCardGap) / (DashboardCardWidth + DashboardCardGap));
        var rows = (int)Math.Ceiling(cardsFlow.Controls.Count / (double)itemsPerRow);
        cardsFlow.Height = (rows * (DashboardCardHeight + DashboardCardGap)) - DashboardCardGap;
    }

    private void UpdateClock()
    {
        _clockLabel.Text = DateTime.Now.ToString("dd MMM  HH:mm");
    }

    private void UpdateUserSummary()
    {
        var role = SessionManager.CurrentUser?.Role ?? "User";
        var fullName = SessionManager.CurrentUser?.FullName ?? "Unknown";
        _headerUserLabel.Text = $"{fullName} ({role})";
        _headerRoleLabel.Text = string.Empty;
    }

    private void Logout()
    {
        LogoutRequested = true;
        Close();
    }
}
