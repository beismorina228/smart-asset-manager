using System.Data;
using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Models;

namespace SmartAssetManager.WinForms.Services;

internal sealed class DashboardService : DbServiceBase
{
    public DashboardService(DbConnectionFactory connectionFactory)
        : base(connectionFactory)
    {
    }

    public DashboardStats GetStats()
    {
        const string sql = """
            SELECT
                (SELECT COUNT(1) FROM dbo.Assets) AS TotalAssets,
                (SELECT COUNT(1) FROM dbo.Assets WHERE Status = 'Available') AS AvailableAssets,
                (SELECT COUNT(1) FROM dbo.Assets WHERE Status = 'Borrowed') AS BorrowedAssets,
                (SELECT COUNT(1) FROM dbo.Assets WHERE Status = 'In Maintenance') AS MaintenanceAssets,
                (SELECT COUNT(1) FROM dbo.Assets WHERE Status = 'Damaged') AS DamagedAssets,
                (SELECT COUNT(1) FROM dbo.Loans WHERE IsReturned = 0 AND ExpectedReturnDate < CAST(GETDATE() AS date)) AS OverdueAssets;
            """;

        var table = GetDataTable(sql);
        var row = table.Rows[0];

        return new DashboardStats
        {
            TotalAssets = Convert.ToInt32(row["TotalAssets"]),
            AvailableAssets = Convert.ToInt32(row["AvailableAssets"]),
            BorrowedAssets = Convert.ToInt32(row["BorrowedAssets"]),
            MaintenanceAssets = Convert.ToInt32(row["MaintenanceAssets"]),
            DamagedAssets = Convert.ToInt32(row["DamagedAssets"]),
            OverdueAssets = Convert.ToInt32(row["OverdueAssets"])
        };
    }

    public DataTable GetActiveLoans()
    {
        const string sql = """
            SELECT
                a.AssetName,
                a.SerialNumber,
                CONCAT(b.FirstName, ' ', b.LastName) AS Borrower,
                l.LoanDate,
                l.ExpectedReturnDate,
                CASE
                    WHEN l.ExpectedReturnDate < CAST(GETDATE() AS date)
                    THEN 'Overdue'
                    WHEN l.ExpectedReturnDate = CAST(GETDATE() AS date)
                    THEN 'Due Today'
                    ELSE 'Active'
                END AS LoanStatus
            FROM dbo.Loans l
            INNER JOIN dbo.Assets a ON l.AssetId = a.AssetId
            INNER JOIN dbo.Borrowers b ON l.BorrowerId = b.BorrowerId
            WHERE l.IsReturned = 0
            ORDER BY l.ExpectedReturnDate, a.AssetName;
            """;

        return GetDataTable(sql);
    }

    public DataTable GetAssetsByCategory()
    {
        const string sql = """
            SELECT c.Name AS Category, COUNT(a.AssetId) AS AssetCount
            FROM dbo.Categories c
            LEFT JOIN dbo.Assets a ON c.CategoryId = a.CategoryId
            GROUP BY c.Name
            ORDER BY c.Name;
            """;

        return GetDataTable(sql);
    }

    public DataTable GetRecentMaintenance()
    {
        const string sql = """
            SELECT TOP (8)
                a.AssetName,
                mt.Priority,
                mt.TicketStatus,
                mt.OpenDate,
                mt.ProblemDescription
            FROM dbo.MaintenanceTickets mt
            INNER JOIN dbo.Assets a ON mt.AssetId = a.AssetId
            ORDER BY mt.OpenDate DESC, mt.TicketId DESC;
            """;

        return GetDataTable(sql);
    }

    public DataTable GetMaintenancePrioritySummary()
    {
        const string sql = """
            SELECT Priority, COUNT(1) AS TicketCount
            FROM dbo.MaintenanceTickets
            GROUP BY Priority
            ORDER BY
                CASE Priority
                    WHEN 'Critical' THEN 1
                    WHEN 'High' THEN 2
                    WHEN 'Medium' THEN 3
                    ELSE 4
                END;
            """;

        return GetDataTable(sql);
    }
}
