using System.Data;
using SmartAssetManager.WinForms.Data;

namespace SmartAssetManager.WinForms.Services;

internal sealed class ReportService : DbServiceBase
{
    public ReportService(DbConnectionFactory connectionFactory)
        : base(connectionFactory)
    {
    }

    public DataTable GetReport(string reportType)
    {
        return reportType switch
        {
            "Available assets" => GetAvailableAssets(),
            "Borrowed assets" => GetBorrowedAssets(),
            "Damaged assets" => GetDamagedAssets(),
            "Maintenance assets" => GetMaintenanceAssets(),
            "Overdue loans" => GetOverdueLoans(),
            "Assets by category" => GetAssetsByCategory(),
            "Maintenance cost summary" => GetMaintenanceCostSummary(),
            "Monthly maintenance report" => GetMonthlyMaintenanceReport(),
            _ => GetAvailableAssets()
        };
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

    public DataTable GetAssetsByStatusSummary()
    {
        const string sql = """
            SELECT Status, COUNT(1) AS AssetCount
            FROM dbo.Assets
            GROUP BY Status
            ORDER BY Status;
            """;

        return GetDataTable(sql);
    }

    private DataTable GetAvailableAssets()
    {
        const string sql = """
            SELECT AssetName, SerialNumber, Brand, Model, Location, Status
            FROM dbo.Assets
            WHERE Status = 'Available'
            ORDER BY AssetName;
            """;

        return GetDataTable(sql);
    }

    private DataTable GetBorrowedAssets()
    {
        const string sql = """
            SELECT a.AssetName, a.SerialNumber, CONCAT(b.FirstName, ' ', b.LastName) AS Borrower, l.LoanDate, l.ExpectedReturnDate
            FROM dbo.Loans l
            INNER JOIN dbo.Assets a ON l.AssetId = a.AssetId
            INNER JOIN dbo.Borrowers b ON l.BorrowerId = b.BorrowerId
            WHERE l.IsReturned = 0
            ORDER BY l.ExpectedReturnDate;
            """;

        return GetDataTable(sql);
    }

    private DataTable GetDamagedAssets()
    {
        const string sql = """
            SELECT AssetName, SerialNumber, Brand, Model, Location, Status
            FROM dbo.Assets
            WHERE Status = 'Damaged'
            ORDER BY AssetName;
            """;

        return GetDataTable(sql);
    }

    private DataTable GetMaintenanceAssets()
    {
        const string sql = """
            SELECT a.AssetName, a.SerialNumber, mt.Priority, mt.TicketStatus, mt.OpenDate, mt.ProblemDescription
            FROM dbo.MaintenanceTickets mt
            INNER JOIN dbo.Assets a ON mt.AssetId = a.AssetId
            WHERE mt.TicketStatus IN ('Open', 'In Progress')
            ORDER BY mt.OpenDate DESC;
            """;

        return GetDataTable(sql);
    }

    private DataTable GetOverdueLoans()
    {
        const string sql = """
            SELECT
                a.AssetName,
                a.SerialNumber,
                CONCAT(b.FirstName, ' ', b.LastName) AS Borrower,
                l.LoanDate,
                l.ExpectedReturnDate,
                DATEDIFF(day, l.ExpectedReturnDate, CAST(GETDATE() AS date)) AS DaysOverdue
            FROM dbo.Loans l
            INNER JOIN dbo.Assets a ON l.AssetId = a.AssetId
            INNER JOIN dbo.Borrowers b ON l.BorrowerId = b.BorrowerId
            WHERE l.IsReturned = 0 AND l.ExpectedReturnDate < CAST(GETDATE() AS date)
            ORDER BY DaysOverdue DESC;
            """;

        return GetDataTable(sql);
    }

    private DataTable GetAssetsByCategory()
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

    private DataTable GetMaintenanceCostSummary()
    {
        const string sql = """
            SELECT
                COUNT(1) AS TicketCount,
                SUM(CASE WHEN TicketStatus = 'Resolved' THEN 1 ELSE 0 END) AS ResolvedTickets,
                SUM(CASE WHEN TicketStatus IN ('Open', 'In Progress') THEN 1 ELSE 0 END) AS ActiveTickets,
                CAST(ISNULL(SUM(RepairCost), 0) AS decimal(10,2)) AS TotalRepairCost,
                CAST(ISNULL(AVG(CASE WHEN RepairCost > 0 THEN RepairCost END), 0) AS decimal(10,2)) AS AverageRepairCost
            FROM dbo.MaintenanceTickets;
            """;

        return GetDataTable(sql);
    }

    private DataTable GetMonthlyMaintenanceReport()
    {
        const string sql = """
            SELECT
                FORMAT(OpenDate, 'yyyy-MM') AS [Month],
                COUNT(1) AS TicketCount,
                CAST(SUM(RepairCost) AS decimal(10,2)) AS TotalRepairCost
            FROM dbo.MaintenanceTickets
            GROUP BY FORMAT(OpenDate, 'yyyy-MM')
            ORDER BY [Month];
            """;

        return GetDataTable(sql);
    }
}
