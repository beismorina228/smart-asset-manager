using System.Data;
using SmartAssetManager.WinForms.Data;

namespace SmartAssetManager.WinForms.Services;

internal sealed class ActivityLogService : DbServiceBase
{
    public ActivityLogService(DbConnectionFactory connectionFactory)
        : base(connectionFactory)
    {
    }

    public void Log(int? userId, string actionType, string entityName, int? entityId, string description)
    {
        try
        {
            const string sql = """
                INSERT INTO dbo.ActivityLog (UserId, ActionType, EntityName, EntityId, Description)
                VALUES (@UserId, @ActionType, @EntityName, @EntityId, @Description);
                """;

            ExecuteNonQuery(
                sql,
                Parameter("@UserId", userId),
                Parameter("@ActionType", actionType),
                Parameter("@EntityName", entityName),
                Parameter("@EntityId", entityId),
                Parameter("@Description", description));
        }
        catch
        {
            // Logging should not block the main workflow in a demo app.
        }
    }

    public DataTable GetRecentActivities(int topCount = 10)
    {
        const string sql = """
            SELECT TOP (@TopCount)
                al.LogId,
                COALESCE(u.FullName, 'System') AS [User],
                al.ActionType,
                al.EntityName,
                al.Description,
                al.CreatedAt
            FROM dbo.ActivityLog al
            LEFT JOIN dbo.Users u ON al.UserId = u.UserId
            ORDER BY al.CreatedAt DESC;
            """;

        return GetDataTable(sql, Parameter("@TopCount", topCount));
    }
}
