using Microsoft.Data.SqlClient;

namespace SmartAssetManager.WinForms.Data;

internal static class DatabaseInitializer
{
    public static void EnsureDatabase()
    {
        CreateDatabaseIfMissing();
        ExecuteScripts();
    }

    private static void CreateDatabaseIfMissing()
    {
        using var connection = new SqlConnection(DbSettings.MasterConnectionString);
        connection.Open();

        const string sql = """
            IF DB_ID(@DatabaseName) IS NULL
            BEGIN
                EXEC ('CREATE DATABASE [' + @DatabaseName + ']');
            END
            """;

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@DatabaseName", DbSettings.DatabaseName);
        command.ExecuteNonQuery();
    }

    private static void ExecuteScripts()
    {
        var schemaPath = Path.Combine(AppContext.BaseDirectory, "Database", "Schema.sql");
        var seedPath = Path.Combine(AppContext.BaseDirectory, "Database", "Seed.sql");

        if (!File.Exists(schemaPath) || !File.Exists(seedPath))
        {
            throw new FileNotFoundException("Database scripts were not found in the application output.");
        }

        using var connection = new SqlConnection(DbSettings.ApplicationConnectionString);
        connection.Open();

        SqlScriptRunner.ExecuteScript(connection, File.ReadAllText(schemaPath));
        SqlScriptRunner.ExecuteScript(connection, File.ReadAllText(seedPath));
    }
}
