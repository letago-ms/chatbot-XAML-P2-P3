using System;
using System.Collections.Generic;
using System.Linq;
using chatbot_wpf.Models;

namespace chatbot_wpf.Services
{
    public class TaskService
    {
        private List<TaskItem> _tasks;
        private int _nextId;

        public TaskService()
        {
            _tasks = new List<TaskItem>();
            _nextId = 1;
        }

        public TaskItem AddTask(string title, string description, DateTime? reminderDate = null)
        {
            var task = new TaskItem
            {
                Id = _nextId++,
                Title = title,
                Description = description,
                ReminderDate = reminderDate
            };
            _tasks.Add(task);
            return task;
        }

        public bool DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                _tasks.Remove(task);
                return true;
            }
            return false;
        }

        public bool MarkCompleted(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
                return true;
            }
            return false;
        }

        public List<TaskItem> GetAllTasks()
        {
            return _tasks.OrderBy(t => t.IsCompleted).ThenBy(t => t.CreatedAt).ToList();
        }

        public List<TaskItem> GetPendingTasks()
        {
            return _tasks.Where(t => !t.IsCompleted).ToList();
        }

        public List<TaskItem> GetCompletedTasks()
        {
            return _tasks.Where(t => t.IsCompleted).ToList();
        }

        public TaskItem GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public int GetTaskCount()
        {
            return _tasks.Count;
        }

        public int GetPendingCount()
        {
            return _tasks.Count(t => !t.IsCompleted);
        }

        public List<TaskItem> GetDueTasks()
        {
            var now = DateTime.Now;
            return _tasks.Where(t => t.ReminderDate.HasValue && t.ReminderDate.Value <= now && !t.IsCompleted).ToList();
        }

        public string GetTaskSummary()
        {
            int total = GetTaskCount();
            int pending = GetPendingCount();
            int completed = total - pending;
            return $"Total: {total}, Completed: {completed}, Pending: {pending}";
        }
    }
}