using System.Net.Http.Headers;

namespace HabitTracker.MAUI.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;

        public ApiService()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("http://10.0.2.2:5169/")

            };
        }

        public void SetToken(string token)
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJkMTNjMzNkOC0yOWZlLTQwZGUtYWRlZS05NjdkMzlmYzdiNDciLCJqdGkiOiJiNzgxM2MxYi0wZDc4LTRmYTAtOTUxMy0xZTU4OTk0YWM3YjYiLCJleHAiOjE3NjY1MTgzMzIsImlzcyI6IkhhYml0VHJhY2tlckFQSSIsImF1ZCI6IkhhYml0VHJhY2tlckNsaWVudCJ9.yCtgmBLZfrnUJs_VmOejRrZD-YM26Llu5aDqWVLb4V4");
        }

        public async Task<string> GetAsync(string url)
        {
            var response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
