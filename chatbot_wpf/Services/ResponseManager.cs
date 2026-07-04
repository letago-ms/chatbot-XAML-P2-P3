using System;
using System.Collections.Generic;

namespace chatbot_wpf.Services
{
    public class ResponseManager
    {
        private Random _random;
        private Dictionary<string, List<string>> _responsePools;

        public ResponseManager()
        {
            _random = new Random();
            _responsePools = new Dictionary<string, List<string>>
            {
                { "phishing", new List<string> {
                    "Never click on links in unsolicited emails.",
                    "Scammers create urgency. Always verify independently.",
                    "Check the sender's email address carefully.",
                    "Legitimate companies never ask for your password via email.",
                    "Report suspicious emails to your IT department."
                }},
                { "password", new List<string> {
                    "Use a unique password for every account.",
                    "A strong password should be at least 12 characters long.",
                    "Consider using a password manager.",
                    "Enable two-factor authentication whenever possible.",
                    "Avoid using personal information in your passwords."
                }},
                { "browsing", new List<string> {
                    "Look for 'https://' and the padlock icon.",
                    "Avoid using public Wi-Fi for sensitive activities.",
                    "Keep your browser updated.",
                    "Clear your browsing history regularly.",
                    "Be cautious of pop-ups claiming your computer is infected."
                }},
                { "scam", new List<string> {
                    "Scammers often impersonate trusted organisations.",
                    "Never share your one-time PIN with anyone.",
                    "Scammers use fear and urgency to pressure you.",
                    "If it sounds too good to be true, it probably is a scam.",
                    "Hang up and call back using the official number."
                }},
                { "privacy", new List<string> {
                    "Review your privacy settings on social media.",
                    "Be careful what you share online.",
                    "Use a VPN to protect your privacy.",
                    "Check which apps have access to your data.",
                    "Use privacy-focused browsers like Firefox."
                }}
            };
        }

        public string GetRandomResponse(string topic)
        {
            if (_responsePools.ContainsKey(topic) && _responsePools[topic].Count > 0)
            {
                int index = _random.Next(_responsePools[topic].Count);
                return _responsePools[topic][index];
            }
            return null;
        }
    }
}