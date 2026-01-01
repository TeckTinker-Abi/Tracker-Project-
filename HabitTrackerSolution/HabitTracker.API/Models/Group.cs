using HabitTracker.API.Models;

public class Group
{
    public int GroupId { get; set; }
    public string Name { get; set; }

    public string MentorId { get; set; }
    public User Mentor { get; set; }

    public ICollection<GroupMember> Members { get; set; }
    public ICollection<GroupHabit> Habits { get; set; }
    
}
