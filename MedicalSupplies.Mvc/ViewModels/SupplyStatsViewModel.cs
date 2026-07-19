namespace MedicalSupplies.Mvc.ViewModels;

// Thong ke cho dashboard
public class SupplyStatsViewModel
{
    public int TotalSupplies { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int OutOfStockCount { get; set; }
    public int NeedReorderCount { get; set; }
    public int TotalActive { get; set; }
    public int TotalDeleted { get; set; }
    public int LogsToday { get; set; }
    public List<SupplyListItemViewModel> LowStockSupplies { get; set; } = new List<SupplyListItemViewModel>();

    // Lab 6: Thong ke bao mat va giao dich
    public int TotalIssues { get; set; }
    public int AuditLogsToday { get; set; }
    public int AccessDeniedToday { get; set; }
    public int BlockedUploadsToday { get; set; }

    public string TotalInventoryValueText => $"{TotalInventoryValue:N0} VND";
}