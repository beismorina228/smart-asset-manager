namespace SmartAssetManager.WinForms.Models;

internal sealed class LoanRecord
{
    public int LoanId { get; set; }
    public int AssetId { get; set; }
    public int BorrowerId { get; set; }
    public int IssuedByUserId { get; set; }
    public DateTime LoanDate { get; set; } = DateTime.Today;
    public DateTime ExpectedReturnDate { get; set; } = DateTime.Today.AddDays(7);
    public DateTime? ActualReturnDate { get; set; }
    public string ReturnCondition { get; set; } = string.Empty;
    public string ReturnNotes { get; set; } = string.Empty;
    public bool IsReturned { get; set; }
}
