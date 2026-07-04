using System;
using System.Collections.Generic;
using System.Text;

namespace chatbot_wpf.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }

        public TaskItem()
        {
            CreatedAt = DateTime.Now;
            IsCompleted = false;
        }

        public TaskItem(string title, string description) : this()
        {
            Title = title;
            Description = description;
        }

        public string StatusText => IsCompleted ? "Completed" : "Pending";
    }
}
