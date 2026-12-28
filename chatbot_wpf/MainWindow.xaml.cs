using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Threading.Tasks;
using chatbot_wpf.Models;
using chatbot_wpf.Services;

namespace chatbot_wpf
{
    public partial class MainWindow : Window
    {
        // Services
        private ChatbotService _chatbotService;
        private TaskService _taskService;
        private QuizService _quizService;
        private ActivityLogService _logService;
        private NLPService _nlpService;

        // Chat state
        private string _userName;
        private bool _isNameCollected = false;
        private int _conversationCount = 0;
        private string _favoriteTopic = "";
        private string _lastSentiment = "neutral";

        // Quiz state
        private List<RadioButton> _quizOptions;

        public MainWindow()
        {
            InitializeComponent();
            InitializeServices();
            AppendSystemMessage("Welcome to Cybersurfer!");
            AppendSystemMessage("Please enter your name to get started.");
        }

        private void InitializeServices()
        {
            _taskService = new TaskService();
            _quizService = new QuizService();
            _logService = new ActivityLogService();
            _nlpService = new NLPService();

            _logService.Log("Application Started", "Cybersurfer launched", "System");
        }

        // ============================================================
        // CHAT METHODS
        // ============================================================

        private void AppendSystemMessage(string message)
        {
            var paragraph = new Paragraph();
            paragraph.Inlines.Add(new Run(message));
            ChatDisplay.Document.Blocks.Add(paragraph);
            ChatScrollViewer.ScrollToBottom();
        }

        private void AppendUserMessage(string message)
        {
            var paragraph = new Paragraph();
            paragraph.Inlines.Add(new Run("You: " + message));
            ChatDisplay.Document.Blocks.Add(paragraph);
            ChatScrollViewer.ScrollToBottom();
            _logService.Log("User Message", message, "Chat");
        }

        private void AppendChatbotMessage(string message)
        {
            var paragraph = new Paragraph();
            paragraph.Inlines.Add(new Run("Chatbot: " + message));
            ChatDisplay.Document.Blocks.Add(paragraph);
            ChatScrollViewer.ScrollToBottom();
            _logService.Log("Chatbot Response", message.Length > 50 ? message.Substring(0, 50) + "..." : message, "Chat");
        }

        private void AppendMemoryMessage(string message)
        {
            var paragraph = new Paragraph();
            paragraph.Inlines.Add(new Run("Memory: " + message));
            ChatDisplay.Document.Blocks.Add(paragraph);
            ChatScrollViewer.ScrollToBottom();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await ProcessUserInput();
        }

        private async void InputTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                e.Handled = true;
                await ProcessUserInput();
            }
        }

        private async Task ProcessUserInput()
        {
            string userInput = InputTextBox.Text.Trim();
            InputTextBox.Clear();

            if (string.IsNullOrWhiteSpace(userInput))
                return;

            AppendUserMessage(userInput);

            // Exit
            if (userInput.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
                userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                AppendChatbotMessage("Goodbye! Stay safe online.");
                InputTextBox.IsEnabled = false;
                SendButton.IsEnabled = false;
                _logService.Log("Chat Ended", "User exited", "System");
                return;
            }

            // Name collection
            if (!_isNameCollected)
            {
                _userName = userInput;
                _isNameCollected = true;
                _chatbotService = new ChatbotService(_userName);
                _logService.Log("User Registered", $"Name: {_userName}", "System");
                AppendChatbotMessage($"Hello {_userName}! I'm your Cybersecurity Assistant.");
                AppendChatbotMessage("Ask me about passwords, phishing, safe browsing, scams, or privacy.");
                AppendChatbotMessage("You can also manage tasks, take a quiz, or check activity log.");
                return;
            }

            // ============================================================
            // NLP INTENT DETECTION (Part 3)
            // ============================================================
            string intent = _nlpService.DetectIntent(userInput);

            switch (intent)
            {
                case "add_task":
                    HandleAddTask(userInput);
                    return;

                case "view_tasks":
                    HandleViewTasks();
                    return;

                case "complete_task":
                    HandleCompleteTask(userInput);
                    return;

                case "delete_task":
                    HandleDeleteTask(userInput);
                    return;

                case "set_reminder":
                    HandleSetReminder(userInput);
                    return;

                case "start_quiz":
                    HandleStartQuizCommand();
                    return;

                case "view_log":
                    HandleViewLog();
                    return;

                case "help":
                    AppendChatbotMessage(_nlpService.GetHelpText());
                    _logService.Log("Help Requested", "User asked for help", "NLP");
                    return;
            }

            // ============================================================
            // MEMORY RECALL (TRIGGER PHRASES)
            // ============================================================
            if (userInput.ToLower().Contains("remember") ||
                userInput.ToLower().Contains("recall") ||
                userInput.ToLower().Contains("what do you know about me") ||
                userInput.ToLower().Contains("what do you remember") ||
                userInput.ToLower().Contains("tell me what you know"))
            {
                string memoryResponse = $"I remember you, {_userName}!\n";
                memoryResponse += $"You've had {_conversationCount} conversations with me.\n";

                if (!string.IsNullOrEmpty(_favoriteTopic))
                    memoryResponse += $"Your favorite topic is: {_favoriteTopic}\n";
                else
                    memoryResponse += "You haven't told me your favorite topic yet.\n";

                memoryResponse += $"Your last mood was: {_lastSentiment}";

                AppendChatbotMessage(memoryResponse);
                _logService.Log("Memory Recall", "User asked for memory", "Memory");
                return;
            }

            // ============================================================
            // NORMAL CHAT PROCESSING
            // ============================================================
            try
            {
                _conversationCount++;

                string response = _chatbotService.ProcessInput(userInput);

                // Store favorite topic
                string lowerInput = userInput.ToLower();
                if (lowerInput.Contains("password") ||
                    lowerInput.Contains("phishing") ||
                    lowerInput.Contains("scam") ||
                    lowerInput.Contains("privacy") ||
                    lowerInput.Contains("browsing") ||
                    lowerInput.Contains("malware") ||
                    lowerInput.Contains("ransomware") ||
                    lowerInput.Contains("two-factor") ||
                    lowerInput.Contains("two factor") ||
                    lowerInput.Contains("multifactor") ||
                    lowerInput.Contains("mfa") ||
                    lowerInput.Contains("backup") ||
                    lowerInput.Contains("breach") ||
                    lowerInput.Contains("device security") ||
                    lowerInput.Contains("social engineering"))
                {
                    if (lowerInput.Contains("password")) _favoriteTopic = "password";
                    else if (lowerInput.Contains("phishing")) _favoriteTopic = "phishing";
                    else if (lowerInput.Contains("scam")) _favoriteTopic = "scam";
                    else if (lowerInput.Contains("privacy")) _favoriteTopic = "privacy";
                    else if (lowerInput.Contains("browsing")) _favoriteTopic = "browsing";
                    else if (lowerInput.Contains("malware") || lowerInput.Contains("ransomware")) _favoriteTopic = "malware";
                    else if (lowerInput.Contains("two-factor") || lowerInput.Contains("two factor") || lowerInput.Contains("multifactor") || lowerInput.Contains("mfa")) _favoriteTopic = "multi-factor authentication";
                    else if (lowerInput.Contains("backup")) _favoriteTopic = "backups";
                    else if (lowerInput.Contains("breach")) _favoriteTopic = "data breaches";
                    else if (lowerInput.Contains("device security")) _favoriteTopic = "device security";
                    else if (lowerInput.Contains("social engineering")) _favoriteTopic = "social engineering";
                    _logService.Log("Favorite Topic", _favoriteTopic, "Memory");
                }

                // Store sentiment
                if (!string.IsNullOrEmpty(response))
                {
                    if (response.Contains("worry") || response.Contains("concern"))
                        _lastSentiment = "worried";
                    else if (response.Contains("curious") || response.Contains("explain"))
                        _lastSentiment = "curious";
                    else if (response.Contains("frustrat") || response.Contains("confus"))
                        _lastSentiment = "frustrated";
                    else
                        _lastSentiment = "neutral";
                }

                // Show memory recall on greeting
                if (userInput.ToLower().Contains("hello") ||
                    userInput.ToLower().Contains("hi") ||
                    userInput.ToLower().Contains("hey"))
                {
                    if (!string.IsNullOrEmpty(_favoriteTopic))
                    {
                        AppendMemoryMessage($"I remember you're interested in {_favoriteTopic}!");
                    }
                }

                AppendChatbotMessage(response);
                _logService.Log("Chat Response", response.Length > 50 ? response.Substring(0, 50) + "..." : response, "Chat");
            }
            catch (Exception ex)
            {
                AppendChatbotMessage("I encountered an error. Please try again.");
                _logService.Log("Error", ex.Message, "System");
            }
            finally
            {
                SendButton.Content = "Send  ›";
                SendButton.IsEnabled = true;
                InputTextBox.IsEnabled = true;
                InputTextBox.Focus();
            }
        }

        // ============================================================
        // TASK HANDLERS (Part 3)
        // ============================================================

        private void HandleAddTask(string userInput)
        {
            var (title, description, reminder) = _nlpService.ExtractTaskDetails(userInput);

            if (string.IsNullOrEmpty(title))
            {
                AppendChatbotMessage("I couldn't understand what task you want to add. Please try again.");
                return;
            }

            var task = _taskService.AddTask(title, description, reminder);
            AppendChatbotMessage($"Task added: '{task.Title}'");
            if (reminder.HasValue)
            {
                AppendChatbotMessage($"Reminder set for {reminder.Value.ToShortDateString()}");
                _logService.Log("Reminder Set", $"Task #{task.Id} on {reminder.Value.ToShortDateString()}", "Task");
            }
            _logService.Log("Task Added", $"Task #{task.Id}: {task.Title}", "Task");

            // Update task list if on tasks tab
            RefreshTaskList();
        }

        private void HandleViewTasks()
        {
            var tasks = _taskService.GetAllTasks();
            if (tasks.Count == 0)
            {
                AppendChatbotMessage("You have no tasks.");
                return;
            }

            string message = "Here are your tasks:\n";
            foreach (var task in tasks)
            {
                string status = task.IsCompleted ? "[✓]" : "[ ]";
                string reminder = task.ReminderDate.HasValue ? $" (Due: {task.ReminderDate.Value.ToShortDateString()})" : "";
                message += $"  {status} #{task.Id} {task.Title}{reminder}\n";
                if (!string.IsNullOrEmpty(task.Description))
                    message += $"     {task.Description}\n";
            }
            AppendChatbotMessage(message);
            _logService.Log("Tasks Viewed", $"{tasks.Count} tasks", "Task");
        }

        private void HandleCompleteTask(string userInput)
        {
            int id = _nlpService.ExtractTaskId(userInput);
            if (id <= 0)
            {
                AppendChatbotMessage("Which task do you want to complete? Please specify the task number (e.g., 'Complete task #1').");
                return;
            }

            if (_taskService.MarkCompleted(id))
            {
                AppendChatbotMessage($"Task #{id} marked as completed!");
                _logService.Log("Task Completed", $"Task #{id}", "Task");
                RefreshTaskList();
            }
            else
            {
                AppendChatbotMessage($"Task #{id} not found.");
            }
        }

        private void HandleDeleteTask(string userInput)
        {
            int id = _nlpService.ExtractTaskId(userInput);
            if (id <= 0)
            {
                AppendChatbotMessage("Which task do you want to delete? Please specify the task number (e.g., 'Delete task #1').");
                return;
            }

            if (_taskService.DeleteTask(id))
            {
                AppendChatbotMessage($"Task #{id} deleted.");
                _logService.Log("Task Deleted", $"Task #{id}", "Task");
                RefreshTaskList();
            }
            else
            {
                AppendChatbotMessage($"Task #{id} not found.");
            }
        }

        private void HandleSetReminder(string userInput)
        {
            var (title, description, reminder) = _nlpService.ExtractTaskDetails(userInput);

            if (string.IsNullOrEmpty(title))
            {
                AppendChatbotMessage("I couldn't understand what you want to be reminded about.");
                return;
            }

            if (!reminder.HasValue)
            {
                AppendChatbotMessage("When should I remind you? Please specify a time (e.g., 'tomorrow', 'in 3 days').");
                return;
            }

            var task = _taskService.AddTask(title, description, reminder);
            AppendChatbotMessage($"Reminder set for '{task.Title}' on {reminder.Value.ToShortDateString()}");
            _logService.Log("Reminder Set", $"'{task.Title}' on {reminder.Value.ToShortDateString()}", "Task");
            RefreshTaskList();
        }

        // ============================================================
        // QUIZ HANDLERS (Part 3)
        // ============================================================

        private void HandleStartQuizCommand()
        {
            StartQuizButton_Click(this, new RoutedEventArgs());
        }

        private void StartQuizButton_Click(object sender, RoutedEventArgs e)
        {
            _quizService.StartQuiz();
            _logService.Log("Quiz Started", "User began cybersecurity quiz", "Quiz");
            AppendChatbotMessage("Quiz started! Answer the questions below.");
            ShowQuizQuestion();
            UpdateQuizScore();
        }

        private void ShowQuizQuestion()
        {
            var question = _quizService.GetCurrentQuestion();
            if (question == null)
            {
                QuizCompleted();
                return;
            }

            QuestionText.Text = $"Q{_quizService.GetProgress() + 1}: {question.Question}";
            OptionsPanel.Children.Clear();

            _quizOptions = new List<RadioButton>();

            for (int i = 0; i < question.Options.Count; i++)
            {
                var radio = new RadioButton
                {
                    Content = $"{(char)('A' + i)}. {question.Options[i]}",
                    Margin = new Thickness(0, 5, 0, 5),
                    Tag = i
                };
                radio.Click += (s, args) => SubmitQuizAnswer((int)((RadioButton)s).Tag);
                OptionsPanel.Children.Add(radio);
                _quizOptions.Add(radio);
            }

            QuizFeedback.Text = "";
            QuizFeedback.Foreground = System.Windows.Media.Brushes.Black;
        }

        private void SubmitQuizAnswer(int selectedIndex)
        {
            if (_quizService.IsQuizComplete())
                return;

            bool isCorrect = _quizService.SubmitAnswer(selectedIndex, out bool correct, out string explanation);
            string optionText = (char)('A' + selectedIndex) + ". " + _quizService.GetCurrentQuestion()?.Options[selectedIndex - 1] ?? "";

            if (isCorrect)
            {
                QuizFeedback.Text = $"✓ Correct! {explanation}";
                QuizFeedback.Foreground = System.Windows.Media.Brushes.Green;
                _logService.Log("Quiz Answer", "Correct", "Quiz");
            }
            else
            {
                QuizFeedback.Text = $"✗ Incorrect. {explanation}";
                QuizFeedback.Foreground = System.Windows.Media.Brushes.Red;
                _logService.Log("Quiz Answer", "Incorrect", "Quiz");
            }

            // Disable options
            foreach (var radio in _quizOptions)
            {
                radio.IsEnabled = false;
            }

            // Show next question after delay
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                ShowQuizQuestion();
                UpdateQuizScore();
                if (_quizService.IsQuizComplete())
                {
                    QuizCompleted();
                }
            };
            timer.Start();
        }

        private void UpdateQuizScore()
        {
            QuizScoreText.Text = $"Score: {_quizService.GetScore()}/{_quizService.GetProgress()}";
        }

        private void QuizCompleted()
        {
            var summary = _quizService.GetQuizSummary();
            QuizFeedback.Text = summary;
            QuizFeedback.Foreground = System.Windows.Media.Brushes.Blue;
            QuestionText.Text = "Quiz Complete!";
            OptionsPanel.Children.Clear();
            _logService.Log("Quiz Completed", $"Score: {_quizService.GetScore()}/{_quizService.GetTotalQuestions()}", "Quiz");
            AppendChatbotMessage(summary);
            _quizService.ResetQuiz();
        }

        // ============================================================
        // LOG HANDLERS (Part 3)
        // ============================================================

        private void HandleViewLog()
        {
            string logSummary = _logService.GetLogSummary(10);
            AppendChatbotMessage(logSummary);
            RefreshLogList();
        }

        private void RefreshLogButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshLogList();
        }

        private void RefreshLogList()
        {
            LogListBox.Items.Clear();
            var entries = _logService.GetRecentEntries(20);
            foreach (var entry in entries)
            {
                LogListBox.Items.Add(new DisplayItem { DisplayText = entry.ToString() });
            }
        }

        private void ClearLogButton_Click(object sender, RoutedEventArgs e)
        {
            _logService.Clear();
            RefreshLogList();
            AppendSystemMessage("Activity log cleared.");
        }

        // ============================================================
        // TASK UI HELPERS
        // ============================================================

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TaskTitleBox.Text.Trim();
            string description = TaskDescriptionBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                AppendSystemMessage("Please enter a task title.");
                return;
            }

            var task = _taskService.AddTask(title, description);
            AppendSystemMessage($"Task added: '{task.Title}'");
            _logService.Log("Task Added (UI)", $"Task #{task.Id}: {task.Title}", "Task");
            RefreshTaskList();
            TaskTitleBox.Clear();
            TaskDescriptionBox.Clear();
        }

        private void RefreshTaskList()
        {
            TaskListBox.Items.Clear();
            var tasks = _taskService.GetAllTasks();
            foreach (var task in tasks)
            {
                string status = task.IsCompleted ? "[✓]" : "[ ]";
                string reminder = task.ReminderDate.HasValue ? $" (Due: {task.ReminderDate.Value.ToShortDateString()})" : "";
                string display = $"#{task.Id} {status} {task.Title}{reminder}";
                TaskListBox.Items.Add(new DisplayItem { DisplayText = display, TaskId = task.Id });
            }
        }

        private void CompleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem is DisplayItem item)
            {
                if (_taskService.MarkCompleted(item.TaskId))
                {
                    AppendSystemMessage($"Task #{item.TaskId} completed!");
                    _logService.Log("Task Completed (UI)", $"Task #{item.TaskId}", "Task");
                    RefreshTaskList();
                }
            }
            else
            {
                AppendSystemMessage("Please select a task.");
            }
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem is DisplayItem item)
            {
                if (_taskService.DeleteTask(item.TaskId))
                {
                    AppendSystemMessage($"Task #{item.TaskId} deleted.");
                    _logService.Log("Task Deleted (UI)", $"Task #{item.TaskId}", "Task");
                    RefreshTaskList();
                }
            }
            else
            {
                AppendSystemMessage("Please select a task.");
            }
        }

        // ============================================================
        // HELPER CLASS
        // ============================================================

        private class DisplayItem
        {
            public string DisplayText { get; set; }
            public int TaskId { get; set; }
        }
    }
}