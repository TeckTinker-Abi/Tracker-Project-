using HabitTracker.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HabitTracker.API.Controllers
{
    [ApiController]
    [Route("api/home")]
    [Authorize]
    public class HomeController : ControllerBase
    {
        private readonly HomeService _homeService;

        public HomeController(HomeService homeService)
        {
            _homeService = homeService;
        }

        private string UserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // ============================
        // USERNAME
        // ============================

        [HttpGet("username")]
        public async Task<IActionResult> GetUserName()
        {
            var name = await _homeService.GetUserNameAsync(UserId);
            return Ok(name);
        }

        // ============================
        // MOTIVATION
        // ============================

        [HttpGet("motivation")]
        public IActionResult GetMotivation()
        {
            return Ok(_homeService.GetMotivation());
        }

        // ============================
        // ACTIVITIES
        // ============================

        [HttpGet("activities")]
        public async Task<IActionResult> GetActivities()
        {
            var data = await _homeService.GetRecentActivitiesAsync(UserId);
            return Ok(data);
        }

        // ============================
        // TODAY SUMMARY
        // ============================

        [HttpGet("today-summary")]
        public async Task<IActionResult> GetTodaySummary()
        {
            var data = await _homeService.GetTodayTaskSummaryAsync(UserId);
            return Ok(data);
        }
    }
}


