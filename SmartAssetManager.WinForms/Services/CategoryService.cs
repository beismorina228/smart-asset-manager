using System.Data;
using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Services;

internal sealed class CategoryService : DbServiceBase
{
    private readonly ActivityLogService _activityLogService;

    public CategoryService(DbConnectionFactory connectionFactory, ActivityLogService activityLogService)
        : base(connectionFactory)
    {
        _activityLogService = activityLogService;
    }

    public DataTable GetCategories(string searchText = "")
    {
        const string sql = """
            SELECT
                c.CategoryId,
                c.Name,
                c.Description,
                COUNT(a.AssetId) AS AssetCount,
                c.CreatedAt
            FROM dbo.Categories c
            LEFT JOIN dbo.Assets a ON c.CategoryId = a.CategoryId
            WHERE (@SearchText = '' OR c.Name LIKE @SearchLike OR c.Description LIKE @SearchLike)
            GROUP BY c.CategoryId, c.Name, c.Description, c.CreatedAt
            ORDER BY c.Name;
            """;

        return GetDataTable(
            sql,
            Parameter("@SearchText", searchText.Trim()),
            Parameter("@SearchLike", $"%{searchText.Trim()}%"));
    }

    public DataTable GetCategoryLookup()
    {
        const string sql = """
            SELECT CategoryId AS Id, Name
            FROM dbo.Categories
            ORDER BY Name;
            """;

        return GetDataTable(sql);
    }

    public void AddCategory(CategoryRecord category, int userId)
    {
        ValidateCategory(category);
        EnsureCategoryNameIsUnique(category.Name, category.CategoryId);

        const string sql = """
            INSERT INTO dbo.Categories (Name, Description)
            VALUES (@Name, @Description);
            SELECT SCOPE_IDENTITY();
            """;

        var categoryId = Convert.ToInt32(
            ExecuteScalar(
                sql,
                Parameter("@Name", category.Name.Trim()),
                Parameter("@Description", category.Description.Trim())) ?? 0);

        _activityLogService.Log(userId, "Create", "Categories", categoryId, $"Created category {category.Name}.");
    }

    public void UpdateCategory(CategoryRecord category, int userId)
    {
        ValidateCategory(category);
        EnsureCategoryNameIsUnique(category.Name, category.CategoryId);

        const string sql = """
            UPDATE dbo.Categories
            SET Name = @Name,
                Description = @Description
            WHERE CategoryId = @CategoryId;
            """;

        ExecuteNonQuery(
            sql,
            Parameter("@Name", category.Name.Trim()),
            Parameter("@Description", category.Description.Trim()),
            Parameter("@CategoryId", category.CategoryId));

        _activityLogService.Log(userId, "Update", "Categories", category.CategoryId, $"Updated category {category.Name}.");
    }

    public void DeleteCategory(int categoryId, int userId)
    {
        var assetCount = Convert.ToInt32(
            ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.Assets WHERE CategoryId = @CategoryId;",
                Parameter("@CategoryId", categoryId)) ?? 0);

        if (assetCount > 0)
        {
            throw new InvalidOperationException("This category cannot be deleted because assets are linked to it.");
        }

        ExecuteNonQuery("DELETE FROM dbo.Categories WHERE CategoryId = @CategoryId;", Parameter("@CategoryId", categoryId));
        _activityLogService.Log(userId, "Delete", "Categories", categoryId, $"Deleted category #{categoryId}.");
    }

    private void EnsureCategoryNameIsUnique(string categoryName, int categoryId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Categories
            WHERE Name = @Name AND CategoryId <> @CategoryId;
            """;

        var duplicateCount = Convert.ToInt32(
            ExecuteScalar(
                sql,
                Parameter("@Name", categoryName.Trim()),
                Parameter("@CategoryId", categoryId)) ?? 0);

        if (duplicateCount > 0)
        {
            throw new InvalidOperationException("Duplicate category names are not allowed.");
        }
    }

    private static void ValidateCategory(CategoryRecord category)
    {
        if (!ValidationHelper.HasValue(category.Name))
        {
            throw new InvalidOperationException("Category name is required.");
        }
    }
}
