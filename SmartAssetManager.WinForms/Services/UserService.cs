using System.Data;
using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Services;

internal sealed class UserService : DbServiceBase
{
    private readonly ActivityLogService _activityLogService;

    public UserService(DbConnectionFactory connectionFactory, ActivityLogService activityLogService)
        : base(connectionFactory)
    {
        _activityLogService = activityLogService;
    }

    public DataTable GetUsers()
    {
        const string sql = """
            SELECT UserId, Username, FullName, Role, IsActive, CreatedAt, LastLoginAt
            FROM dbo.Users
            ORDER BY Username;
            """;

        return GetDataTable(sql);
    }

    public DataTable GetUserLookup()
    {
        const string sql = """
            SELECT UserId AS Id, FullName AS Name
            FROM dbo.Users
            WHERE IsActive = 1
            ORDER BY FullName;
            """;

        return GetDataTable(sql);
    }

    public void AddUser(UserRecord user, int actorUserId)
    {
        ValidateUser(user, requirePassword: true);
        EnsureUsernameIsUnique(user.Username, user.UserId);

        const string sql = """
            INSERT INTO dbo.Users (Username, FullName, PasswordHash, Role, IsActive)
            VALUES (@Username, @FullName, @PasswordHash, @Role, @IsActive);
            SELECT SCOPE_IDENTITY();
            """;

        var userId = Convert.ToInt32(
            ExecuteScalar(
                sql,
                Parameter("@Username", user.Username.Trim()),
                Parameter("@FullName", user.FullName.Trim()),
                Parameter("@PasswordHash", PasswordHelper.HashPassword(user.Password)),
                Parameter("@Role", user.Role.Trim()),
                Parameter("@IsActive", user.IsActive)) ?? 0);

        _activityLogService.Log(actorUserId, "Create", "Users", userId, $"Created user {user.Username}.");
    }

    public void UpdateUser(UserRecord user, int actorUserId)
    {
        ValidateUser(user, requirePassword: false);
        EnsureUsernameIsUnique(user.Username, user.UserId);

        var sql = """
            UPDATE dbo.Users
            SET Username = @Username,
                FullName = @FullName,
                Role = @Role,
                IsActive = @IsActive
            """;

        var parameters = new List<Microsoft.Data.SqlClient.SqlParameter>
        {
            Parameter("@Username", user.Username.Trim()),
            Parameter("@FullName", user.FullName.Trim()),
            Parameter("@Role", user.Role.Trim()),
            Parameter("@IsActive", user.IsActive),
            Parameter("@UserId", user.UserId)
        };

        if (string.IsNullOrWhiteSpace(user.Password))
        {
            sql += " WHERE UserId = @UserId;";
        }
        else
        {
            sql += ", PasswordHash = @PasswordHash WHERE UserId = @UserId;";
            parameters.Add(Parameter("@PasswordHash", PasswordHelper.HashPassword(user.Password)));
        }

        ExecuteNonQuery(sql, parameters.ToArray());
        _activityLogService.Log(actorUserId, "Update", "Users", user.UserId, $"Updated user {user.Username}.");
    }

    public void DeleteUser(int userId, int actorUserId)
    {
        var role = ExecuteScalar("SELECT Role FROM dbo.Users WHERE UserId = @UserId;", Parameter("@UserId", userId))?.ToString() ?? string.Empty;
        if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            var adminCount = Convert.ToInt32(ExecuteScalar("SELECT COUNT(1) FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1;") ?? 0);
            if (adminCount <= 1)
            {
                throw new InvalidOperationException("The last active admin account cannot be deleted.");
            }
        }

        ExecuteNonQuery("DELETE FROM dbo.Users WHERE UserId = @UserId;", Parameter("@UserId", userId));
        _activityLogService.Log(actorUserId, "Delete", "Users", userId, $"Deleted user #{userId}.");
    }

    public void ChangePassword(int userId, string currentPassword, string newPassword)
    {
        const string sql = "SELECT PasswordHash FROM dbo.Users WHERE UserId = @UserId;";
        var existingHash = ExecuteScalar(sql, Parameter("@UserId", userId))?.ToString() ?? string.Empty;

        if (!PasswordHelper.VerifyPassword(currentPassword, existingHash))
        {
            throw new InvalidOperationException("The current password is incorrect.");
        }

        ExecuteNonQuery(
            "UPDATE dbo.Users SET PasswordHash = @PasswordHash WHERE UserId = @UserId;",
            Parameter("@PasswordHash", PasswordHelper.HashPassword(newPassword)),
            Parameter("@UserId", userId));

        _activityLogService.Log(userId, "PasswordChange", "Users", userId, "Changed account password.");
    }

    private void EnsureUsernameIsUnique(string username, int userId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Users
            WHERE Username = @Username AND UserId <> @UserId;
            """;

        var duplicateCount = Convert.ToInt32(
            ExecuteScalar(
                sql,
                Parameter("@Username", username.Trim()),
                Parameter("@UserId", userId)) ?? 0);

        if (duplicateCount > 0)
        {
            throw new InvalidOperationException("Duplicate usernames are not allowed.");
        }
    }

    private static void ValidateUser(UserRecord user, bool requirePassword)
    {
        if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.FullName))
        {
            throw new InvalidOperationException("Username and full name are required.");
        }

        if (requirePassword && string.IsNullOrWhiteSpace(user.Password))
        {
            throw new InvalidOperationException("Password is required when creating a user.");
        }
    }
}
