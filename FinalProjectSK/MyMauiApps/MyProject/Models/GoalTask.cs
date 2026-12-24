using System;
using System.Collections.Generic;
using System.Text;


using SQLite;

namespace MyWay.Models
{
    public class GoalTask
    {
        [PrimaryKey, AutoIncrement]
        public int GoalTaskId { get; set; }

        public int GoalId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; }
    }
}

