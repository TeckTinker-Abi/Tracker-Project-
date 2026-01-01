
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace HabitTracker.API.Models
    {
        public class GroupHabit
        {
            [Key]
            public int GroupHabitId { get; set; }

            [Required]
            public int GroupId { get; set; }

            [ForeignKey(nameof(GroupId))]
            public Group Group { get; set; }

            [Required]
            public string Title { get; set; }

            public string? Description { get; set; }

            public DateTime StartDate { get; set; }

            public ICollection<GroupHabitLog> Logs { get; set; }
        }
    }

