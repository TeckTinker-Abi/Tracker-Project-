namespace HabitTracker.API.DTOs
{
    public class GroupHabitResponseDto
    {
        public int GroupHabitId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
    }
}
