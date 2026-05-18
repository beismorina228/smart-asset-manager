using SmartAssetManager.WinForms.Data;
using SmartAssetManager.WinForms.Forms;
using SmartAssetManager.WinForms.Services;

namespace SmartAssetManager.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) => ShowFatalError(args.Exception);

        try
        {
            DatabaseInitializer.EnsureDatabase();
            var services = new ServiceRegistry(new DbConnectionFactory(DbSettings.ApplicationConnectionString));
            Application.Run(new LoginForm(services));
        }
        catch (Exception ex)
        {
            ShowFatalError(ex);
        }
    }

    private static void ShowFatalError(Exception exception)
    {
        MessageBox.Show(
            $"Smart Asset Manager could not start.\n\n{exception.Message}",
            "Startup Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
