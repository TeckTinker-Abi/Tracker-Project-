using HabitTracker.API.Data;
using HabitTracker.API.DTOs.Home;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.API.Services
{
    public class HomeService
    {
        private readonly ApplicationDbContext _context;

        public HomeService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================
        // USER NAME
        // ============================
        public async Task<string> GetUserNameAsync(string userId)
        {
            return await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.Name)
                .FirstOrDefaultAsync() ?? "User";
        }

        // ============================
        // MOTIVATION
        // ============================
        public string GetMotivation()
        {
            return "Small progress is still progress.";
        }

        // ============================
        // RECENT ACTIVITIES
        // ============================
        public async Task<List<HomeActivityDto>> GetRecentActivitiesAsync(string userId)
        {
            var activities = new List<HomeActivityDto>();

            // ----------------------------
            // PERSONAL HABIT COMPLETIONS
            // ----------------------------
            var personalLogs = await _context.HabitLogs
                .Include(h => h.Habit)
                .Where(h =>
                    h.IsCompleted &&
                    h.Habit.UserId == userId)
                .OrderByDescending(h => h.Date)
                .Take(3)
                .ToListAsync(); // ✅ DB ends here

            activities.AddRange(
                personalLogs.Select(h => new HomeActivityDto
                {
                    Title = $"You completed \"{h.Habit.Title}\"",
                    TimeAgo = GetTimeAgo(h.Date) // ✅ IN-MEMORY
                })
            );

            // ----------------------------
            // GROUP HABIT COMPLETIONS
            // ----------------------------
            var groupLogs = await _context.GroupHabitLogs
                .Where(g =>
                    g.IsCompleted &&
                    g.UserId == userId)
                .OrderByDescending(g => g.Date)
                .Take(2)
                .ToListAsync(); // ✅ DB ends here

            activities.AddRange(
                groupLogs.Select(g => new HomeActivityDto
                {
                    Title = "You completed a group habit",
                    TimeAgo = GetTimeAgo(g.Date) // ✅ IN-MEMORY
                })
            );

            return activities;
        }

        // ============================
        // TODAY SUMMARY
        // ============================
        public async Task<List<HomeTaskSummaryDto>> GetTodayTaskSummaryAsync(string userId)
        {
            var personalCount = await _context.Habits
                .CountAsync(h => h.UserId == userId);

            var groupCount = await _context.GroupHabits
                .Join(
                    _context.GroupMembers,
                    gh => gh.GroupId,
                    gm => gm.GroupId,
                    (gh, gm) => new { gh, gm }
                )
                .CountAsync(x => x.gm.UserId == userId);

            return new List<HomeTaskSummaryDto>
            {
                new HomeTaskSummaryDto
                {
                    Category = "Personal Habits",
                    PendingCount = personalCount
                },
                new HomeTaskSummaryDto
                {
                    Category = "Group Habits",
                    PendingCount = groupCount
                },
                new HomeTaskSummaryDto
                {
                    Category = "Direct Tasks",
                    PendingCount = 0
                }
            };
        }

        // ============================
        // HELPER (IN-MEMORY ONLY)
        // ============================
        private static string GetTimeAgo(DateTime date)
        {
            var span = DateTime.UtcNow - date;

            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes} min ago";
            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours} hrs ago";

            return $"{(int)span.TotalDays} days ago";
        }
    }
}
