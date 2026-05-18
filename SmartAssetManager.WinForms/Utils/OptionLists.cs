namespace SmartAssetManager.WinForms.Utils;

internal static class OptionLists
{
    public static IReadOnlyList<string> Roles { get; } = new[] { "Admin", "Staff", "Viewer" };
    public static IReadOnlyList<string> AssetStatuses { get; } = new[] { "Available", "Borrowed", "In Maintenance", "Damaged", "Lost" };
    public static IReadOnlyList<string> BorrowerTypes { get; } = new[] { "Student", "Teacher", "Staff", "External" };
    public static IReadOnlyList<string> MaintenancePriorities { get; } = new[] { "Low", "Medium", "High", "Critical" };
    public static IReadOnlyList<string> MaintenanceStatuses { get; } = new[] { "Open", "In Progress", "Resolved", "Cancelled" };
    public static IReadOnlyList<string> ReturnConditions { get; } = new[] { "Good", "Damaged", "Needs Service" };
    public static IReadOnlyList<string> ReportTypes { get; } = new[]
    {
        "Available assets",
        "Borrowed assets",
        "Damaged assets",
        "Maintenance assets",
        "Overdue loans",
        "Assets by category",
        "Maintenance cost summary",
        "Monthly maintenance report"
    };
}
