using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HabitTracker.MAUI.Models
{
    public class TaskSummaryItem
    {
        public string Category { get; set; }   // Personal / Group / Direct
        public int PendingCount { get; set; }
    }

}
