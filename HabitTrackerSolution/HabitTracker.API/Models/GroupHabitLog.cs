namespace HabitTracker.API.Models
{
    public class GroupHabitLog
    {
        public int GroupHabitLogId { get; set; }

        public int GroupHabitId { get; set; }
        public GroupHabit GroupHabit { get; set; }

        public string UserId { get; set; }
        public User User { get; set; }


        public DateTime Date { get; set; }
        public bool IsCompleted { get; set; }
    }

}
