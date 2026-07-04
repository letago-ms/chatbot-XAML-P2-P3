using System;
using System.Collections.Generic;
using System.Linq;
using chatbot_wpf.Models;

namespace chatbot_wpf.Services
{
    public class ActivityLogService
    {
        private List<ActivityLogEntry> _entries;
        private int _nextId;
        private const int MaxEntries = 50;

        public ActivityLogService()
        {
            _entries = new List<ActivityLogEntry>();
            _nextId = 1;
        }

        public void Log(string action, string details, string category = "General")
        {
            var entry = new ActivityLogEntry
            {
                Id = _nextId++,
                Action = action,
                Details = details,
                Category = category,
                Timestamp = DateTime.Now
            };

            _entries.Add(entry);

            // Trim if too many entries
            if (_entries.Count > MaxEntries)
            {
                _entries = _entries.OrderByDescending(e => e.Timestamp).Take(MaxEntries).ToList();
            }
        }

        public List<ActivityLogEntry> GetRecentEntries(int count = 10)
        {
            return _entries.OrderByDescending(e => e.Timestamp).Take(count).ToList();
        }

        public List<ActivityLogEntry> GetEntriesByCategory(string category)
        {
            return _entries.Where(e => e.Category == category).OrderByDescending(e => e.Timestamp).ToList();
        }

        public List<ActivityLogEntry> GetAllEntries()
        {
            return _entries.OrderByDescending(e => e.Timestamp).ToList();
        }

        public string GetLogSummary(int count = 10)
        {
            var entries = GetRecentEntries(count);
            if (entries.Count == 0)
                return "No activity logged yet.";

            var result = $"Recent Activity (Last {entries.Count} entries):\n";
            for (int i = 0; i < entries.Count; i++)
            {
                result += $"  {i + 1}. {entries[i]}\n";
            }
            return result;
        }

        public int GetEntryCount()
        {
            return _entries.Count;
        }

        public void Clear()
        {
            _entries.Clear();
            _nextId = 1;
            Log("Log Cleared", "Activity log was cleared", "System");
        }

        public string GetStatistics()
        {
            var categories = _entries.GroupBy(e => e.Category)
                .Select(g => $"{g.Key}: {g.Count()}")
                .ToList();

            return $"Total entries: {_entries.Count}\n" +
                   $"Categories: {string.Join(", ", categories)}";
        }
    }
}