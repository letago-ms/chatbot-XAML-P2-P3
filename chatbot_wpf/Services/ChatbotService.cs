using System;
using System.Collections.Generic;
using chatbot_wpf.Models;

namespace chatbot_wpf.Services
{
    public class ChatbotService
    {
        private readonly string _userName;
        private KeywordRecognizer _keywordRecognizer;
        private SentimentAnalyzer _sentimentAnalyzer;
        private ResponseManager _responseManager;

        private string _currentTopic;
        private bool _waitingForFollowUp;

        public ChatbotService(string userName)
        {
            _userName = userName;
            _keywordRecognizer = new KeywordRecognizer();
            _sentimentAnalyzer = new SentimentAnalyzer();
            _responseManager = new ResponseManager();
            _currentTopic = "";
            _waitingForFollowUp = false;
        }

        public string ProcessInput(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return "I didn't catch that. Could you type something?";

            if (userInput.Length < 2)
                return "I didn't quite understand that. Could you rephrase?";

            if (userInput.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
                userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
                return "Goodbye! Stay safe online.";

            string sentiment = _sentimentAnalyzer.DetectSentiment(userInput);

            if (_waitingForFollowUp && IsFollowUpRequest(userInput))
            {
                _waitingForFollowUp = false;
                return GetResponseForTopic(_currentTopic);
            }
            _waitingForFollowUp = false;

            string baseResponse = GetResponse(userInput);

            Intent intent = _keywordRecognizer.Recognize(userInput);
            if (intent == Intent.PasswordTip || intent == Intent.PhishingTip ||
                intent == Intent.ScamTip || intent == Intent.PrivacyTip ||
                intent == Intent.SafeBrowsingTip || intent == Intent.MultifactorTip ||
                intent == Intent.MalwareTip || intent == Intent.DeviceSecurityTip ||
                intent == Intent.BreachTip || intent == Intent.SocialEngineeringTip ||
                intent == Intent.BackupTip)
            {
                string randomResponse = GetRandomResponseForIntent(intent);
                if (randomResponse != null)
                    baseResponse = randomResponse;

                _currentTopic = GetTopicFromIntent(intent);
                _waitingForFollowUp = true;
            }

            string sentimentResponse = _sentimentAnalyzer.GetSentimentResponse(sentiment, _userName);
            if (sentimentResponse != null)
            {
                baseResponse = sentimentResponse + " " + baseResponse;
            }

            return baseResponse;
        }

        private string GetResponse(string userInput)
        {
            string lowerInput = userInput.ToLower();

            if (lowerInput.Contains("how are you"))
                return "I'm functioning perfectly! How can I help you?";
            if (lowerInput.Contains("hello") || lowerInput.Contains("hi") || lowerInput.Contains("hey"))
                return "Hello " + _userName + "! What would you like to know?";
            if (lowerInput.Contains("purpose") || lowerInput.Contains("what do you do"))
                return "My purpose is to educate you about cybersecurity.";
            if (lowerInput.Contains("what can i ask") || lowerInput.Contains("help"))
                return "Ask me about passwords, phishing, safe browsing, scams, or privacy.";

            return "I didn't understand. Can you rephrase?";
        }

        private string GetRandomResponseForIntent(Intent intent)
        {
            switch (intent)
            {
                case Intent.PasswordTip: return _responseManager.GetRandomResponse("password");
                case Intent.PhishingTip: return _responseManager.GetRandomResponse("phishing");
                case Intent.ScamTip: return _responseManager.GetRandomResponse("scam");
                case Intent.PrivacyTip: return _responseManager.GetRandomResponse("privacy");
                case Intent.SafeBrowsingTip: return _responseManager.GetRandomResponse("browsing");
                case Intent.MultifactorTip: return _responseManager.GetRandomResponse("multifactor");
                case Intent.MalwareTip: return _responseManager.GetRandomResponse("malware");
                case Intent.DeviceSecurityTip: return _responseManager.GetRandomResponse("device");
                case Intent.BreachTip: return _responseManager.GetRandomResponse("breach");
                case Intent.SocialEngineeringTip: return _responseManager.GetRandomResponse("socialengineering");
                case Intent.BackupTip: return _responseManager.GetRandomResponse("backup");
                default: return null;
            }
        }

        private string GetResponseForTopic(string topic)
        {
            return _responseManager.GetRandomResponse(topic) ?? "Tell me more about what you want to know.";
        }

        private string GetTopicFromIntent(Intent intent)
        {
            switch (intent)
            {
                case Intent.PasswordTip: return "password";
                case Intent.PhishingTip: return "phishing";
                case Intent.ScamTip: return "scam";
                case Intent.PrivacyTip: return "privacy";
                case Intent.SafeBrowsingTip: return "browsing";
                case Intent.MultifactorTip: return "multifactor";
                case Intent.MalwareTip: return "malware";
                case Intent.DeviceSecurityTip: return "device";
                case Intent.BreachTip: return "breach";
                case Intent.SocialEngineeringTip: return "socialengineering";
                case Intent.BackupTip: return "backup";
                default: return "";
            }
        }

        private bool IsFollowUpRequest(string input)
        {
            string lower = input.ToLower().Trim();
            string[] phrases = { "tell me more", "more", "continue", "elaborate",
                                 "explain more", "go on", "what else", "keep going" };
            foreach (string phrase in phrases)
                if (lower.Contains(phrase)) return true;
            return false;
        }
    }
}