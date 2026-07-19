using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public class SupplyRepository : ISupplyRepository
{
    private readonly AppDbContext _context;

    public SupplyRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Supply>> GetAllAsync()
    {
        return _context.Supplies
            .Include(s => s.Category)
            .ToListAsync();
    }

    public Task<List<Supply>> GetAllReadOnlyAsync()
    {
        return _context.Supplies
            .Include(s => s.Category)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<List<Supply>> SearchReadOnlyAsync(string keyword)
    {
        var pattern = $"%{keyword}%";

        return _context.Supplies
            .Include(s => s.Category)
            .AsNoTracking()
            .Where(s =>
                EF.Functions.Like(s.Name, pattern) ||
                EF.Functions.Like(s.Sku, pattern) ||
                EF.Functions.Like(s.Barcode, pattern) ||
                (s.Category != null && EF.Functions.Like(s.Category.Name, pattern)))
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public Task<Supply?> GetByIdAsync(int id)
    {
        return _context.Supplies
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public Task<List<Supply>> GetByCategoryAndPriceAsync(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var query = _context.Supplies
            .Include(s => s.Category)
            .AsNoTracking()
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(s => s.CategoryId == categoryId.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(s => s.UnitPrice >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(s => s.UnitPrice <= maxPrice.Value);
        }

        return query.ToListAsync();
    }

    public Task<Supply?> GetByIdIgnoreFiltersAsync(int id)
    {
        return _context.Supplies
            .IgnoreQueryFilters()
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public Task<List<Supply>> GetDeletedReadOnlyAsync()
    {
        return _context.Supplies
            .IgnoreQueryFilters()
            .Where(s => s.IsDeleted)
            .Include(s => s.Category)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<bool> ExistsSkuAsync(string sku, int? excludeId = null)
    {
        var query = _context.Supplies.IgnoreQueryFilters();
        if (excludeId.HasValue)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }
        return query.AnyAsync(s => s.Sku == sku);
    }

    public async Task AddAsync(Supply supply)
    {
        await _context.Supplies.AddAsync(supply);
    }

    public Task UpdateAsync(Supply supply, byte[] originalRowVersion)
    {
        _context.Entry(supply).Property("RowVersion").OriginalValue = originalRowVersion;
        _context.Supplies.Update(supply);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public Task<List<SupplyCategory>> GetCategoriesWithSuppliesAsync()
    {
        return _context.Categories
            .Include(c => c.Supplies)
            .AsNoTracking()
            .ToListAsync();
    }
}
