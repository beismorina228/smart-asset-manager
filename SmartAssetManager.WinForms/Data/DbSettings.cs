namespace SmartAssetManager.WinForms.Data;

internal static class DbSettings
{
    public const string DatabaseName = "SmartAssetManagerDB";
    public const string LocalDbInstance = @"(localdb)\MSSQLLocalDB";

    public static string MasterConnectionString =>
        $"Server={LocalDbInstance};Database=master;Integrated Security=true;TrustServerCertificate=true;";

    public static string ApplicationConnectionString =>
        $"Server={LocalDbInstance};Database={DatabaseName};Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true;";

    public static string BackupDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Smart Asset Manager Backups");
}
