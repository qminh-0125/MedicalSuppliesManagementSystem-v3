namespace MedicalSupplies.Mvc.ViewModels;

public class IssueHistoryItemViewModel
{
    public int Id { get; set; }
    public string RecipientName { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public decimal TotalValue { get; set; }
    public string PriceText => $"{TotalValue:N0} VND";
    public List<IssueItemDetailsViewModel> Items { get; set; } = new();
}

public class IssueItemDetailsViewModel
{
    public int Id { get; set; }
    public string SupplySku { get; set; } = string.Empty;
    public string SupplyName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string PriceText => $"{UnitPrice:N0} VND";
    public decimal TotalItemValue => UnitPrice * Quantity;
    public string TotalItemValueText => $"{TotalItemValue:N0} VND";
}

public class IssueHistoryViewModel
{
    public List<IssueHistoryItemViewModel> Issues { get; set; } = new();
}
