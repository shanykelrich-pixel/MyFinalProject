using System;
using System.Collections.Generic;
using System.Text;



using SQLite;

namespace MyWay.Models
{
    public class Goal
    {
        [PrimaryKey, AutoIncrement]
        public int GoalId { get; set; }

        public int UserId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime TargetDate { get; set; }

        public bool IsCompleted { get; set; }
    }
}
