using SmartAssetManager.WinForms.Models;

namespace SmartAssetManager.WinForms.Utils;

internal static class SessionManager
{
    public static AppUser? CurrentUser { get; private set; }

    public static bool IsAdmin => string.Equals(CurrentUser?.Role, "Admin", StringComparison.OrdinalIgnoreCase);
    public static bool IsStaff => string.Equals(CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
    public static bool IsViewer => string.Equals(CurrentUser?.Role, "Viewer", StringComparison.OrdinalIgnoreCase);

    public static void SignIn(AppUser user)
    {
        CurrentUser = user;
    }

    public static void SignOut()
    {
        CurrentUser = null;
    }
}
