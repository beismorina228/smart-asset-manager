namespace SmartAssetManager.WinForms.Models;

internal sealed class ReturnRequest
{
    public int LoanId { get; set; }
    public DateTime ReturnDate { get; set; } = DateTime.Today;
    public string ReturnCondition { get; set; } = "Good";
    public string ReturnNotes { get; set; } = string.Empty;
    public bool CreateMaintenanceTicket { get; set; }
    public string MaintenancePriority { get; set; } = "Medium";
    public string MaintenanceProblemDescription { get; set; } = string.Empty;
}
