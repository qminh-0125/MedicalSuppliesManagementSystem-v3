namespace MedicalSupplies.Mvc.ViewModels;

// View model cho danh sach vat tu bi xoa mem
public class SupplyTrashItemViewModel
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime? DeletedAt { get; set; }
}
