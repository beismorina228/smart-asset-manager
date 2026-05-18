using Microsoft.Data.SqlClient;
using SmartAssetManager.WinForms.Data;

namespace SmartAssetManager.WinForms.Services;

internal sealed class SettingsService : DbServiceBase
{
    public SettingsService(DbConnectionFactory connectionFactory)
        : base(connectionFactory)
    {
    }

    public string BackupDatabase(string destinationDirectory)
    {
        Directory.CreateDirectory(destinationDirectory);
        var backupPath = Path.Combine(destinationDirectory, $"SmartAssetManagerDB_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

        var safePath = backupPath.Replace("'", "''");
        var sql = $"""
            BACKUP DATABASE [{DbSettings.DatabaseName}]
            TO DISK = '{safePath}'
            WITH INIT, FORMAT, NAME = 'Smart Asset Manager Backup';
            """;

        ExecuteNonQuery(sql);
        return backupPath;
    }
}
