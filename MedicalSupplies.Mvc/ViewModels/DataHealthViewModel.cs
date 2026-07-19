namespace MedicalSupplies.Mvc.ViewModels;

public class DataHealthViewModel
{
    public string MigrationStatus { get; set; } = "OK";
    public string MigrationNote { get; set; } = "Database updated";
    
    public string SeedDataStatus { get; set; } = "OK";
    public string SeedDataNote { get; set; } = "Categories & Supplies loaded";

    public string NoTrackingStatus { get; set; } = "OK";
    public string NoTrackingNote { get; set; } = "Read-optimized";

    public string TransactionStatus { get; set; } = "OK";
    public string TransactionNote { get; set; } = "Safe write verified";
}
