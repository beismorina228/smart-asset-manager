using System.Data;
using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Services;

internal sealed class BorrowerService : DbServiceBase
{
    private readonly ActivityLogService _activityLogService;

    public BorrowerService(DbConnectionFactory connectionFactory, ActivityLogService activityLogService)
        : base(connectionFactory)
    {
        _activityLogService = activityLogService;
    }

    public DataTable GetBorrowers(string searchText = "", string borrowerType = "")
    {
        const string sql = """
            SELECT
                BorrowerId,
                FirstName,
                LastName,
                BorrowerType,
                Email,
                Phone,
                ClassOrDepartment,
                IsActive,
                CreatedAt
            FROM dbo.Borrowers
            WHERE (@SearchText = '' OR FirstName LIKE @SearchLike OR LastName LIKE @SearchLike OR Email LIKE @SearchLike OR ClassOrDepartment LIKE @SearchLike)
              AND (@BorrowerType = '' OR BorrowerType = @BorrowerType)
            ORDER BY LastName, FirstName;
            """;

        return GetDataTable(
            sql,
            Parameter("@SearchText", searchText.Trim()),
            Parameter("@SearchLike", $"%{searchText.Trim()}%"),
            Parameter("@BorrowerType", borrowerType.Trim()));
    }

    public DataTable GetBorrowerLookup()
    {
        const string sql = """
            SELECT BorrowerId AS Id, CONCAT(FirstName, ' ', LastName, ' (', BorrowerType, ')') AS Name
            FROM dbo.Borrowers
            WHERE IsActive = 1
            ORDER BY LastName, FirstName;
            """;

        return GetDataTable(sql);
    }

    public void AddBorrower(BorrowerRecord borrower, int userId)
    {
        ValidateBorrower(borrower);
        const string sql = """
            INSERT INTO dbo.Borrowers
            (
                FirstName,
                LastName,
                BorrowerType,
                Email,
                Phone,
                ClassOrDepartment,
                IsActive
            )
            VALUES
            (
                @FirstName,
                @LastName,
                @BorrowerType,
                @Email,
                @Phone,
                @ClassOrDepartment,
                @IsActive
            );
            SELECT SCOPE_IDENTITY();
            """;

        var borrowerId = Convert.ToInt32(
            ExecuteScalar(
                sql,
                Parameter("@FirstName", borrower.FirstName.Trim()),
                Parameter("@LastName", borrower.LastName.Trim()),
                Parameter("@BorrowerType", borrower.BorrowerType.Trim()),
                Parameter("@Email", borrower.Email.Trim()),
                Parameter("@Phone", borrower.Phone.Trim()),
                Parameter("@ClassOrDepartment", borrower.ClassOrDepartment.Trim()),
                Parameter("@IsActive", borrower.IsActive)) ?? 0);

        _activityLogService.Log(userId, "Create", "Borrowers", borrowerId, $"Created borrower {borrower.FirstName} {borrower.LastName}.");
    }

    public void UpdateBorrower(BorrowerRecord borrower, int userId)
    {
        ValidateBorrower(borrower);
        const string sql = """
            UPDATE dbo.Borrowers
            SET FirstName = @FirstName,
                LastName = @LastName,
                BorrowerType = @BorrowerType,
                Email = @Email,
                Phone = @Phone,
                ClassOrDepartment = @ClassOrDepartment,
                IsActive = @IsActive
            WHERE BorrowerId = @BorrowerId;
            """;

        ExecuteNonQuery(
            sql,
            Parameter("@FirstName", borrower.FirstName.Trim()),
            Parameter("@LastName", borrower.LastName.Trim()),
            Parameter("@BorrowerType", borrower.BorrowerType.Trim()),
            Parameter("@Email", borrower.Email.Trim()),
            Parameter("@Phone", borrower.Phone.Trim()),
            Parameter("@ClassOrDepartment", borrower.ClassOrDepartment.Trim()),
            Parameter("@IsActive", borrower.IsActive),
            Parameter("@BorrowerId", borrower.BorrowerId));

        _activityLogService.Log(userId, "Update", "Borrowers", borrower.BorrowerId, $"Updated borrower {borrower.FirstName} {borrower.LastName}.");
    }

    public void DeleteBorrower(int borrowerId, int userId)
    {
        var loanCount = Convert.ToInt32(
            ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.Loans WHERE BorrowerId = @BorrowerId;",
                Parameter("@BorrowerId", borrowerId)) ?? 0);

        if (loanCount > 0)
        {
            throw new InvalidOperationException("This borrower cannot be deleted because loan history exists.");
        }

        ExecuteNonQuery("DELETE FROM dbo.Borrowers WHERE BorrowerId = @BorrowerId;", Parameter("@BorrowerId", borrowerId));
        _activityLogService.Log(userId, "Delete", "Borrowers", borrowerId, $"Deleted borrower #{borrowerId}.");
    }

    private static void ValidateBorrower(BorrowerRecord borrower)
    {
        if (!ValidationHelper.HasValue(borrower.FirstName) || !ValidationHelper.HasValue(borrower.LastName))
        {
            throw new InvalidOperationException("First name and last name are required.");
        }

        if (!ValidationHelper.IsValidEmail(borrower.Email))
        {
            throw new InvalidOperationException("A valid email address is required.");
        }
    }
}
