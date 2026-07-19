namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyCategoryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SupplyCount { get; set; }
}
