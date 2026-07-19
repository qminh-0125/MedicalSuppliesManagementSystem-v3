namespace MedicalSupplies.Mvc.ViewModels;

// View model cho trang tim kiem vat tu y te
public class SupplySearchViewModel
{
    public string Keyword { get; set; } = "";
    public string StockStatus { get; set; } = "";
    public List<SupplyListItemViewModel> Supplies { get; set; } = new();
}