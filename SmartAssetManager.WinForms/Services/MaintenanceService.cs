using System.Data;
using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Models;

namespace SmartAssetManager.WinForms.Services;

internal sealed class MaintenanceService : DbServiceBase
{
    private readonly ActivityLogService _activityLogService;

    public MaintenanceService(DbConnectionFactory connectionFactory, ActivityLogService activityLogService)
        : base(connectionFactory)
    {
        _activityLogService = activityLogService;
    }

    public DataTable GetTickets(string status = "", string priority = "", string searchText = "")
    {
        const string sql = """
            SELECT
                mt.TicketId,
                mt.AssetId,
                mt.ReportedByUserId,
                a.AssetName,
                a.SerialNumber,
                u.FullName AS ReportedBy,
                mt.ProblemDescription,
                mt.Priority,
                mt.TicketStatus,
                mt.OpenDate,
                mt.ResolvedDate,
                mt.RepairCost,
                mt.ResolutionNotes
            FROM dbo.MaintenanceTickets mt
            INNER JOIN dbo.Assets a ON mt.AssetId = a.AssetId
            INNER JOIN dbo.Users u ON mt.ReportedByUserId = u.UserId
            WHERE (@Status = '' OR mt.TicketStatus = @Status)
              AND (@Priority = '' OR mt.Priority = @Priority)
              AND (@SearchText = '' OR a.AssetName LIKE @SearchLike OR a.SerialNumber LIKE @SearchLike OR mt.ProblemDescription LIKE @SearchLike)
            ORDER BY
                CASE mt.Priority
                    WHEN 'Critical' THEN 1
                    WHEN 'High' THEN 2
                    WHEN 'Medium' THEN 3
                    ELSE 4
                END,
                mt.OpenDate DESC;
            """;

        return GetDataTable(
            sql,
            Parameter("@Status", status.Trim()),
            Parameter("@Priority", priority.Trim()),
            Parameter("@SearchText", searchText.Trim()),
            Parameter("@SearchLike", $"%{searchText.Trim()}%"));
    }

    public void AddTicket(MaintenanceTicketRecord ticket, int userId)
    {
        ValidateTicket(ticket);
        const string sql = """
            INSERT INTO dbo.MaintenanceTickets
            (
                AssetId,
                ReportedByUserId,
                ProblemDescription,
                Priority,
                TicketStatus,
                OpenDate,
                ResolvedDate,
                RepairCost,
                ResolutionNotes
            )
            VALUES
            (
                @AssetId,
                @ReportedByUserId,
                @ProblemDescription,
                @Priority,
                @TicketStatus,
                @OpenDate,
                @ResolvedDate,
                @RepairCost,
                @ResolutionNotes
            );
            SELECT SCOPE_IDENTITY();
            """;

        var ticketId = Convert.ToInt32(
            ExecuteScalar(
                sql,
                Parameter("@AssetId", ticket.AssetId),
                Parameter("@ReportedByUserId", ticket.ReportedByUserId),
                Parameter("@ProblemDescription", ticket.ProblemDescription.Trim()),
                Parameter("@Priority", ticket.Priority.Trim()),
                Parameter("@TicketStatus", ticket.TicketStatus.Trim()),
                Parameter("@OpenDate", ticket.OpenDate.Date),
                Parameter("@ResolvedDate", ticket.ResolvedDate),
                Parameter("@RepairCost", ticket.RepairCost),
                Parameter("@ResolutionNotes", ticket.ResolutionNotes.Trim())) ?? 0);

        UpdateAssetStatusForTicket(ticket.AssetId, ticket.TicketStatus);
        _activityLogService.Log(userId, "Create", "MaintenanceTickets", ticketId, $"Created maintenance ticket for asset #{ticket.AssetId}.");
    }

    public void UpdateTicket(MaintenanceTicketRecord ticket, int userId)
    {
        ValidateTicket(ticket);
        const string sql = """
            UPDATE dbo.MaintenanceTickets
            SET AssetId = @AssetId,
                ReportedByUserId = @ReportedByUserId,
                ProblemDescription = @ProblemDescription,
                Priority = @Priority,
                TicketStatus = @TicketStatus,
                OpenDate = @OpenDate,
                ResolvedDate = @ResolvedDate,
                RepairCost = @RepairCost,
                ResolutionNotes = @ResolutionNotes,
                UpdatedAt = GETDATE()
            WHERE TicketId = @TicketId;
            """;

        ExecuteNonQuery(
            sql,
            Parameter("@AssetId", ticket.AssetId),
            Parameter("@ReportedByUserId", ticket.ReportedByUserId),
            Parameter("@ProblemDescription", ticket.ProblemDescription.Trim()),
            Parameter("@Priority", ticket.Priority.Trim()),
            Parameter("@TicketStatus", ticket.TicketStatus.Trim()),
            Parameter("@OpenDate", ticket.OpenDate.Date),
            Parameter("@ResolvedDate", ticket.ResolvedDate),
            Parameter("@RepairCost", ticket.RepairCost),
            Parameter("@ResolutionNotes", ticket.ResolutionNotes.Trim()),
            Parameter("@TicketId", ticket.TicketId));

        UpdateAssetStatusForTicket(ticket.AssetId, ticket.TicketStatus);
        _activityLogService.Log(userId, "Update", "MaintenanceTickets", ticket.TicketId, $"Updated maintenance ticket #{ticket.TicketId}.");
    }

    public void DeleteTicket(int ticketId, int userId)
    {
        var assetId = Convert.ToInt32(
            ExecuteScalar(
                "SELECT AssetId FROM dbo.MaintenanceTickets WHERE TicketId = @TicketId;",
                Parameter("@TicketId", ticketId)) ?? 0);

        ExecuteNonQuery("DELETE FROM dbo.MaintenanceTickets WHERE TicketId = @TicketId;", Parameter("@TicketId", ticketId));

        if (assetId > 0)
        {
            var openTickets = Convert.ToInt32(
                ExecuteScalar(
                    "SELECT COUNT(1) FROM dbo.MaintenanceTickets WHERE AssetId = @AssetId AND TicketStatus IN ('Open', 'In Progress');",
                    Parameter("@AssetId", assetId)) ?? 0);

            if (openTickets == 0)
            {
                ExecuteNonQuery(
                    "UPDATE dbo.Assets SET Status = 'Available', UpdatedAt = GETDATE() WHERE AssetId = @AssetId AND Status = 'In Maintenance';",
                    Parameter("@AssetId", assetId));
            }
        }

        _activityLogService.Log(userId, "Delete", "MaintenanceTickets", ticketId, $"Deleted maintenance ticket #{ticketId}.");
    }

    public DataTable GetPrioritySummary()
    {
        const string sql = """
            SELECT Priority, COUNT(1) AS TicketCount
            FROM dbo.MaintenanceTickets
            WHERE TicketStatus IN ('Open', 'In Progress')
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

    private void UpdateAssetStatusForTicket(int assetId, string ticketStatus)
    {
        var assetStatus = ticketStatus switch
        {
            "Resolved" => "Available",
            "Cancelled" => "Available",
            _ => "In Maintenance"
        };

        ExecuteNonQuery(
            "UPDATE dbo.Assets SET Status = @Status, UpdatedAt = GETDATE() WHERE AssetId = @AssetId;",
            Parameter("@Status", assetStatus),
            Parameter("@AssetId", assetId));
    }

    private static void ValidateTicket(MaintenanceTicketRecord ticket)
    {
        if (string.IsNullOrWhiteSpace(ticket.ProblemDescription))
        {
            throw new InvalidOperationException("Problem description is required.");
        }

        if (ticket.RepairCost < 0)
        {
            throw new InvalidOperationException("Repair cost cannot be negative.");
        }
    }
}
