namespace MedicalSupplies.Mvc.ViewModels;

// View model de dieu chinh so luong ton kho
public class SupplyAdjustStockViewModel
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CurrentQuantity { get; set; }
    public int AdjustAmount { get; set; }
    public string RowVersion { get; set; } = string.Empty;
}
