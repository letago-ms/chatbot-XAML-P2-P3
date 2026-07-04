using chatbot_wpf.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace chatbot_wpf.Services
{
    public class KeywordRecognizer
    {
        private Dictionary<string, Intent> _keywordMap;

        public KeywordRecognizer()
        {
            InitializeKeywords();
        }

        private void InitializeKeywords()
        {
            _keywordMap = new Dictionary<string, Intent>
            {
                // Cybersecurity keywords (Part 2)
                { "password", Intent.PasswordTip },
                { "passwords", Intent.PasswordTip },
                { "scam", Intent.ScamTip },
                { "scams", Intent.ScamTip },
                { "privacy", Intent.PrivacyTip },
                { "private", Intent.PrivacyTip },
                { "phishing", Intent.PhishingTip },
                { "browsing", Intent.SafeBrowsingTip },
                { "browser", Intent.SafeBrowsingTip },
                { "https", Intent.SafeBrowsingTip },
                
                // General (existing)
                { "hello", Intent.Greeting },
                { "hi", Intent.Greeting },
                { "hey", Intent.Greeting },
                { "how are you", Intent.HowAreYou },
                { "purpose", Intent.Purpose },
                { "what do you do", Intent.Purpose },
                { "what can i ask", Intent.Capabilities },
                { "help", Intent.Capabilities }
            };
        }

        public Intent Recognize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return Intent.Empty;

            string lowerInput = input.ToLower().Trim();

            foreach (var keyword in _keywordMap)
            {
                if (lowerInput.Contains(keyword.Key))
                {
                    return keyword.Value;
                }
            }

            return Intent.Unknown;
        }

        public List<string> ExtractKeywords(string input)
        {
            List<string> found = new List<string>();
            string lowerInput = input.ToLower().Trim();

            foreach (var keyword in _keywordMap.Keys)
            {
                if (lowerInput.Contains(keyword))
                {
                    found.Add(keyword);
                }
            }

            return found;
        }

        public bool ContainsCybersecurityTopic(string input)
        {
            string[] topics = { "password", "scam", "privacy", "phishing", "browsing", "https" };
            string lowerInput = input.ToLower().Trim();

            return topics.Any(t => lowerInput.Contains(t));
        }
    }
}