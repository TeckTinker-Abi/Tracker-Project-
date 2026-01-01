


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.API.Models
{
    public class Habit
    {
        [Key]
        public int HabitId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Frequency { get; set; } = "Daily";

        [Required]
        public string UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ❌ REMOVE THIS
        // public string Name { get; set; }

        public ICollection<GroupHabit> GroupHabits { get; set; } = new List<GroupHabit>();
    }
}
