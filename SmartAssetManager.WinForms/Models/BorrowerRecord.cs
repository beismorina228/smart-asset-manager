namespace SmartAssetManager.WinForms.Models;

internal sealed class BorrowerRecord
{
    public int BorrowerId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string BorrowerType { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ClassOrDepartment { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
