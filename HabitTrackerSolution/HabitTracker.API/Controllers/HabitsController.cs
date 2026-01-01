using HabitTracker.API.Data;
using HabitTracker.API.DTOs;
using HabitTracker.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HabitTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class HabitsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HabitsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 Create Habit
        [HttpPost]
        public async Task<IActionResult> CreateHabit(CreateHabitDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var habit = new Habit
            {
                Title = dto.Title,
                Frequency = dto.Frequency,
                UserId = userId
            };

            _context.Habits.Add(habit);
            await _context.SaveChangesAsync();

            return Ok(new HabitResponseDto
            {
                HabitId = habit.HabitId,
                Title = habit.Title,
                Frequency = habit.Frequency,
                CreatedAt = habit.CreatedAt
            });
        }

        // 🔹 Get My Habits
        [HttpGet]
        public async Task<IActionResult> GetMyHabits()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var habits = await _context.Habits
                .Where(h => h.UserId == userId)
                .Select(h => new HabitResponseDto
                {
                    HabitId = h.HabitId,
                    Title = h.Title,
                    Frequency = h.Frequency,
                    CreatedAt = h.CreatedAt
                })
                .ToListAsync();

            return Ok(habits);
        }

        // 🔹 Delete Habit
        [HttpDelete("{habitId}")]
        public async Task<IActionResult> DeleteHabit(int habitId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue("sub");

            var habit = await _context.Habits
                .FirstOrDefaultAsync(h => h.HabitId == habitId && h.UserId == userId);

            if (habit == null)
                return NotFound();

            _context.Habits.Remove(habit);
            await _context.SaveChangesAsync();

            return Ok("Habit deleted");
        }

        // 🔹 Toggle Daily Habit Completion
        [HttpPost("{habitId}/log")]
        public async Task<IActionResult> ToggleHabitLog(
            int habitId,
            ToggleHabitDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue("sub");

            var habit = await _context.Habits
                .FirstOrDefaultAsync(h => h.HabitId == habitId && h.UserId == userId);

            if (habit == null)
                return NotFound("Habit not found");

            var logDate = dto.Date.Date;

            var habitLog = await _context.HabitLogs
                .FirstOrDefaultAsync(l => l.HabitId == habitId && l.Date == logDate);

            if (habitLog == null)
            {
                habitLog = new HabitLog
                {
                    HabitId = habitId,
                    Date = logDate,
                    IsCompleted = dto.IsCompleted
                };
                _context.HabitLogs.Add(habitLog);
            }
            else
            {
                habitLog.IsCompleted = dto.IsCompleted;
            }

            await _context.SaveChangesAsync();
            return Ok("Habit log updated");
        }


    }
}
