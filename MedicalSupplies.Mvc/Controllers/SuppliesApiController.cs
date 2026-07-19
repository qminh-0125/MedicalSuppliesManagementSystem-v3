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
    private const int MaxSearchKeywordLength = 100;
    private readonly ISupplyService _supplyService;

    public SuppliesApiController(ISupplyService supplyService)
    {
        _supplyService = supplyService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword)
    {
        var normalizedKeyword = keyword?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedKeyword))
        {
            ModelState.AddModelError("keyword", "Từ khóa tìm kiếm không được để trống.");
            return BadRequest(CreateSearchValidationProblem());
        }

        if (normalizedKeyword.Length > MaxSearchKeywordLength)
        {
            ModelState.AddModelError(
                "keyword",
                $"Từ khóa tìm kiếm không được vượt quá {MaxSearchKeywordLength} ký tự.");
            return BadRequest(CreateSearchValidationProblem());
        }

        var results = await _supplyService.SearchForApiAsync(normalizedKeyword);
        if (results.Count == 0)
        {
            return NotFound(CreateSearchNotFoundProblem(normalizedKeyword));
        }

        return Ok(new
        {
            keyword = normalizedKeyword,
            count = results.Count,
            items = results
        });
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

    private ValidationProblemDetails CreateSearchValidationProblem()
    {
        var problemDetails = new ValidationProblemDetails(ModelState)
        {
            Type = "https://example.com/problems/search-validation",
            Title = "Dữ liệu tìm kiếm không hợp lệ",
            Status = StatusCodes.Status400BadRequest,
            Detail = "Hãy cung cấp từ khóa từ 1 đến 100 ký tự.",
            Instance = HttpContext.Request.Path
        };

        problemDetails.Extensions["errorCode"] = "INVALID_SEARCH_KEYWORD";
        problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;
        problemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;

        return problemDetails;
    }

    private ProblemDetails CreateSearchNotFoundProblem(string keyword)
    {
        var problemDetails = new ProblemDetails
        {
            Type = "https://example.com/problems/supply-search-no-results",
            Title = "Không tìm thấy vật tư phù hợp",
            Status = StatusCodes.Status404NotFound,
            Detail = $"Không có vật tư nào phù hợp với từ khóa '{keyword}'.",
            Instance = HttpContext.Request.Path
        };

        problemDetails.Extensions["errorCode"] = "SUPPLY_SEARCH_NO_RESULTS";
        problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;
        problemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;

        return problemDetails;
    }
}
