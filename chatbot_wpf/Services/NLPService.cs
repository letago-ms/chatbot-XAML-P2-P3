using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace chatbot_wpf.Services
{
    public class NLPService
    {
        // Keywords for different actions
        private Dictionary<string, List<string>> _actionKeywords;

        public NLPService()
        {
            InitializeActionKeywords();
        }

        private void InitializeActionKeywords()
        {
            _actionKeywords = new Dictionary<string, List<string>>
            {
                { "add_task", new List<string> { "add task", "create task", "new task", "save task", "add to do", "create to-do" } },
                { "view_tasks", new List<string> { "view tasks", "show tasks", "list tasks", "display tasks", "what are my tasks" } },
                { "complete_task", new List<string> { "complete task", "finish task", "mark done", "task done" } },
                { "delete_task", new List<string> { "delete task", "remove task", "clear task" } },
                { "set_reminder", new List<string> { "set reminder", "remind me", "add reminder", "create reminder" } },
                { "start_quiz", new List<string> { "start quiz", "take quiz", "begin quiz", "do quiz", "play quiz" } },
                { "view_log", new List<string> { "view log", "show log", "activity log", "what have you done", "show history" } },
                { "help", new List<string> { "help", "what can you do", "how to use" } }
            };
        }

        public string DetectIntent(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "unknown";

            string lowerInput = input.ToLower().Trim();

            // Check for task-related commands
            if (ContainsAny(lowerInput, _actionKeywords["add_task"]))
                return "add_task";

            if (ContainsAny(lowerInput, _actionKeywords["view_tasks"]))
                return "view_tasks";

            if (ContainsAny(lowerInput, _actionKeywords["complete_task"]))
                return "complete_task";

            if (ContainsAny(lowerInput, _actionKeywords["delete_task"]))
                return "delete_task";

            if (ContainsAny(lowerInput, _actionKeywords["set_reminder"]))
                return "set_reminder";

            if (ContainsAny(lowerInput, _actionKeywords["start_quiz"]))
                return "start_quiz";

            if (ContainsAny(lowerInput, _actionKeywords["view_log"]))
                return "view_log";

            if (ContainsAny(lowerInput, _actionKeywords["help"]))
                return "help";

            return "unknown";
        }

        public (string title, string description, DateTime? reminder) ExtractTaskDetails(string input)
        {
            string lowerInput = input.ToLower();
            string title = "";
            string description = "";
            DateTime? reminder = null;

            // Try to extract task title after "task", "to do", "remind me", etc.
            string[] taskTriggers = { "add task", "create task", "new task", "add to do", "create to-do", "remind me to" };

            foreach (var trigger in taskTriggers)
            {
                if (lowerInput.Contains(trigger))
                {
                    int startIndex = lowerInput.IndexOf(trigger) + trigger.Length;
                    if (startIndex < input.Length)
                    {
                        title = input.Substring(startIndex).Trim();
                        // Remove trailing punctuation
                        title = Regex.Replace(title, @"[.!?,;:""'()\[\]{}]$", "");
                        break;
                    }
                }
            }

            // If no title found, use default
            if (string.IsNullOrEmpty(title))
            {
                title = input.Length > 30 ? input.Substring(0, 30) + "..." : input;
            }

            // Try to extract reminder date
            if (lowerInput.Contains("tomorrow"))
                reminder = DateTime.Now.AddDays(1);
            else if (lowerInput.Contains("next week"))
                reminder = DateTime.Now.AddDays(7);
            else if (lowerInput.Contains("in 2 days"))
                reminder = DateTime.Now.AddDays(2);
            else if (lowerInput.Contains("in 3 days"))
                reminder = DateTime.Now.AddDays(3);
            else if (lowerInput.Contains("in 5 days"))
                reminder = DateTime.Now.AddDays(5);
            else if (lowerInput.Contains("in a week"))
                reminder = DateTime.Now.AddDays(7);

            // Extract using regex for days
            if (!reminder.HasValue)
            {
                var match = Regex.Match(lowerInput, @"in (\d+) days?");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int days))
                {
                    reminder = DateTime.Now.AddDays(days);
                }
            }

            // Extract using regex for date
            if (!reminder.HasValue)
            {
                var match = Regex.Match(lowerInput, @"on (\d{1,2}/\d{1,2}/\d{4})");
                if (match.Success && DateTime.TryParse(match.Groups[1].Value, out DateTime date))
                {
                    reminder = date;
                }
            }

            return (title, description, reminder);
        }

        public int ExtractTaskId(string input)
        {
            var match = Regex.Match(input, @"#?(\d+)");
            if (match.Success && int.TryParse(match.Groups[1].Value, out int id))
            {
                return id;
            }
            return -1;
        }

        private bool ContainsAny(string input, List<string> keywords)
        {
            foreach (var keyword in keywords)
            {
                if (input.Contains(keyword))
                    return true;
            }
            return false;
        }

        public string GetHelpText()
        {
            return "I can help you with:\n" +
                   "  [Tasks] 'Add task' - Add a new task\n" +
                   "  [Tasks] 'View tasks' - See all your tasks\n" +
                   "  [Tasks] 'Complete task #1' - Mark a task as done\n" +
                   "  [Tasks] 'Delete task #1' - Remove a task\n" +
                   "  [Reminders] 'Remind me to ... tomorrow' - Set a reminder\n" +
                   "  [Quiz] 'Start quiz' - Test your cybersecurity knowledge\n" +
                   "  [Log] 'Show activity log' - See recent activity\n" +
                   "  [Chat] 'Tell me about passwords' - Ask about cybersecurity\n" +
                   "  [Security] Ask about phishing, MFA, malware, ransomware, backups, breaches, devices, privacy, scams, or social engineering";
        }
    }
}