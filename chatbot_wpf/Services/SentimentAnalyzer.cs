using System;
using System.Collections.Generic;
using System.Text;

namespace chatbot_wpf.Services
{
        public class SentimentAnalyzer
        {
            private Dictionary<string, string> _sentimentKeywords;

            public SentimentAnalyzer()
            {
                InitializeSentimentKeywords();
            }

            private void InitializeSentimentKeywords()
            {
                _sentimentKeywords = new Dictionary<string, string>
            {
                // Worried/anxious
                { "worried", "worried" },
                { "anxious", "worried" },
                { "nervous", "worried" },
                { "scared", "worried" },
                { "fear", "worried" },
                { "unsafe", "worried" },
                { "hack", "worried" },
                { "hacked", "worried" },
                { "breach", "worried" },
                { "stolen", "worried" },
                
                // Curious/learning
                { "curious", "curious" },
                { "interesting", "curious" },
                { "learn", "curious" },
                { "tell me", "curious" },
                { "explain", "curious" },
                { "how", "curious" },
                { "what", "curious" },
                { "why", "curious" },
                { "teach", "curious" },
                { "understand", "curious" },
                
                // Frustrated/angry
                { "frustrated", "frustrated" },
                { "annoying", "frustrated" },
                { "difficult", "frustrated" },
                { "complicated", "frustrated" },
                { "confused", "frustrated" },
                { "hate", "frustrated" },
                { "terrible", "frustrated" },
                { "useless", "frustrated" },
                { "waste", "frustrated" },
                { "stupid", "frustrated" },
                
                // Grateful/positive
                { "thanks", "grateful" },
                { "thank you", "grateful" },
                { "helpful", "grateful" },
                { "great", "grateful" },
                { "good", "grateful" },
                { "awesome", "grateful" },
                { "love", "grateful" },
                { "appreciate", "grateful" }
            };
            }

            public string DetectSentiment(string input)
            {
                if (string.IsNullOrWhiteSpace(input))
                    return "neutral";

                string lowerInput = input.ToLower().Trim();

                // Count sentiment matches
                int worriedScore = 0;
                int curiousScore = 0;
                int frustratedScore = 0;
                int gratefulScore = 0;

                foreach (var keyword in _sentimentKeywords)
                {
                    if (lowerInput.Contains(keyword.Key))
                    {
                        switch (keyword.Value)
                        {
                            case "worried": worriedScore++; break;
                            case "curious": curiousScore++; break;
                            case "frustrated": frustratedScore++; break;
                            case "grateful": gratefulScore++; break;
                        }
                    }
                }

                // Determine dominant sentiment
                if (worriedScore > 0 && worriedScore >= curiousScore && worriedScore >= frustratedScore && worriedScore >= gratefulScore)
                    return "worried";
                if (curiousScore > 0 && curiousScore >= worriedScore && curiousScore >= frustratedScore && curiousScore >= gratefulScore)
                    return "curious";
                if (frustratedScore > 0 && frustratedScore >= worriedScore && frustratedScore >= curiousScore && frustratedScore >= gratefulScore)
                    return "frustrated";
                if (gratefulScore > 0)
                    return "grateful";

                return "neutral";
            }

            public string GetSentimentResponse(string sentiment, string userName)
            {
                switch (sentiment)
                {
                    case "worried":
                        return $"I understand it can be worrying, {userName}. Let me share some practical tips to help you feel more secure online.";

                    case "curious":
                        return $"Great question, {userName}! I'm glad you're curious about cybersecurity. Let me explain it clearly.";

                    case "frustrated":
                        return $"I understand this can be frustrating, {userName}. Let's break it down step by step so it's easier to follow.";

                    case "grateful":
                        return $"You're welcome, {userName}! I'm glad I could help. Stay safe out there!";

                    default:
                        return null;
                }
            }
        }
    }
