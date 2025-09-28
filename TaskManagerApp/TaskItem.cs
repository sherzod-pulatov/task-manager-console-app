using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagerApp
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsDone { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Title} - {(IsDone ? "Done" : "Pending")} (Due: {DueDate.ToShortDateString()})";
        }
    }
}
