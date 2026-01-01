using HabitTracker.MAUI.Models.Auth;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;


namespace HabitTracker.MAUI.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        //public AuthService()
        //{
        //    _httpClient = new HttpClient
        //    {
        //        BaseAddress = new Uri("http://localhost:5169/")
        //        //http://10.0.2.2:5000/ 
        //        // https://localhost:7103/

        //    };
        //}

        public AuthService()
        {
#if ANDROID
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://10.50.203.96:5169/")
            };
#else
    _httpClient = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5169/")
    };
#endif
        }

        // 🔐 LOGIN
        public async Task<string?> LoginAsync(string email, string password)
        {
            var payload = new
            {
                email,
                password
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Auth/login", content);

            if (!response.IsSuccessStatusCode)
                return null;

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);

            return doc.RootElement.GetProperty("token").GetString();
        }

        // 📝 REGISTER (with phone number)
        //public async Task<string?> RegisterAsync(string email, string phone, string password)
        //{
        //    var payload = new { email, phone, password };

        //    var response = await _httpClient.PostAsJsonAsync(
        //        "api/auth/register",
        //        payload);

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        return await response.Content.ReadAsStringAsync();
        //    }

        //    return null; // null = success
        //}

        // 🔐 REGISTER
        //    public async Task<(bool success, string message)> RegisterAsync(
        //   string name,
        //  int age,
        //   string email,
        //  string phoneNumber,
        //  string password)
        //    {
        //        var payload = new
        //        {
        //            name = name,
        //            age = age,
        //            email = email,
        //            password = password,
        //            phoneNumber = phoneNumber , // ✅ FIX IS HERE

        //        };

        //        var json = JsonSerializer.Serialize(payload);

        //        var content = new StringContent(json, Encoding.UTF8, "application/json");

        //        var response = await _httpClient.PostAsync("api/Auth/register", content);
        //        var responseBody = await response.Content.ReadAsStringAsync();

        //        Debug.WriteLine("📤 REGISTER REQUEST JSON:");
        //        Debug.WriteLine(json);

        //        Debug.WriteLine("📥 REGISTER RESPONSE STATUS:");
        //        Debug.WriteLine(response.StatusCode);

        //        Debug.WriteLine("📥 REGISTER RESPONSE BODY:");
        //        Debug.WriteLine(responseBody);


        //        if (!response.IsSuccessStatusCode)
        //            return (false, responseBody);

        //        return (true, "Registration successful");
        //    }


        //}

        public async Task<(bool success, string message)> RegisterAsync(RegisterRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/Auth/register",
                request
            );

            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // API returns plain string errors
                return (false, content.Replace("\"", ""));
            }

            return (true, "Registration successful");
        }
    }
}

