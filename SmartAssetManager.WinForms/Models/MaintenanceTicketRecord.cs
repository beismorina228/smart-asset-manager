namespace SmartAssetManager.WinForms.Models;

internal sealed class MaintenanceTicketRecord
{
    public int TicketId { get; set; }
    public int AssetId { get; set; }
    public int ReportedByUserId { get; set; }
    public string ProblemDescription { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
    public string TicketStatus { get; set; } = "Open";
    public DateTime OpenDate { get; set; } = DateTime.Today;
    public DateTime? ResolvedDate { get; set; }
    public decimal RepairCost { get; set; }
    public string ResolutionNotes { get; set; } = string.Empty;
}
