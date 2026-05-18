using SmartAssetManager.WinForms.Data;

namespace SmartAssetManager.WinForms.Services;

internal sealed class ServiceRegistry
{
    public ServiceRegistry(DbConnectionFactory connectionFactory)
    {
        ActivityLogs = new ActivityLogService(connectionFactory);
        Auth = new AuthService(connectionFactory, ActivityLogs);
        Categories = new CategoryService(connectionFactory, ActivityLogs);
        Assets = new AssetService(connectionFactory, ActivityLogs);
        Borrowers = new BorrowerService(connectionFactory, ActivityLogs);
        Loans = new LoanService(connectionFactory, ActivityLogs);
        Maintenance = new MaintenanceService(connectionFactory, ActivityLogs);
        Reports = new ReportService(connectionFactory);
        Dashboard = new DashboardService(connectionFactory);
        Users = new UserService(connectionFactory, ActivityLogs);
        Settings = new SettingsService(connectionFactory);
    }

    public ActivityLogService ActivityLogs { get; }
    public AuthService Auth { get; }
    public CategoryService Categories { get; }
    public AssetService Assets { get; }
    public BorrowerService Borrowers { get; }
    public LoanService Loans { get; }
    public MaintenanceService Maintenance { get; }
    public ReportService Reports { get; }
    public DashboardService Dashboard { get; }
    public UserService Users { get; }
    public SettingsService Settings { get; }
}
