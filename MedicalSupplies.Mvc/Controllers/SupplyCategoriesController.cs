using MedicalSupplies.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedicalSupplies.Mvc.Controllers;

public class SupplyCategoriesController : Controller
{
    private readonly ISupplyService _supplyService;

    public SupplyCategoriesController(ISupplyService supplyService)
    {
        _supplyService = supplyService;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _supplyService.GetCategoriesWithSupplyCountAsync();
        return View(categories);
    }
}
