using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.API.Models
{
    public class HabitLog
    {
        [Key]
        public int HabitLogId { get; set; }

        [Required]
        public int HabitId { get; set; }

        [ForeignKey("HabitId")]
        public Habit Habit { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public bool IsCompleted { get; set; }
    }
}
