using HabitTracker.API.Models;

namespace HabitTracker.API.Models
{

    public class GroupMember
{
    public int GroupMemberId { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; }



        public string UserId { get; set; }
        public User User { get; set; }
        public bool IsMentor { get; set; }


        
    }
}