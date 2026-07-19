using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public interface ISupplyService
{
    Task<List<SupplyListItemViewModel>> GetAllReadOnlyAsync();
    Task<SupplyDetailViewModel?> GetByIdAsync(int id);
    Task<SupplyStatsViewModel> GetStatsAsync();
    Task<List<SupplyListItemViewModel>> SearchAsync(string? keyword, string? stockStatus);
    Task<List<SupplyListItemViewModel>> SearchForApiAsync(string keyword);
    Task<List<SupplyListItemViewModel>> GetFilteredSuppliesAsync(int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task CreateAsync(SupplyCreateViewModel model);
    Task<SupplyEditViewModel?> GetEditViewModelByIdAsync(int id);
    Task UpdateAsync(SupplyEditViewModel model);
    Task<bool> SoftDeleteAsync(int id);
    Task<List<SupplyTrashItemViewModel>> GetTrashAsync();
    Task<bool> RestoreAsync(int id);
    Task<bool> AdjustStockAsync(int id, int amount, string rowVersion);
    Task<List<SupplyCategoryViewModel>> GetCategoriesWithSupplyCountAsync();
    Task<bool> ExistsSkuAsync(string sku, int? excludeId = null);
}
