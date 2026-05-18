namespace SmartAssetManager.WinForms.Models;

internal sealed class AssetRecord
{
    public int AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string BarcodeValue { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; } = DateTime.Today;
    public decimal PurchasePrice { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public string Notes { get; set; } = string.Empty;
}
