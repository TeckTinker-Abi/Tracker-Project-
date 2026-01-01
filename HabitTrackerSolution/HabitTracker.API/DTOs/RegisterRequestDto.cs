namespace HabitTracker.API.DTOs
{
    public class RegisterRequestDto
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Password { get; set; }
    }
}
