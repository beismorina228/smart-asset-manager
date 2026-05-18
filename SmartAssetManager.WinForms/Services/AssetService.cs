using System.Data;
using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Services;

internal sealed class AssetService : DbServiceBase
{
    private readonly ActivityLogService _activityLogService;

    public AssetService(DbConnectionFactory connectionFactory, ActivityLogService activityLogService)
        : base(connectionFactory)
    {
        _activityLogService = activityLogService;
    }

    public DataTable GetAssets(string searchText = "", int? categoryId = null, string status = "")
    {
        const string sql = """
            SELECT
                a.AssetId,
                a.AssetName,
                c.Name AS Category,
                a.SerialNumber,
                a.BarcodeValue,
                a.Brand,
                a.Model,
                a.PurchaseDate,
                a.PurchasePrice,
                a.Location,
                a.Status,
                a.Notes,
                a.UpdatedAt
            FROM dbo.Assets a
            INNER JOIN dbo.Categories c ON a.CategoryId = c.CategoryId
            WHERE (@SearchText = '' OR a.AssetName LIKE @SearchLike OR a.SerialNumber LIKE @SearchLike OR a.Brand LIKE @SearchLike OR a.Model LIKE @SearchLike OR a.Location LIKE @SearchLike)
              AND (@CategoryId IS NULL OR a.CategoryId = @CategoryId)
              AND (@Status = '' OR a.Status = @Status)
            ORDER BY a.AssetName;
            """;

        return GetDataTable(
            sql,
            Parameter("@SearchText", searchText.Trim()),
            Parameter("@SearchLike", $"%{searchText.Trim()}%"),
            Parameter("@CategoryId", categoryId),
            Parameter("@Status", status.Trim()));
    }

    public DataTable GetAssetLookup(string requiredStatus = "")
    {
        const string sql = """
            SELECT AssetId AS Id, CONCAT(AssetName, ' [', SerialNumber, ']') AS Name
            FROM dbo.Assets
            WHERE (@RequiredStatus = '' OR Status = @RequiredStatus)
            ORDER BY AssetName;
            """;

        return GetDataTable(sql, Parameter("@RequiredStatus", requiredStatus.Trim()));
    }

    public void AddAsset(AssetRecord asset, int userId)
    {
        ValidateAsset(asset);
        EnsureSerialNumberIsUnique(asset.SerialNumber, asset.AssetId);

        const string sql = """
            INSERT INTO dbo.Assets
            (
                AssetName,
                CategoryId,
                SerialNumber,
                BarcodeValue,
                Brand,
                Model,
                PurchaseDate,
                PurchasePrice,
                Location,
                Status,
                Notes
            )
            VALUES
            (
                @AssetName,
                @CategoryId,
                @SerialNumber,
                @BarcodeValue,
                @Brand,
                @Model,
                @PurchaseDate,
                @PurchasePrice,
                @Location,
                @Status,
                @Notes
            );
            SELECT SCOPE_IDENTITY();
            """;

        var assetId = Convert.ToInt32(
            ExecuteScalar(
                sql,
                Parameter("@AssetName", asset.AssetName.Trim()),
                Parameter("@CategoryId", asset.CategoryId),
                Parameter("@SerialNumber", asset.SerialNumber.Trim()),
                Parameter("@BarcodeValue", asset.BarcodeValue.Trim()),
                Parameter("@Brand", asset.Brand.Trim()),
                Parameter("@Model", asset.Model.Trim()),
                Parameter("@PurchaseDate", asset.PurchaseDate.Date),
                Parameter("@PurchasePrice", asset.PurchasePrice),
                Parameter("@Location", asset.Location.Trim()),
                Parameter("@Status", asset.Status.Trim()),
                Parameter("@Notes", asset.Notes.Trim())) ?? 0);

        _activityLogService.Log(userId, "Create", "Assets", assetId, $"Added asset {asset.AssetName}.");
    }

    public void UpdateAsset(AssetRecord asset, int userId)
    {
        ValidateAsset(asset);
        EnsureSerialNumberIsUnique(asset.SerialNumber, asset.AssetId);

        const string sql = """
            UPDATE dbo.Assets
            SET AssetName = @AssetName,
                CategoryId = @CategoryId,
                SerialNumber = @SerialNumber,
                BarcodeValue = @BarcodeValue,
                Brand = @Brand,
                Model = @Model,
                PurchaseDate = @PurchaseDate,
                PurchasePrice = @PurchasePrice,
                Location = @Location,
                Status = @Status,
                Notes = @Notes,
                UpdatedAt = GETDATE()
            WHERE AssetId = @AssetId;
            """;

        ExecuteNonQuery(
            sql,
            Parameter("@AssetName", asset.AssetName.Trim()),
            Parameter("@CategoryId", asset.CategoryId),
            Parameter("@SerialNumber", asset.SerialNumber.Trim()),
            Parameter("@BarcodeValue", asset.BarcodeValue.Trim()),
            Parameter("@Brand", asset.Brand.Trim()),
            Parameter("@Model", asset.Model.Trim()),
            Parameter("@PurchaseDate", asset.PurchaseDate.Date),
            Parameter("@PurchasePrice", asset.PurchasePrice),
            Parameter("@Location", asset.Location.Trim()),
            Parameter("@Status", asset.Status.Trim()),
            Parameter("@Notes", asset.Notes.Trim()),
            Parameter("@AssetId", asset.AssetId));

        _activityLogService.Log(userId, "Update", "Assets", asset.AssetId, $"Updated asset {asset.AssetName}.");
    }

    public void DeleteAsset(int assetId, int userId)
    {
        var hasLoans = Convert.ToInt32(
            ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.Loans WHERE AssetId = @AssetId;",
                Parameter("@AssetId", assetId)) ?? 0);

        if (hasLoans > 0)
        {
            throw new InvalidOperationException("This asset cannot be deleted because loan history exists.");
        }

        ExecuteNonQuery("DELETE FROM dbo.Assets WHERE AssetId = @AssetId;", Parameter("@AssetId", assetId));
        _activityLogService.Log(userId, "Delete", "Assets", assetId, $"Deleted asset #{assetId}.");
    }

    private void EnsureSerialNumberIsUnique(string serialNumber, int assetId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Assets
            WHERE SerialNumber = @SerialNumber AND AssetId <> @AssetId;
            """;

        var duplicateCount = Convert.ToInt32(
            ExecuteScalar(
                sql,
                Parameter("@SerialNumber", serialNumber.Trim()),
                Parameter("@AssetId", assetId)) ?? 0);

        if (duplicateCount > 0)
        {
            throw new InvalidOperationException("Duplicate serial numbers are not allowed.");
        }
    }

    private static void ValidateAsset(AssetRecord asset)
    {
        if (!ValidationHelper.HasValue(asset.AssetName))
        {
            throw new InvalidOperationException("Asset name is required.");
        }

        if (!ValidationHelper.HasValue(asset.SerialNumber))
        {
            throw new InvalidOperationException("Serial number is required.");
        }

        if (asset.PurchasePrice <= 0)
        {
            throw new InvalidOperationException("Purchase price must be positive.");
        }

        if (asset.PurchaseDate.Date > DateTime.Today)
        {
            throw new InvalidOperationException("Purchase date cannot be in the future.");
        }
    }
}
