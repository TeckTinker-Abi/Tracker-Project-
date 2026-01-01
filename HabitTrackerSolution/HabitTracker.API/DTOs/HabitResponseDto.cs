namespace HabitTracker.API.DTOs
{
    public class HabitResponseDto
    {
        public int HabitId { get; set; }
        public string Title { get; set; }
        public string Frequency { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
