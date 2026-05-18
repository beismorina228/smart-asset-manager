using Microsoft.Data.SqlClient;
using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Services;

internal sealed class AuthService : DbServiceBase
{
    private readonly ActivityLogService _activityLogService;

    public AuthService(DbConnectionFactory connectionFactory, ActivityLogService activityLogService)
        : base(connectionFactory)
    {
        _activityLogService = activityLogService;
    }

    public AppUser? Authenticate(string username, string password)
    {
        const string sql = """
            SELECT TOP 1 UserId, Username, FullName, Role, IsActive, PasswordHash
            FROM dbo.Users
            WHERE Username = @Username;
            """;

        var table = GetDataTable(sql, Parameter("@Username", username.Trim()));
        if (table.Rows.Count == 0)
        {
            return null;
        }

        var row = table.Rows[0];
        if (!(bool)row["IsActive"])
        {
            throw new InvalidOperationException("This user account is inactive.");
        }

        if (!PasswordHelper.VerifyPassword(password, row["PasswordHash"].ToString() ?? string.Empty))
        {
            return null;
        }

        var user = new AppUser
        {
            UserId = Convert.ToInt32(row["UserId"]),
            Username = row["Username"].ToString() ?? string.Empty,
            FullName = row["FullName"].ToString() ?? string.Empty,
            Role = row["Role"].ToString() ?? string.Empty,
            IsActive = (bool)row["IsActive"]
        };

        ExecuteNonQuery(
            "UPDATE dbo.Users SET LastLoginAt = GETDATE() WHERE UserId = @UserId;",
            Parameter("@UserId", user.UserId));

        _activityLogService.Log(user.UserId, "Login", "Users", user.UserId, $"User {user.Username} signed in.");
        return user;
    }
}
