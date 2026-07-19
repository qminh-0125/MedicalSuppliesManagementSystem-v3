using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public class FakeSupplyRepository : ISupplyRepository
{
    private readonly List<Supply> _supplies;
    private readonly List<SupplyCategory> _categories;

    public FakeSupplyRepository()
    {
        _categories = new List<SupplyCategory>
        {
            new SupplyCategory { Id = 1, Name = "Dụng cụ bảo hộ (PPE)" },
            new SupplyCategory { Id = 2, Name = "Thiết bị y tế" }
        };

        _supplies = new List<Supply>
        {
            new Supply { Id = 1, Sku = "PPE-MSK-001", Name = "Khẩu trang N95 (Fake)", CategoryId = 1, Category = _categories[0], Supplier = "3M", UnitPrice = 25000, Quantity = 100, MinStock = 10, LastUpdatedAt = DateTime.Now },
            new Supply { Id = 2, Sku = "EQP-BPM-002", Name = "Máy đo huyết áp (Fake)", CategoryId = 2, Category = _categories[1], Supplier = "Omron", UnitPrice = 1200000, Quantity = 3, MinStock = 5, LastUpdatedAt = DateTime.Now }
        };
    }

    public Task<List<Supply>> GetAllAsync()
    {
        return Task.FromResult(_supplies);
    }

    public Task<List<Supply>> GetAllReadOnlyAsync()
    {
        return Task.FromResult(_supplies);
    }

    public Task<List<Supply>> SearchReadOnlyAsync(string keyword)
    {
        var results = _supplies
            .Where(s =>
                s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.Sku.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                (s.Category?.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false))
            .OrderBy(s => s.Name)
            .ToList();

        return Task.FromResult(results);
    }

    public Task<Supply?> GetByIdAsync(int id)
    {
        return Task.FromResult(_supplies.FirstOrDefault(s => s.Id == id));
    }

    public Task<List<Supply>> GetByCategoryAndPriceAsync(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var query = _supplies.AsQueryable();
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
        return Task.FromResult(query.ToList());
    }

    public Task AddAsync(Supply supply)
    {
        supply.Id = _supplies.Count > 0 ? _supplies.Max(s => s.Id) + 1 : 1;
        _supplies.Add(supply);
        return Task.CompletedTask;
    }

    public Task<Supply?> GetByIdIgnoreFiltersAsync(int id)
    {
        return Task.FromResult(_supplies.FirstOrDefault(s => s.Id == id));
    }

    public Task<List<Supply>> GetDeletedReadOnlyAsync()
    {
        return Task.FromResult(_supplies.Where(s => s.IsDeleted).ToList());
    }

    public Task<bool> ExistsSkuAsync(string sku, int? excludeId = null)
    {
        var query = _supplies.AsQueryable();
        if (excludeId.HasValue)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }
        return Task.FromResult(query.Any(s => s.Sku == sku));
    }

    public Task UpdateAsync(Supply supply, byte[] originalRowVersion)
    {
        var existing = _supplies.FirstOrDefault(s => s.Id == supply.Id);
        if (existing != null)
        {
            _supplies.Remove(existing);
            _supplies.Add(supply);
        }
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        // Repository giả lập trên RAM, không cần lưu vào cơ sở dữ liệu thật.
        return Task.CompletedTask;
    }

    public Task<List<SupplyCategory>> GetCategoriesWithSuppliesAsync()
    {
        foreach (var cat in _categories)
        {
            cat.Supplies = _supplies.Where(s => s.CategoryId == cat.Id).ToList();
        }
        return Task.FromResult(_categories);
    }
}
/*
Ý TƯỞNG KIỂM THỬ ĐƠN VỊ (UNIT TEST Mindset) sử dụng Fake Repository:

// Arrange: Thiết lập giả lập
ISupplyRepository fakeRepo = new FakeSupplyRepository();
IOptions<AppSettings> testOptions = Options.Create(new AppSettings { LowStockThreshold = 10 });
ISupplyService service = new SupplyService(fakeRepo, testOptions);

// Act: Gọi hành động cần kiểm tra
var stats = await service.GetStatsAsync();

// Assert: Kiểm chứng kết quả mong đợi
Assert.AreEqual(2, stats.TotalSupplies);
Assert.AreEqual(1, stats.NeedReorderCount); // Máy đo huyết áp có tồn kho = 3 <= LowStockThreshold = 10
*/
