using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Services;
using Microsoft.AspNetCore.Authorization;

namespace MedicalSupplies.Mvc.Controllers;

// Bo dieu khien cho trang chu va dashboard
public class HomeController : Controller
{
    private readonly ISupplyService _supplyService;

    public HomeController(ISupplyService supplyService)
    {
        _supplyService = supplyService;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var stats = await _supplyService.GetStatsAsync();
        return View(stats);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Xu ly trang loi theo status code (nhu 404)
    public IActionResult AppStatusCode(int code)
    {
        ViewBag.Code = code;
        return View("StatusCode");
    }
}
