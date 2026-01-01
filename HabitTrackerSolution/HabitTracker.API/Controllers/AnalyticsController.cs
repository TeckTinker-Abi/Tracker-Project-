using HabitTracker.API.Data;
using HabitTracker.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;

namespace HabitTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AnalyticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        // 🔹 DAILY (last N days)
        [HttpGet("daily")]
        public async Task<IActionResult> Daily([FromQuery] int days = 30)
        {
            var userId = GetUserId();
            var fromDate = DateTime.UtcNow.Date.AddDays(-days + 1);

            var data = await _context.HabitLogs
                .Where(l => l.IsCompleted &&
                            l.Date >= fromDate &&
                            _context.Habits.Any(h => h.HabitId == l.HabitId && h.UserId == userId))
                .GroupBy(l => l.Date.Date)
                .Select(g => new DailyCountDto
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return Ok(data);
        }

        // 🔹 WEEKLY (ISO week)
        [HttpGet("weekly")]
        public IActionResult Weekly([FromQuery] int weeks = 8)
        {
            var userId = GetUserId();
            var fromDate = DateTime.UtcNow.Date.AddDays(-7 * weeks);

            var data = _context.HabitLogs
                .Where(l => l.IsCompleted &&
                            l.Date >= fromDate &&
                            _context.Habits.Any(h => h.HabitId == l.HabitId && h.UserId == userId))
                .AsEnumerable() // switch to in-memory LINQ
                .GroupBy(l =>
                {
                    var cal = CultureInfo.InvariantCulture.Calendar;
                    var week = cal.GetWeekOfYear(
                        l.Date,
                        CalendarWeekRule.FirstFourDayWeek,
                        DayOfWeek.Monday
                    );
                    return $"{l.Date.Year}-W{week:D2}";
                })
                .Select(g => new PeriodSummaryDto
                {
                    Period = g.Key,
                    CompletedCount = g.Count()
                })
                .OrderBy(x => x.Period)
                .ToList(); // ❌ NO await here

            return Ok(data);
        }


        // 🔹 MONTHLY
        // MONTHLY
        [HttpGet("monthly")]
        public async Task<IActionResult> Monthly([FromQuery] int months = 6)
        {
            var userId = GetUserId();
            var fromDate = DateTime.UtcNow.Date.AddMonths(-months);

            // 1️⃣ SQL-safe aggregation
            var rawData = await _context.HabitLogs
                .Where(l => l.IsCompleted &&
                            l.Date >= fromDate &&
                            _context.Habits.Any(h =>
                                h.HabitId == l.HabitId &&
                                h.UserId == userId))
                .GroupBy(l => new
                {
                    l.Date.Year,
                    l.Date.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Count = g.Count()
                })
                .ToListAsync();

            // 2️⃣ In-memory formatting (EF Core safe)
            var result = rawData
                .Select(x => new PeriodSummaryDto
                {
                    Period = new DateTime(x.Year, x.Month, 1)
                                .ToString("MMM yyyy"), // 👈 Jan 2025
                    CompletedCount = x.Count
                })
                .OrderBy(x => x.Period)
                .ToList();

            return Ok(result);
        }

    }
}
