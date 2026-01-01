namespace HabitTracker.API.DTOs
{
    public class CreateGroupDto
    {
        public string Name { get; set; }
    }

    public class JoinGroupDto
    {
        public int GroupId { get; set; }
    }

    public class AssignGroupHabitDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
    }

    public class GroupHabitLogDto
    {
        public int GroupHabitId { get; set; }
        public DateTime Date { get; set; }
        public bool IsCompleted { get; set; }
    }

}
