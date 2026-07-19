using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using Microsoft.AspNetCore.Authorization;

namespace MedicalSupplies.Mvc.Controllers;

[Authorize(Policy = "CanViewSupply")]
public class IssuesController : Controller
{
    private readonly IIssueService _issueService;
    private readonly ISupplyService _supplyService;

    public IssuesController(IIssueService issueService, ISupplyService supplyService)
    {
        _issueService = issueService;
        _supplyService = supplyService;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var supplies = await _supplyService.GetAllReadOnlyAsync();
        var viewModel = new IssueCreateViewModel
        {
            Quantity = 1,
            SuppliesList = supplies.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = $"{s.Name} - SKU: {s.Sku} (Còn {s.Quantity})"
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IssueCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var supplies = await _supplyService.GetAllReadOnlyAsync();
            model.SuppliesList = supplies.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = $"{s.Name} - SKU: {s.Sku} (Còn {s.Quantity})"
            }).ToList();
            return View(model);
        }

        try
        {
            await _issueService.CreateIssueAsync(model);
            TempData["SuccessMessage"] = "Xuất kho vật tư y tế thành công.";
            return RedirectToAction(nameof(Success));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            var supplies = await _supplyService.GetAllReadOnlyAsync();
            model.SuppliesList = supplies.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = $"{s.Name} - SKU: {s.Sku} (Còn {s.Quantity})"
            }).ToList();
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Success()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var history = await _issueService.GetHistoryAsync();
        return View(history);
    }
}
