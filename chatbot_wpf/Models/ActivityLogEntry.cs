using System;
using System.Collections.Generic;
using System.Text;

namespace chatbot_wpf.Models
{
    public class ActivityLogEntry
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public string Category { get; set; }

        public ActivityLogEntry()
        {
            Timestamp = DateTime.Now;
        }

        public ActivityLogEntry(string action, string details, string category = "General") : this()
        {
            Action = action;
            Details = details;
            Category = category;
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss}] {Category}: {Action} - {Details}";
        }
    }
}
