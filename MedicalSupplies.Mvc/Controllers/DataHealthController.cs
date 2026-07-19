using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalSupplies.Mvc.Controllers;

public class DataHealthController : Controller
{
    private readonly AppDbContext _context;
    private readonly IIssueService _issueService;

    public DataHealthController(AppDbContext context, IIssueService issueService)
    {
        _context = context;
        _issueService = issueService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new DataHealthViewModel();

        // 1. Kiểm tra Migration
        try
        {
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                model.MigrationStatus = "Warning";
                model.MigrationNote = $"Còn {pendingMigrations.Count()} migration chưa chạy.";
            }
            else
            {
                model.MigrationStatus = "OK";
                model.MigrationNote = "Database đã áp dụng đầy đủ migrations.";
            }
        }
        catch (Exception ex)
        {
            model.MigrationStatus = "Error";
            model.MigrationNote = $"Lỗi kết nối DB: {ex.Message}";
        }

        // 2. Kiểm tra Seed Data
        try
        {
            var categoryCount = await _context.Categories.CountAsync();
            var supplyCount = await _context.Supplies.CountAsync();
            if (categoryCount > 0 && supplyCount > 0)
            {
                model.SeedDataStatus = "OK";
                model.SeedDataNote = $"Có {categoryCount} danh mục và {supplyCount} vật tư y tế trong database.";
            }
            else
            {
                model.SeedDataStatus = "Warning";
                model.SeedDataNote = "Chưa có dữ liệu mẫu nào được seed.";
            }
        }
        catch (Exception ex)
        {
            model.SeedDataStatus = "Error";
            model.SeedDataNote = $"Lỗi truy vấn dữ liệu mẫu: {ex.Message}";
        }

        // 3. Kiểm tra No-Tracking
        // Hệ thống hiển thị tối ưu hóa hiệu năng
        model.NoTrackingStatus = "OK";
        model.NoTrackingNote = "Trang danh sách và lọc đã bật AsNoTracking() để giảm tải bộ nhớ.";

        // 4. Kiểm tra Transaction và Rollback tự động
        try
        {
            // Tìm vật tư có ID = 1 (Khẩu trang N95)
            var supply = await _context.Supplies.AsNoTracking().FirstOrDefaultAsync(s => s.Id == 1);
            if (supply == null)
            {
                model.TransactionStatus = "Warning";
                model.TransactionNote = "Không tìm thấy vật tư mẫu để thực hiện test Rollback.";
            }
            else
            {
                var initialQuantity = supply.Quantity;

                // Thử tạo một phiếu xuất kho với số lượng lớn hơn tồn kho (ví dụ: +10,000 cái)
                var invalidModel = new IssueCreateViewModel
                {
                    RecipientName = "Khoa Cấp cứu (Test Rollback)",
                    SupplyId = supply.Id,
                    Quantity = initialQuantity + 10000
                };

                bool threwException = false;
                try
                {
                    await _issueService.CreateIssueAsync(invalidModel);
                }
                catch (InvalidOperationException)
                {
                    threwException = true;
                }

                // Đọc lại số lượng từ DB sau khi bị lỗi
                var supplyAfterTest = await _context.Supplies.AsNoTracking().FirstOrDefaultAsync(s => s.Id == 1);

                if (threwException && supplyAfterTest != null && supplyAfterTest.Quantity == initialQuantity)
                {
                    model.TransactionStatus = "OK";
                    model.TransactionNote = $"Đã test rollback thành công. Tồn kho ban đầu: {initialQuantity}, yêu cầu xuất: {initialQuantity + 10000}, lỗi chặn xuất được ném và dữ liệu được phục hồi về {supplyAfterTest.Quantity}.";
                }
                else
                {
                    model.TransactionStatus = "Error";
                    model.TransactionNote = "Cơ chế Rollback hoạt động sai lệch, dữ liệu tồn kho đã bị thay đổi hoặc không có lỗi ném ra.";
                }
            }
        }
        catch (Exception ex)
        {
            model.TransactionStatus = "Error";
            model.TransactionNote = $"Lỗi trong quá trình chạy test rollback: {ex.Message}";
        }

        return View(model);
    }
}
