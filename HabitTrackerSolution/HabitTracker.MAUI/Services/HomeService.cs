using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using HabitTracker.MAUI.Models;
using Microsoft.Maui.Storage;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HabitTracker.MAUI.Services
{
    public class HomeService
    {
        private readonly HttpClient _httpClient;

        public HomeService()
        {
            _httpClient = new HttpClient
            {
                // ANDROID EMULATOR
                BaseAddress = new System.Uri("http://10.0.2.2:5169/")

                // WINDOWS:
                // BaseAddress = new System.Uri("https://localhost:7103/")
            };

            // Attach JWT token if available
            var token = Preferences.Get("jwt_token", string.Empty);
            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // ============================
        // USER INFO
        // ============================

        public async Task<string> GetUserNameAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/home/username");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsStringAsync();
            }
            catch { }

            return "User";
        }

        public async Task<string> GetMotivationAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/home/motivation");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsStringAsync();
            }
            catch { }

            return "Small progress is still progress.";
        }

        // ============================
        // NEWS / ACTIVITY
        // ============================

        public async Task<List<ActivityItem>> GetRecentActivitiesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/home/activities");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<ActivityItem>>();
                    return data ?? new List<ActivityItem>();
                }
            }
            catch { }

            return new List<ActivityItem>
            {
                new ActivityItem
                {
                    Title = "Welcome to HabitTracker 🎉",
                    TimeAgo = "Just now"
                }
            };
        }

        // ============================
        // TODAY TASK SUMMARY
        // ============================

        public async Task<List<TaskSummaryItem>> GetTodayTaskSummaryAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/home/today-summary");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<TaskSummaryItem>>();
                    return data ?? new List<TaskSummaryItem>();
                }
            }
            catch { }

            return new List<TaskSummaryItem>
            {
                new TaskSummaryItem { Category = "Personal Tasks", PendingCount = 0 },
                new TaskSummaryItem { Category = "Group Tasks", PendingCount = 0 },
                new TaskSummaryItem { Category = "Direct Tasks", PendingCount = 0 }
            };
        }
    }
}
