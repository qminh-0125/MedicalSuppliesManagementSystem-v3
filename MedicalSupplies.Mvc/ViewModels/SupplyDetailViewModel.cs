namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyDetailViewModel
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    
    // Feature 3: Barcode field
    public string Barcode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public string StockStatus { get; set; } = string.Empty;
    public string ReorderSuggestion { get; set; } = string.Empty;

    public string PriceText => $"{UnitPrice:N0} VND";
    public decimal InventoryValue => UnitPrice * Quantity;
    public string InventoryValueText => $"{InventoryValue:N0} VND";
    public string LastUpdatedText => LastUpdatedAt.ToString("dd/MM/yyyy HH:mm");
    public string CreatedAtText => CreatedAt.ToString("dd/MM/yyyy HH:mm");
    public string? ImagePath { get; set; }
}