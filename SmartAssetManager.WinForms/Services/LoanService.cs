using System.Data;
using Microsoft.Data.SqlClient;
using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Models;

namespace SmartAssetManager.WinForms.Services;

internal sealed class LoanService : DbServiceBase
{
    private readonly ActivityLogService _activityLogService;

    public LoanService(DbConnectionFactory connectionFactory, ActivityLogService activityLogService)
        : base(connectionFactory)
    {
        _activityLogService = activityLogService;
    }

    public DataTable GetLoans(string viewMode = "Active")
    {
        var filterSql = viewMode switch
        {
            "Returned" => "l.IsReturned = 1",
            "All" => "1 = 1",
            _ => "l.IsReturned = 0"
        };

        var sql = $"""
            SELECT
                l.LoanId,
                a.AssetName,
                a.SerialNumber,
                CONCAT(b.FirstName, ' ', b.LastName) AS Borrower,
                b.BorrowerType,
                u.FullName AS IssuedBy,
                l.LoanDate,
                l.ExpectedReturnDate,
                l.ActualReturnDate,
                l.ReturnCondition,
                l.ReturnNotes,
                CASE
                    WHEN l.IsReturned = 0 AND l.ExpectedReturnDate < CAST(GETDATE() AS date)
                    THEN DATEDIFF(day, l.ExpectedReturnDate, CAST(GETDATE() AS date))
                    ELSE 0
                END AS DaysOverdue,
                l.IsReturned
            FROM dbo.Loans l
            INNER JOIN dbo.Assets a ON l.AssetId = a.AssetId
            INNER JOIN dbo.Borrowers b ON l.BorrowerId = b.BorrowerId
            INNER JOIN dbo.Users u ON l.IssuedByUserId = u.UserId
            WHERE {filterSql}
            ORDER BY l.IsReturned, l.ExpectedReturnDate, l.LoanDate DESC;
            """;

        return GetDataTable(sql);
    }

    public DataTable GetBorrowedLoansForReturn()
    {
        const string sql = """
            SELECT
                l.LoanId,
                CONCAT(a.AssetName, ' [', a.SerialNumber, ']') AS Asset,
                CONCAT(b.FirstName, ' ', b.LastName) AS Borrower,
                l.LoanDate,
                l.ExpectedReturnDate,
                CASE
                    WHEN l.ExpectedReturnDate < CAST(GETDATE() AS date)
                    THEN DATEDIFF(day, l.ExpectedReturnDate, CAST(GETDATE() AS date))
                    ELSE 0
                END AS DaysOverdue
            FROM dbo.Loans l
            INNER JOIN dbo.Assets a ON l.AssetId = a.AssetId
            INNER JOIN dbo.Borrowers b ON l.BorrowerId = b.BorrowerId
            WHERE l.IsReturned = 0
            ORDER BY l.ExpectedReturnDate, a.AssetName;
            """;

        return GetDataTable(sql);
    }

    public void IssueLoan(LoanRecord loan, int userId)
    {
        if (loan.ExpectedReturnDate.Date < loan.LoanDate.Date)
        {
            throw new InvalidOperationException("Expected return date cannot be before the loan date.");
        }

        using var connection = CreateOpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            var status = GetAssetStatus(connection, transaction, loan.AssetId);
            if (!string.Equals(status, "Available", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Only available assets can be loaned.");
            }

            const string insertLoanSql = """
                INSERT INTO dbo.Loans (AssetId, BorrowerId, IssuedByUserId, LoanDate, ExpectedReturnDate, IsReturned)
                VALUES (@AssetId, @BorrowerId, @IssuedByUserId, @LoanDate, @ExpectedReturnDate, 0);
                SELECT SCOPE_IDENTITY();
                """;

            using var insertLoanCommand = new SqlCommand(insertLoanSql, connection, transaction);
            AddParameters(
                insertLoanCommand,
                new[]
                {
                    Parameter("@AssetId", loan.AssetId),
                    Parameter("@BorrowerId", loan.BorrowerId),
                    Parameter("@IssuedByUserId", loan.IssuedByUserId),
                    Parameter("@LoanDate", loan.LoanDate.Date),
                    Parameter("@ExpectedReturnDate", loan.ExpectedReturnDate.Date)
                });

            var loanId = Convert.ToInt32(insertLoanCommand.ExecuteScalar() ?? 0);

            const string updateAssetSql = """
                UPDATE dbo.Assets
                SET Status = 'Borrowed',
                    UpdatedAt = GETDATE()
                WHERE AssetId = @AssetId;
                """;

            using var updateAssetCommand = new SqlCommand(updateAssetSql, connection, transaction);
            updateAssetCommand.Parameters.AddWithValue("@AssetId", loan.AssetId);
            updateAssetCommand.ExecuteNonQuery();

            transaction.Commit();
            _activityLogService.Log(userId, "Create", "Loans", loanId, $"Issued asset #{loan.AssetId} to borrower #{loan.BorrowerId}.");
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ReturnAsset(ReturnRequest request, int userId)
    {
        using var connection = CreateOpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            const string loanQuery = """
                SELECT TOP 1 LoanId, AssetId
                FROM dbo.Loans
                WHERE LoanId = @LoanId AND IsReturned = 0;
                """;

            using var loanCommand = new SqlCommand(loanQuery, connection, transaction);
            loanCommand.Parameters.AddWithValue("@LoanId", request.LoanId);
            using var reader = loanCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new InvalidOperationException("Only borrowed assets can be returned.");
            }

            var assetId = reader.GetInt32(reader.GetOrdinal("AssetId"));
            reader.Close();

            var assetStatus = request.ReturnCondition switch
            {
                "Damaged" => "Damaged",
                "Needs Service" => "In Maintenance",
                _ => "Available"
            };

            const string updateLoanSql = """
                UPDATE dbo.Loans
                SET ActualReturnDate = @ActualReturnDate,
                    ReturnCondition = @ReturnCondition,
                    ReturnNotes = @ReturnNotes,
                    IsReturned = 1
                WHERE LoanId = @LoanId;
                """;

            using var updateLoanCommand = new SqlCommand(updateLoanSql, connection, transaction);
            AddParameters(
                updateLoanCommand,
                new[]
                {
                    Parameter("@ActualReturnDate", request.ReturnDate.Date),
                    Parameter("@ReturnCondition", request.ReturnCondition),
                    Parameter("@ReturnNotes", request.ReturnNotes.Trim()),
                    Parameter("@LoanId", request.LoanId)
                });
            updateLoanCommand.ExecuteNonQuery();

            const string updateAssetSql = """
                UPDATE dbo.Assets
                SET Status = @Status,
                    UpdatedAt = GETDATE()
                WHERE AssetId = @AssetId;
                """;

            using var updateAssetCommand = new SqlCommand(updateAssetSql, connection, transaction);
            AddParameters(
                updateAssetCommand,
                new[]
                {
                    Parameter("@Status", assetStatus),
                    Parameter("@AssetId", assetId)
                });
            updateAssetCommand.ExecuteNonQuery();

            if (string.Equals(request.ReturnCondition, "Needs Service", StringComparison.OrdinalIgnoreCase))
            {
                const string insertTicketSql = """
                    INSERT INTO dbo.MaintenanceTickets
                    (
                        AssetId,
                        ReportedByUserId,
                        ProblemDescription,
                        Priority,
                        TicketStatus,
                        OpenDate,
                        RepairCost,
                        ResolutionNotes
                    )
                    VALUES
                    (
                        @AssetId,
                        @ReportedByUserId,
                        @ProblemDescription,
                        @Priority,
                        'Open',
                        @OpenDate,
                        0,
                        ''
                    );
                    """;

                using var insertTicketCommand = new SqlCommand(insertTicketSql, connection, transaction);
                AddParameters(
                    insertTicketCommand,
                    new[]
                    {
                        Parameter("@AssetId", assetId),
                        Parameter("@ReportedByUserId", userId),
                        Parameter("@ProblemDescription", string.IsNullOrWhiteSpace(request.MaintenanceProblemDescription)
                            ? "Reported during asset return workflow."
                            : request.MaintenanceProblemDescription.Trim()),
                        Parameter("@Priority", request.MaintenancePriority),
                        Parameter("@OpenDate", request.ReturnDate.Date)
                    });
                insertTicketCommand.ExecuteNonQuery();
            }

            transaction.Commit();
            _activityLogService.Log(userId, "Return", "Loans", request.LoanId, $"Processed return for loan #{request.LoanId}.");
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static string GetAssetStatus(SqlConnection connection, SqlTransaction transaction, int assetId)
    {
        const string sql = "SELECT Status FROM dbo.Assets WHERE AssetId = @AssetId;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@AssetId", assetId);
        return command.ExecuteScalar()?.ToString() ?? string.Empty;
    }
}
