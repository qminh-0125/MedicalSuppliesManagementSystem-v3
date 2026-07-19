using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;

namespace MedicalSupplies.Mvc.Controllers;

// Bo dieu khien quan ly nghiep vu vat tu y te
[Authorize(Policy = "CanViewSupply")]
public class SuppliesController : Controller
{
    private readonly ISupplyService _supplyService;
    private readonly ILogger<SuppliesController> _logger;
    private readonly IAuditLogService _auditLogService;
    private readonly IFileUploadService _fileUploadService;

    public SuppliesController(
        ISupplyService supplyService, 
        ILogger<SuppliesController> logger,
        IAuditLogService auditLogService,
        IFileUploadService fileUploadService)
    {
        _supplyService = supplyService;
        _logger = logger;
        _auditLogService = auditLogService;
        _fileUploadService = fileUploadService;
    }

    // Danh sach vat tu dang hoat dong
    public async Task<IActionResult> Index()
    {
        var supplies = await _supplyService.GetAllReadOnlyAsync();
        return View(supplies);
    }

    // Chi tiet vat tu y te
    public async Task<IActionResult> Detail(int id)
    {
        var supply = await _supplyService.GetByIdAsync(id);
        if (supply == null)
        {
            _logger.LogWarning("Truy cap detail that bai: Khong tim thay vat tu ID={SupplyId}", id);
            return NotFound($"Không tìm thấy vật tư y tế có ID = {id}");
        }
        return View(supply);
    }

    // Tim kiem va loc nang cao
    [HttpGet]
    public async Task<IActionResult> Search(string? keyword, string? stockStatus)
    {
        var supplies = await _supplyService.SearchAsync(keyword, stockStatus);

        var viewModel = new SupplySearchViewModel
        {
            Keyword = keyword ?? "",
            StockStatus = stockStatus ?? "",
            Supplies = supplies
        };
        return View(viewModel);
    }

    // Giao dien tao moi vat tu y te
    [HttpGet]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        var viewModel = new SupplyCreateViewModel
        {
            Quantity = 10,
            MinStock = 5,
            Barcode = "8930000000000"
        };
        return View(viewModel);
    }

    // Xu ly tao moi vat tu y te
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Create(SupplyCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync();
            return View(model);
        }

        try
        {
            if (await _supplyService.ExistsSkuAsync(model.Sku))
            {
                ModelState.AddModelError(nameof(model.Sku), "SKU này đã tồn tại trong hệ thống (bao gồm cả trong thùng rác).");
                await PopulateCategoriesAsync();
                return View(model);
            }

            if (model.ImageFile != null)
            {
                model.ImagePath = await _fileUploadService.SaveProductImageAsync(model.ImageFile);
            }

            await _supplyService.CreateAsync(model);
            await _auditLogService.LogAsync("CreateSupply", "Supply", model.Sku, "Success", $"Them moi vat tu {model.Name} thanh cong.");
            TempData["SuccessMessage"] = "Đã thêm vật tư y tế thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Loi khi tao vat tu y te SKU={SKU}", model.Sku);
            await _auditLogService.LogAsync("CreateSupply", "Supply", model.Sku, "Fail", $"Loi khi them vat tu {model.Name}: {ex.Message}");
            ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi lưu dữ liệu: " + ex.Message);
            await PopulateCategoriesAsync();
            return View(model);
        }
    }

    // Giao dien chinh sua vat tu y te
    [HttpGet]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Edit(int id)
    {
        var viewModel = await _supplyService.GetEditViewModelByIdAsync(id);
        if (viewModel == null)
        {
            return NotFound($"Không tìm thấy vật tư y tế có ID = {id}");
        }

        await PopulateCategoriesAsync();
        return View(viewModel);
    }

    // Xu ly chinh sua vat tu y te
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Edit(int id, SupplyEditViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync();
            return View(model);
        }

        string? oldImagePath = null;
        try
        {
            if (await _supplyService.ExistsSkuAsync(model.Sku, model.Id))
            {
                ModelState.AddModelError(nameof(model.Sku), "SKU này đã tồn tại trong hệ thống.");
                await PopulateCategoriesAsync();
                return View(model);
            }

            var original = await _supplyService.GetByIdAsync(model.Id);
            oldImagePath = original?.ImagePath;

            if (model.ImageFile != null)
            {
                model.ImagePath = await _fileUploadService.SaveProductImageAsync(model.ImageFile);
            }
            else
            {
                model.ImagePath = oldImagePath;
            }

            await _supplyService.UpdateAsync(model);

            // Xoa anh cu sau khi database duoc cap nhat thanh cong
            if (model.ImageFile != null && !string.IsNullOrEmpty(oldImagePath))
            {
                _fileUploadService.DeleteImage(oldImagePath);
            }

            await _auditLogService.LogAsync("EditSupply", "Supply", model.Id.ToString(), "Success", $"Cap nhat vat tu {model.Name} thanh cong.");
            TempData["SuccessMessage"] = "Đã cập nhật thông tin vật tư y tế thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            // Neu co anh moi tai len ma loi concurrency, xoa anh moi di de tranh file rac
            if (model.ImageFile != null && !string.IsNullOrEmpty(model.ImagePath))
            {
                _fileUploadService.DeleteImage(model.ImagePath);
            }
            await _auditLogService.LogAsync("EditSupply", "Supply", model.Id.ToString(), "Fail", "Xung dot dong thoi Concurrency.");
            ModelState.AddModelError(string.Empty, "Dữ liệu đã được người khác cập nhật. Vui lòng tải lại trang và thử lại.");
            await PopulateCategoriesAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            if (model.ImageFile != null && !string.IsNullOrEmpty(model.ImagePath))
            {
                _fileUploadService.DeleteImage(model.ImagePath);
            }
            _logger.LogError(ex, "Loi khi cap nhat vat tu y te ID={SupplyId}", model.Id);
            await _auditLogService.LogAsync("EditSupply", "Supply", model.Id.ToString(), "Fail", $"Loi cap nhat: {ex.Message}");
            ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi cập nhật dữ liệu: " + ex.Message);
            await PopulateCategoriesAsync();
            return View(model);
        }
    }

    // Giao dien xac nhan xoa mem vat tu y te
    [HttpGet]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Delete(int id)
    {
        var supply = await _supplyService.GetByIdAsync(id);
        if (supply == null)
        {
            return NotFound($"Không tìm thấy vật tư y tế có ID = {id}");
        }
        return View(supply);
    }

    // Xu ly xoa mem vat tu y te
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var supply = await _supplyService.GetByIdAsync(id);
        var result = await _supplyService.SoftDeleteAsync(id);
        if (!result)
        {
            await _auditLogService.LogAsync("SoftDeleteSupply", "Supply", id.ToString(), "Fail", "Khong tim thay vat tu de xoa.");
            return NotFound();
        }
        await _auditLogService.LogAsync("SoftDeleteSupply", "Supply", id.ToString(), "Success", $"Da xoa mem vat tu {supply?.Name}.");
        TempData["SuccessMessage"] = "Đã xóa mềm vật tư y tế thành công.";
        return RedirectToAction(nameof(Index));
    }

    // Giao dien thung rac
    [HttpGet]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Trash()
    {
        var trashed = await _supplyService.GetTrashAsync();
        return View(trashed);
    }

    // Xu ly khoi phuc vat tu y te
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageSupply")]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _supplyService.RestoreAsync(id);
        if (!result)
        {
            await _auditLogService.LogAsync("RestoreSupply", "Supply", id.ToString(), "Fail", "Khong the khoi phuc vat tu.");
            return NotFound();
        }
        var supply = await _supplyService.GetByIdAsync(id);
        await _auditLogService.LogAsync("RestoreSupply", "Supply", id.ToString(), "Success", $"Khoi phuc vat tu {supply?.Name} thanh cong.");
        TempData["SuccessMessage"] = "Đã khôi phục vật tư y tế thành công.";
        return RedirectToAction(nameof(Trash));
    }

    // Giao dien dieu chinh so luong nhanh
    [HttpGet]
    [Authorize(Policy = "CanAdjustStock")]
    public async Task<IActionResult> AdjustStock(int id)
    {
        var supply = await _supplyService.GetByIdAsync(id);
        if (supply == null)
        {
            return NotFound();
        }

        var editVm = await _supplyService.GetEditViewModelByIdAsync(id);
        if (editVm == null) return NotFound();

        var viewModel = new SupplyAdjustStockViewModel
        {
            Id = supply.Id,
            Sku = supply.Sku,
            Name = supply.Name,
            CurrentQuantity = supply.Quantity,
            AdjustAmount = 0,
            RowVersion = editVm.RowVersion
        };

        return View(viewModel);
    }

    // Xu ly dieu chinh so luong nhanh
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanAdjustStock")]
    public async Task<IActionResult> AdjustStock(int id, SupplyAdjustStockViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (model.AdjustAmount == 0)
        {
            ModelState.AddModelError(nameof(model.AdjustAmount), "Số lượng thay đổi phải khác 0.");
            return View(model);
        }

        if (model.CurrentQuantity + model.AdjustAmount < 0)
        {
            ModelState.AddModelError(nameof(model.AdjustAmount), "Số lượng tồn kho sau điều chỉnh không thể nhỏ hơn 0.");
            return View(model);
        }

        try
        {
            await _supplyService.AdjustStockAsync(model.Id, model.AdjustAmount, model.RowVersion);
            await _auditLogService.LogAsync("AdjustStock", "Supply", model.Id.ToString(), "Success", $"Dieu chinh ton kho {model.AdjustAmount} vat tu {model.Name} (Luong hien tai: {model.CurrentQuantity + model.AdjustAmount})");
            TempData["SuccessMessage"] = $"Đã điều chỉnh số lượng tồn kho thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            await _auditLogService.LogAsync("AdjustStock", "Supply", model.Id.ToString(), "Fail", "Xung dot dong thoi khi dieu chinh ton kho.");
            ModelState.AddModelError(string.Empty, "Dữ liệu đã được người khác cập nhật. Vui lòng quay lại danh sách và thực hiện lại.");
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Loi khi dieu chinh so luong vat tu ID={SupplyId}", model.Id);
            await _auditLogService.LogAsync("AdjustStock", "Supply", model.Id.ToString(), "Fail", $"Loi he thong khi dieu chinh: {ex.Message}");
            ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi khi cập nhật số lượng.");
            return View(model);
        }
    }

    // Xu ly thay anh san pham an toan
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanUploadSupplyImage")]
    public async Task<IActionResult> UploadImage(int id, IFormFile imageFile)
    {
        var supply = await _supplyService.GetByIdAsync(id);
        if (supply == null)
        {
            return NotFound("Vật tư y tế không tồn tại.");
        }

        if (imageFile == null || imageFile.Length == 0)
        {
            TempData["ErrorMessage"] = "Vui lòng chọn hình ảnh để tải lên.";
            return RedirectToAction(nameof(Edit), new { id });
        }

        string? oldImagePath = supply.ImagePath;
        string? newImagePath = null;
        try
        {
            newImagePath = await _fileUploadService.SaveProductImageAsync(imageFile);
            
            var editVm = await _supplyService.GetEditViewModelByIdAsync(id);
            if (editVm == null) return NotFound();

            editVm.ImagePath = newImagePath;
            await _supplyService.UpdateAsync(editVm);

            // Xoa anh cu neu co
            if (!string.IsNullOrEmpty(oldImagePath))
            {
                _fileUploadService.DeleteImage(oldImagePath);
            }

            await _auditLogService.LogAsync("ReplaceSupplyImage", "Supply", id.ToString(), "Success", $"Thay anh vat tu {supply.Name} thanh cong. Anh moi: {newImagePath}");
            TempData["SuccessMessage"] = "Đã thay đổi hình ảnh vật tư thành công.";
        }
        catch (Exception ex)
        {
            if (!string.IsNullOrEmpty(newImagePath))
            {
                _fileUploadService.DeleteImage(newImagePath);
            }
            _logger.LogError(ex, "Loi khi upload anh cho vat tu ID={SupplyId}", id);
            await _auditLogService.LogAsync("ReplaceSupplyImage", "Supply", id.ToString(), "Fail", $"Loi tai anh: {ex.Message}");
            TempData["ErrorMessage"] = "Lỗi khi tải ảnh: " + ex.Message;
        }

        return RedirectToAction(nameof(Edit), new { id });
    }

    // Helper nap danh muc san pham
    private async Task PopulateCategoriesAsync()
    {
        var categories = await _supplyService.GetCategoriesWithSupplyCountAsync();
        ViewBag.Categories = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToList();
    }
}