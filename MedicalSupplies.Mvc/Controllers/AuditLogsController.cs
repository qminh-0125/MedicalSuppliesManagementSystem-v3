using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalSupplies.Mvc.Controllers
{
    [Authorize(Policy = "CanViewAuditLog")]
    public class AuditLogsController : Controller
    {
        private readonly AppDbContext _context;

        public AuditLogsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? userFilter, string? actionFilter, string? resultFilter, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.AuditLogs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(userFilter))
            {
                query = query.Where(l => l.UserName != null && l.UserName.Contains(userFilter));
            }
            if (!string.IsNullOrWhiteSpace(actionFilter))
            {
                query = query.Where(l => l.Action.Contains(actionFilter));
            }
            if (!string.IsNullOrWhiteSpace(resultFilter))
            {
                query = query.Where(l => l.Result == resultFilter);
            }
            if (fromDate.HasValue)
            {
                query = query.Where(l => l.CreatedAt >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(l => l.CreatedAt <= endOfDay);
            }

            var logs = await query.OrderByDescending(l => l.CreatedAt).ToListAsync();

            ViewData["UserFilter"] = userFilter;
            ViewData["ActionFilter"] = actionFilter;
            ViewData["ResultFilter"] = resultFilter;
            ViewData["FromDate"] = fromDate?.ToString("yyyy-MM-dd");
            ViewData["ToDate"] = toDate?.ToString("yyyy-MM-dd");

            return View(logs);
        }
    }
}
