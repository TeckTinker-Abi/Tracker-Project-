namespace HabitTracker.API.DTOs
{
    public class GroupResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MentorId { get; set; }
        public List<GroupMemberDto> Members { get; set; }
    }

    public class GroupMemberDto
    {
        public string UserId { get; set; }
        public bool IsMentor { get; set; }
    }
}
