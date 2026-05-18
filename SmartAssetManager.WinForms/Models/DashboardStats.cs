namespace SmartAssetManager.WinForms.Models;

internal sealed class DashboardStats
{
    public int TotalAssets { get; set; }
    public int AvailableAssets { get; set; }
    public int BorrowedAssets { get; set; }
    public int MaintenanceAssets { get; set; }
    public int DamagedAssets { get; set; }
    public int OverdueAssets { get; set; }
}
