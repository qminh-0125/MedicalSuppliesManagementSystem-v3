using MedicalSupplies.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MedicalSupplies.Mvc.Controllers;

// API Controller cung cap thong tin vat tu y te
[ApiController]
[Route("api/supplies")]
[Authorize(Policy = "CanViewSupply")]
public class SuppliesApiController : ControllerBase
{
    private readonly ISupplyService _supplyService;

    public SuppliesApiController(ISupplyService supplyService)
    {
        _supplyService = supplyService;
    }

    // Lay chi tiet vat tu theo ID, tra ve ProblemDetails neu khong tim thay
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var supply = await _supplyService.GetByIdAsync(id);
        if (supply == null)
        {
            var problemDetails = new ProblemDetails
            {
                Type = "https://example.com/problems/supply-not-found",
                Title = "Vat tu khong tim thay",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Khong tim thay vat tu y te co ID = {id} trong he thong.",
                Instance = HttpContext.Request.Path
            };

            problemDetails.Extensions["errorCode"] = "SUPPLY_NOT_FOUND";
            problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;
            problemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;

            return NotFound(problemDetails);
        }

        return Ok(supply);
    }
}
