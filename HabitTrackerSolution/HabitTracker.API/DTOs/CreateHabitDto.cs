namespace HabitTracker.API.DTOs
{
    public class CreateHabitDto
    {
        public string Title { get; set; }
        public string Frequency { get; set; } = "Daily";
    }
}
