namespace MedicalSupplies.Mvc.ViewModels;

// View model de chinh sua vat tu y te
public class SupplyEditViewModel : SupplyCreateViewModel
{
    public int Id { get; set; }
    public string RowVersion { get; set; } = string.Empty;
}
