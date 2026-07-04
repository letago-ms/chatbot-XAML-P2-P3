using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using chatbot_wpf.Services;

namespace chatbot_wpf
{
    public partial class MainWindow : Window
    {
        private ChatbotService _chatbotService;
        private string _userName;
        private bool _isNameCollected = false;
        private int _conversationCount = 0;
        private string _favoriteTopic = "";
        private string _lastSentiment = "neutral";

        public MainWindow()
        {
            InitializeComponent();
            AppendSystemMessage("Please enter your name:");
        }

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
        }

        private void AppendChatbotMessage(string message)
        {
            var paragraph = new Paragraph();
            paragraph.Inlines.Add(new Run("Chatbot: " + message));
            ChatDisplay.Document.Blocks.Add(paragraph);
            ChatScrollViewer.ScrollToBottom();
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessUserInput();
        }

        private void InputTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                ProcessUserInput();
            }
        }

        private void ProcessUserInput()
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
                return;
            }

            // Name collection
            if (!_isNameCollected)
            {
                _userName = userInput;
                _isNameCollected = true;
                _chatbotService = new ChatbotService(_userName);
                AppendChatbotMessage($"Hello {_userName}! I'm your Cybersecurity Assistant.");
                AppendChatbotMessage("Ask me about passwords, phishing, safe browsing, scams, or privacy.");
                return;
            }

            
            // MEMORY RECALL (TRIGGER PHRASES ONLY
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
                return;
            }

            // NORMAL CHAT PROCESSING
            try
            {
                _conversationCount++;

                string response = _chatbotService.ProcessInput(userInput);

                // Check if user mentioned a topic (store as favorite)
                string lowerInput = userInput.ToLower();
                if (lowerInput.Contains("password") ||
                    lowerInput.Contains("phishing") ||
                    lowerInput.Contains("scam") ||
                    lowerInput.Contains("privacy") ||
                    lowerInput.Contains("browsing"))
                {
                    if (lowerInput.Contains("password")) _favoriteTopic = "password";
                    else if (lowerInput.Contains("phishing")) _favoriteTopic = "phishing";
                    else if (lowerInput.Contains("scam")) _favoriteTopic = "scam";
                    else if (lowerInput.Contains("privacy")) _favoriteTopic = "privacy";
                    else if (lowerInput.Contains("browsing")) _favoriteTopic = "browsing";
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
                        AppendChatbotMessage($"I remember you're interested in {_favoriteTopic}!");
                    }
                }

                AppendChatbotMessage(response);
            }
            catch (Exception)
            {
                AppendChatbotMessage("I encountered an error. Please try again.");
            }
        }
    }
}