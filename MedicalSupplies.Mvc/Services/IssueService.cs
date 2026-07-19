using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public class IssueService : IIssueService
{
    private readonly IIssueRepository _issueRepository;
    private readonly ISupplyRepository _supplyRepository;
    private readonly IAuditLogService _auditLogService;

    public IssueService(IIssueRepository issueRepository, ISupplyRepository supplyRepository, IAuditLogService auditLogService)
    {
        _issueRepository = issueRepository;
        _supplyRepository = supplyRepository;
        _auditLogService = auditLogService;
    }

    public async Task CreateIssueAsync(IssueCreateViewModel model)
    {
        await using var transaction = await _issueRepository.BeginTransactionAsync();
        try
        {
            var supply = await _supplyRepository.GetByIdAsync(model.SupplyId);
            if (supply == null)
            {
                throw new InvalidOperationException("Vật tư y tế không tồn tại.");
            }

            if (supply.Quantity < model.Quantity)
            {
                throw new InvalidOperationException($"Số lượng tồn kho không đủ để xuất. Số lượng hiện tại: {supply.Quantity}, số lượng yêu cầu: {model.Quantity}.");
            }

            var totalAmount = supply.UnitPrice * model.Quantity;

            var issue = new Issue
            {
                RecipientName = model.RecipientName,
                IssueDate = DateTime.Now,
                TotalValue = totalAmount
            };

            await _issueRepository.AddAsync(issue);
            await _issueRepository.SaveChangesAsync();

            var issueItem = new IssueItem
            {
                IssueId = issue.Id,
                SupplyId = supply.Id,
                Quantity = model.Quantity,
                UnitPrice = supply.UnitPrice
            };

            issue.IssueItems.Add(issueItem);

            supply.Quantity -= model.Quantity;
            supply.LastUpdatedAt = DateTime.Now;

            await _supplyRepository.UpdateAsync(supply, supply.RowVersion);
            await _issueRepository.SaveChangesAsync();

            await transaction.CommitAsync();

            // Ghi audit log khi thanh cong
            await _auditLogService.LogAsync("CreateIssue", "Issue", issue.Id.ToString(), "Success", $"Xuat kho {model.Quantity} {supply.Name} den {model.RecipientName}.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            // Ghi audit log that bai
            await _auditLogService.LogAsync("CreateIssue", "Issue", null, "Fail", $"Loi xuat kho: {ex.Message}");
            throw;
        }
    }

    public async Task<IssueHistoryViewModel> GetHistoryAsync()
    {
        var issues = await _issueRepository.GetAllReadOnlyAsync();
        var model = new IssueHistoryViewModel
        {
            Issues = issues.Select(i => new IssueHistoryItemViewModel
            {
                Id = i.Id,
                RecipientName = i.RecipientName,
                IssueDate = i.IssueDate,
                TotalValue = i.TotalValue,
                Items = i.IssueItems.Select(ii => new IssueItemDetailsViewModel
                {
                    Id = ii.Id,
                    SupplySku = ii.Supply?.Sku ?? "N/A",
                    SupplyName = ii.Supply?.Name ?? "Vật tư không xác định",
                    Quantity = ii.Quantity,
                    UnitPrice = ii.UnitPrice
                }).ToList()
            }).ToList()
        };

        return model;
    }
}
