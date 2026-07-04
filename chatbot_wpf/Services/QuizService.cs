using System;
using System.Collections.Generic;
using System.Linq;
using chatbot_wpf.Models;

namespace chatbot_wpf.Services
{
    public class QuizService
    {
        private List<QuizQuestion> _questions;
        private int _currentQuestionIndex;
        private int _score;
        private bool _isQuizActive;

        public QuizService()
        {
            _questions = new List<QuizQuestion>();
            _currentQuestionIndex = 0;
            _score = 0;
            _isQuizActive = false;
            InitializeQuestions();
        }

        private void InitializeQuestions()
        {
            _questions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Id = 1,
                    Question = "What is the most common type of cyber attack?",
                    Options = new List<string> { "Phishing", "Ransomware", "DDoS", "SQL Injection" },
                    CorrectAnswerIndex = 0,
                    Explanation = "Phishing is the most common type of cyber attack, accounting for over 80% of reported security incidents.",
                    Category = "General"
                },
                new QuizQuestion
                {
                    Id = 2,
                    Question = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "Reply with your password", "Delete the email", "Report it as phishing", "Forward it to a friend" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Never share your password. Report phishing emails to your IT department or the legitimate company.",
                    Category = "Phishing"
                },
                new QuizQuestion
                {
                    Id = 3,
                    Question = "A strong password should be at least how many characters long?",
                    Options = new List<string> { "6", "8", "12", "20" },
                    CorrectAnswerIndex = 2,
                    Explanation = "A strong password should be at least 12 characters long with a mix of uppercase, lowercase, numbers, and symbols.",
                    Category = "Password"
                },
                new QuizQuestion
                {
                    Id = 4,
                    Question = "What does HTTPS stand for?",
                    Options = new List<string> { "Hyper Text Protocol Secure", "High Transfer Protocol System", "Hyper Text Transfer Protocol Secure", "High Tech Security Protocol" },
                    CorrectAnswerIndex = 2,
                    Explanation = "HTTPS stands for Hyper Text Transfer Protocol Secure, which encrypts data between your browser and the website.",
                    Category = "Browsing"
                },
                new QuizQuestion
                {
                    Id = 5,
                    Question = "What is Two-Factor Authentication (2FA)?",
                    Options = new List<string> { "A second password", "An additional verification step", "A VPN service", "A security question" },
                    CorrectAnswerIndex = 1,
                    Explanation = "2FA adds an extra layer of security by requiring a second verification step, like a code from an authenticator app.",
                    Category = "Password"
                },
                new QuizQuestion
                {
                    Id = 6,
                    Question = "What should you look for to confirm a website is secure?",
                    Options = new List<string> { "A padlock icon in the address bar", "A green background", "The word 'Secure' in the title", "An advertisement" },
                    CorrectAnswerIndex = 0,
                    Explanation = "Look for the padlock icon and 'https://' in the address bar to confirm the connection is encrypted.",
                    Category = "Browsing"
                },
                new QuizQuestion
                {
                    Id = 7,
                    Question = "What is social engineering?",
                    Options = new List<string> { "A type of software", "Manipulating people to give up information", "A hacking tool", "A firewall" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Social engineering is the psychological manipulation of people to divulge confidential information.",
                    Category = "General"
                },
                new QuizQuestion
                {
                    Id = 8,
                    Question = "Is using public Wi-Fi safe for online banking?",
                    Options = new List<string> { "Yes, always", "No, use a VPN", "Only if you have antivirus", "Yes, but only in a cafe" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Avoid public Wi-Fi for sensitive activities. Use a VPN or your mobile data for secure connections.",
                    Category = "Browsing"
                },
                new QuizQuestion
                {
                    Id = 9,
                    Question = "What should you do if you think your account has been hacked?",
                    Options = new List<string> { "Ignore it", "Change your password immediately", "Wait for an email", "Tell a friend" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Change your password immediately, enable 2FA, and contact the platform's support team.",
                    Category = "General"
                },
                new QuizQuestion
                {
                    Id = 10,
                    Question = "What is ransomware?",
                    Options = new List<string> { "A type of phishing email", "Malware that encrypts your files and demands payment", "A password manager", "An antivirus program" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Ransomware is malicious software that encrypts your files and demands payment to unlock them.",
                    Category = "General"
                }
            };
        }

        public void StartQuiz()
        {
            _currentQuestionIndex = 0;
            _score = 0;
            _isQuizActive = true;
            // Shuffle questions for variety
            _questions = _questions.OrderBy(q => Guid.NewGuid()).ToList();
        }

        public QuizQuestion GetCurrentQuestion()
        {
            if (!_isQuizActive || _currentQuestionIndex >= _questions.Count)
                return null;
            return _questions[_currentQuestionIndex];
        }

        public bool SubmitAnswer(int selectedIndex, out bool isCorrect, out string explanation)
        {
            var question = GetCurrentQuestion();
            if (question == null)
            {
                isCorrect = false;
                explanation = "";
                return false;
            }

            isCorrect = question.IsCorrect(selectedIndex);
            explanation = question.Explanation;

            if (isCorrect)
                _score++;

            _currentQuestionIndex++;
            return true;
        }

        public bool IsQuizComplete()
        {
            return _currentQuestionIndex >= _questions.Count;
        }

        public int GetScore()
        {
            return _score;
        }

        public int GetTotalQuestions()
        {
            return _questions.Count;
        }

        public int GetProgress()
        {
            return _currentQuestionIndex;
        }

        public string GetQuizSummary()
        {
            int total = GetTotalQuestions();
            int answered = GetProgress();
            int score = GetScore();
            int remaining = total - answered;
            double percentage = total > 0 ? (double)score / total * 100 : 0;

            string feedback;
            if (percentage >= 80)
                feedback = "Excellent! You're a cybersecurity pro!";
            else if (percentage >= 60)
                feedback = "Good job! Keep learning to stay safe online.";
            else if (percentage >= 40)
                feedback = "Not bad! Review the topics you got wrong.";
            else
                feedback = "Keep studying! Cybersecurity is important for everyone.";

            return $"Questions answered: {answered}/{total}\nScore: {score}/{total} ({percentage:F0}%)\n{feedback}";
        }

        public void ResetQuiz()
        {
            _isQuizActive = false;
            _currentQuestionIndex = 0;
            _score = 0;
            // Reshuffle for next time
            _questions = _questions.OrderBy(q => Guid.NewGuid()).ToList();
        }

        public bool IsQuizActive()
        {
            return _isQuizActive;
        }
    }
}