using Microsoft.Extensions.Options;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Options;
using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.ViewModels;
using Microsoft.Extensions.Logging;
using MedicalSupplies.Mvc.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalSupplies.Mvc.Services;

// Lop xu ly nghiep vu cho vat tu y te
public class SupplyService : ISupplyService
{
    private readonly ISupplyRepository _supplyRepository;
    private readonly AppSettings _settings;
    private readonly ILogger<SupplyService> _logger;
    private readonly AppDbContext _context;

    public SupplyService(
        ISupplyRepository supplyRepository, 
        IOptions<AppSettings> options, 
        ILogger<SupplyService> logger,
        AppDbContext context)
    {
        _supplyRepository = supplyRepository;
        _settings = options.Value;
        _logger = logger;
        _context = context;
    }

    public async Task<List<SupplyListItemViewModel>> GetAllReadOnlyAsync()
    {
        var supplies = await _supplyRepository.GetAllReadOnlyAsync();
        return supplies.Select(MapToListItemViewModel).ToList();
    }

    public async Task<SupplyDetailViewModel?> GetByIdAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdAsync(id);
        if (supply == null) return null;
        return MapToDetailViewModel(supply);
    }

    public async Task<SupplyStatsViewModel> GetStatsAsync()
    {
        var activeSupplies = await _supplyRepository.GetAllReadOnlyAsync();
        var deletedSupplies = await _supplyRepository.GetDeletedReadOnlyAsync();
        var threshold = _settings.LowStockThreshold;

        // Doc log trong ngay tu file log (neu co)
        int logsToday = 0;
        try
        {
            var today = DateTime.Today.ToString("yyyyMMdd");
            var logPath = Path.Combine("logs", $"lab05-{today}.txt");
            if (File.Exists(logPath))
            {
                logsToday = File.ReadLines(logPath).Count();
            }
        }
        catch
        {
            // Bo qua loi doc file log neu co
        }

        var lowStockList = activeSupplies
            .Where(s => s.Quantity <= threshold)
            .Select(MapToListItemViewModel)
            .ToList();

        // Lab 6: Thong ke bao mat va phieu xuat
        var startOfToday = DateTime.Today;
        var totalIssues = await _context.Issues.CountAsync();
        var auditLogsToday = await _context.AuditLogs.CountAsync(l => l.CreatedAt >= startOfToday);
        var accessDeniedToday = await _context.AuditLogs.CountAsync(l => l.Action == "AccessDenied" && l.CreatedAt >= startOfToday);
        
        // Thong ke upload anh bi chan (vượt dung lượng hoặc sai đuôi file)
        var blockedUploadsToday = await _context.AuditLogs.CountAsync(l => 
            l.Action == "ReplaceSupplyImage" && 
            l.Result == "Fail" && 
            l.CreatedAt >= startOfToday);

        return new SupplyStatsViewModel
        {
            TotalSupplies = activeSupplies.Count + deletedSupplies.Count,
            TotalQuantity = activeSupplies.Sum(s => s.Quantity),
            TotalInventoryValue = activeSupplies.Sum(s => s.UnitPrice * s.Quantity),
            OutOfStockCount = activeSupplies.Count(s => s.Quantity <= 0),
            NeedReorderCount = activeSupplies.Count(s => s.Quantity > 0 && s.Quantity <= threshold),
            TotalActive = activeSupplies.Count,
            TotalDeleted = deletedSupplies.Count,
            LogsToday = logsToday,
            LowStockSupplies = lowStockList,
            TotalIssues = totalIssues,
            AuditLogsToday = auditLogsToday,
            AccessDeniedToday = accessDeniedToday,
            BlockedUploadsToday = blockedUploadsToday
        };
    }

    public async Task<List<SupplyListItemViewModel>> SearchAsync(string? keyword, string? stockStatus)
    {
        var supplies = await _supplyRepository.GetAllReadOnlyAsync();
        var query = supplies.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(s =>
                s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                (s.Category != null && s.Category.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                s.Sku.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(stockStatus))
        {
            var threshold = _settings.LowStockThreshold;
            if (stockStatus.Equals("low", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.Quantity > 0 && s.Quantity <= threshold);
            }
            else if (stockStatus.Equals("out", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.Quantity <= 0);
            }
            else if (stockStatus.Equals("normal", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.Quantity > threshold);
            }
        }

        return query.Select(MapToListItemViewModel).ToList();
    }

    public async Task<List<SupplyListItemViewModel>> SearchForApiAsync(string keyword)
    {
        var normalizedKeyword = keyword.Trim();
        var supplies = await _supplyRepository.SearchReadOnlyAsync(normalizedKeyword);

        _logger.LogInformation(
            "API search vat tu: Keyword={Keyword}, ResultCount={ResultCount}",
            normalizedKeyword,
            supplies.Count);

        return supplies.Select(MapToListItemViewModel).ToList();
    }

    public async Task<List<SupplyListItemViewModel>> GetFilteredSuppliesAsync(int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var supplies = await _supplyRepository.GetByCategoryAndPriceAsync(categoryId, minPrice, maxPrice);
        return supplies.Select(MapToListItemViewModel).ToList();
    }

    public async Task CreateAsync(SupplyCreateViewModel model)
    {
        if (await _supplyRepository.ExistsSkuAsync(model.Sku))
        {
            throw new InvalidOperationException("SKU da ton tai trong he thong.");
        }

        var supply = new Supply
        {
            Sku = model.Sku,
            Name = model.Name,
            CategoryId = model.CategoryId,
            Supplier = model.Supplier,
            UnitPrice = model.UnitPrice,
            Quantity = model.Quantity,
            MinStock = model.MinStock,
            Barcode = model.Barcode,
            Description = model.Description,
            ImagePath = model.ImagePath,
            CreatedAt = DateTime.Now,
            LastUpdatedAt = DateTime.Now,
            IsDeleted = false
        };

        await _supplyRepository.AddAsync(supply);
        await _supplyRepository.SaveChangesAsync();

        _logger.LogInformation("Vat tu y te da duoc tao: SupplyId={SupplyId}, SKU={SKU}", supply.Id, supply.Sku);
    }

    public async Task<SupplyEditViewModel?> GetEditViewModelByIdAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdAsync(id);
        if (supply == null) return null;

        return new SupplyEditViewModel
        {
            Id = supply.Id,
            Sku = supply.Sku,
            Name = supply.Name,
            CategoryId = supply.CategoryId,
            Supplier = supply.Supplier,
            UnitPrice = supply.UnitPrice,
            Quantity = supply.Quantity,
            MinStock = supply.MinStock,
            Barcode = supply.Barcode,
            Description = supply.Description,
            ImagePath = supply.ImagePath,
            RowVersion = Convert.ToBase64String(supply.RowVersion)
        };
    }

    public async Task UpdateAsync(SupplyEditViewModel model)
    {
        if (await _supplyRepository.ExistsSkuAsync(model.Sku, model.Id))
        {
            throw new InvalidOperationException("SKU da ton tai trong he thong.");
        }

        var supply = await _supplyRepository.GetByIdAsync(model.Id);
        if (supply == null)
        {
            throw new KeyNotFoundException("Khong tim thay vat tu y te can cap nhat.");
        }

        supply.Sku = model.Sku;
        supply.Name = model.Name;
        supply.CategoryId = model.CategoryId;
        supply.Supplier = model.Supplier;
        supply.UnitPrice = model.UnitPrice;
        supply.Quantity = model.Quantity;
        supply.MinStock = model.MinStock;
        supply.Barcode = model.Barcode;
        supply.Description = model.Description;
        supply.ImagePath = model.ImagePath;
        supply.LastUpdatedAt = DateTime.Now;
        supply.UpdatedAt = DateTime.Now;

        byte[] originalRowVersionBytes = Convert.FromBase64String(model.RowVersion);
        await _supplyRepository.UpdateAsync(supply, originalRowVersionBytes);
        await _supplyRepository.SaveChangesAsync();

        _logger.LogInformation("Vat tu y te da duoc cap nhat: SupplyId={SupplyId}, SKU={SKU}", supply.Id, supply.Sku);
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdAsync(id);
        if (supply == null) return false;

        supply.IsDeleted = true;
        supply.DeletedAt = DateTime.Now;
        supply.LastUpdatedAt = DateTime.Now;
        supply.UpdatedAt = DateTime.Now;

        await _supplyRepository.SaveChangesAsync();
        _logger.LogWarning("Vat tu y te da bi xoa mem: SupplyId={SupplyId}", id);
        return true;
    }

    public async Task<List<SupplyTrashItemViewModel>> GetTrashAsync()
    {
        var deletedSupplies = await _supplyRepository.GetDeletedReadOnlyAsync();
        return deletedSupplies.Select(s => new SupplyTrashItemViewModel
        {
            Id = s.Id,
            Sku = s.Sku,
            Name = s.Name,
            DeletedAt = s.DeletedAt
        }).ToList();
    }

    public async Task<bool> RestoreAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdIgnoreFiltersAsync(id);
        if (supply == null || !supply.IsDeleted) return false;

        supply.IsDeleted = false;
        supply.DeletedAt = null;
        supply.LastUpdatedAt = DateTime.Now;
        supply.UpdatedAt = DateTime.Now;

        await _supplyRepository.SaveChangesAsync();
        _logger.LogInformation("Vat tu y te da duoc khoi phuc: SupplyId={SupplyId}", id);
        return true;
    }

    public async Task<bool> AdjustStockAsync(int id, int amount, string rowVersion)
    {
        var supply = await _supplyRepository.GetByIdAsync(id);
        if (supply == null) return false;

        if (supply.Quantity + amount < 0)
        {
            throw new InvalidOperationException("So luong sau dieu chinh khong the nho hon 0.");
        }

        supply.Quantity += amount;
        supply.LastUpdatedAt = DateTime.Now;
        supply.UpdatedAt = DateTime.Now;

        byte[] originalRowVersionBytes = Convert.FromBase64String(rowVersion);
        await _supplyRepository.UpdateAsync(supply, originalRowVersionBytes);
        await _supplyRepository.SaveChangesAsync();

        _logger.LogInformation("Dieu chinh so luong thanh cong: SupplyId={SupplyId}, Amount={Amount}, NewQuantity={NewQuantity}", id, amount, supply.Quantity);
        return true;
    }

    public async Task<List<SupplyCategoryViewModel>> GetCategoriesWithSupplyCountAsync()
    {
        var categories = await _supplyRepository.GetCategoriesWithSuppliesAsync();
        return categories.Select(c => new SupplyCategoryViewModel
        {
            Id = c.Id,
            Name = c.Name,
            SupplyCount = c.Supplies.Count
        }).ToList();
    }

    public Task<bool> ExistsSkuAsync(string sku, int? excludeId = null)
    {
        return _supplyRepository.ExistsSkuAsync(sku, excludeId);
    }

    private SupplyListItemViewModel MapToListItemViewModel(Supply supply)
    {
        var threshold = _settings.LowStockThreshold;
        var status = "Còn hàng";
        var statusClass = "badge bg-success";

        if (supply.Quantity <= 0)
        {
            status = "Hết hàng";
            statusClass = "badge bg-danger";
        }
        else if (supply.Quantity <= threshold)
        {
            status = "Cần nhập thêm";
            statusClass = "badge bg-warning text-dark";
        }

        return new SupplyListItemViewModel
        {
            Id = supply.Id,
            Sku = supply.Sku,
            Name = supply.Name,
            Category = supply.Category?.Name ?? "N/A",
            UnitPrice = supply.UnitPrice,
            Quantity = supply.Quantity,
            MinStock = supply.MinStock,
            StockStatus = status,
            StockStatusClass = statusClass,
            Barcode = supply.Barcode,
            CreatedAt = supply.CreatedAt,
            ImagePath = supply.ImagePath
        };
    }

    private SupplyDetailViewModel MapToDetailViewModel(Supply supply)
    {
        var threshold = _settings.LowStockThreshold;
        var status = "Còn hàng";
        var suggestion = "Tồn kho đang ổn định, chưa cần nhập thêm.";

        if (supply.Quantity <= 0)
        {
            status = "Hết hàng";
            suggestion = "Cần nhập hàng ngay vì vật tư đã hết.";
        }
        else if (supply.Quantity <= threshold)
        {
            status = "Cần nhập thêm";
            suggestion = $"Nên nhập thêm. Tồn kho hiện tại chỉ còn {supply.Quantity}, mức cảnh báo của hệ thống là {threshold}.";
        }

        return new SupplyDetailViewModel
        {
            Id = supply.Id,
            Sku = supply.Sku,
            Name = supply.Name,
            Category = supply.Category?.Name ?? "N/A",
            Supplier = supply.Supplier,
            UnitPrice = supply.UnitPrice,
            Quantity = supply.Quantity,
            MinStock = supply.MinStock,
            LastUpdatedAt = supply.LastUpdatedAt,
            CreatedAt = supply.CreatedAt,
            Description = supply.Description,
            StockStatus = status,
            ReorderSuggestion = suggestion,
            Barcode = supply.Barcode,
            ImagePath = supply.ImagePath
        };
    }
}
