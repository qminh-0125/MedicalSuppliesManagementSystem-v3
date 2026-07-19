using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public interface ISupplyRepository
{
    Task<List<Supply>> GetAllAsync();
    Task<List<Supply>> GetAllReadOnlyAsync();
    Task<List<Supply>> SearchReadOnlyAsync(string keyword);
    Task<Supply?> GetByIdAsync(int id);
    Task<List<Supply>> GetByCategoryAndPriceAsync(int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<Supply?> GetByIdIgnoreFiltersAsync(int id);
    Task<List<Supply>> GetDeletedReadOnlyAsync();
    Task<bool> ExistsSkuAsync(string sku, int? excludeId = null);
    Task AddAsync(Supply supply);
    Task UpdateAsync(Supply supply, byte[] originalRowVersion);
    Task SaveChangesAsync();
    Task<List<SupplyCategory>> GetCategoriesWithSuppliesAsync();
}
