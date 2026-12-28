using chatbot_wpf.Models;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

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
                { "multi-factor", Intent.MultifactorTip },
                { "multifactor", Intent.MultifactorTip },
                { "two-factor", Intent.MultifactorTip },
                { "two factor", Intent.MultifactorTip },
                { "2fa", Intent.MultifactorTip },
                { "mfa", Intent.MultifactorTip },
                { "authentication app", Intent.MultifactorTip },
                { "malware", Intent.MalwareTip },
                { "virus", Intent.MalwareTip },
                { "ransomware", Intent.MalwareTip },
                { "device security", Intent.DeviceSecurityTip },
                { "phone security", Intent.DeviceSecurityTip },
                { "laptop security", Intent.DeviceSecurityTip },
                { "data breach", Intent.BreachTip },
                { "breached", Intent.BreachTip },
                { "social engineering", Intent.SocialEngineeringTip },
                { "impersonation", Intent.SocialEngineeringTip },
                { "backup", Intent.BackupTip },
                { "backups", Intent.BackupTip },
                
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
                if (ContainsKeyword(lowerInput, keyword.Key))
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
                if (ContainsKeyword(lowerInput, keyword))
                {
                    found.Add(keyword);
                }
            }

            return found;
        }

        public bool ContainsCybersecurityTopic(string input)
        {
            string[] topics = { "password", "scam", "privacy", "phishing", "browsing", "https",
                                "malware", "virus", "ransomware", "multifactor", "two-factor",
                                "backup", "breach", "device security", "social engineering" };
            string lowerInput = input.ToLower().Trim();

            return topics.Any(t => ContainsKeyword(lowerInput, t));
        }

        private bool ContainsKeyword(string input, string keyword)
        {
            return Regex.IsMatch(input, $@"(?<!\w){Regex.Escape(keyword)}(?!\w)");
        }
    }
}