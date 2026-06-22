using System;
using System.Collections.Generic;

namespace CybersecurityChatbot.GUI
{
    public class Question
    {
        public string Text { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new List<string>();
        public int CorrectOptionIndex { get; set; } // -1 for True/False
        public bool? CorrectBool { get; set; } // For True/False
        public string Explanation { get; set; } = string.Empty;
        public bool IsTrueFalse => Options.Count == 0;
    }

    public class QuizEngine
    {
        private readonly List<Question> _questions;
        private int _currentIndex = -1;
        private int _score = 0;

        public QuizEngine()
        {
            _questions = new List<Question>
            {
                new Question { 
                    Text = "What is the most secure way to handle a suspicious email asking for your password?", 
                    Options = new List<string> { "Reply with your password", "Delete the email", "Report the email as phishing", "Ignore it" },
                    CorrectOptionIndex = 2,
                    Explanation = "Reporting phishing helps your email provider block similar attacks for everyone."
                },
                new Question { 
                    Text = "True or False: Using the same password for multiple accounts is safe as long as it's complex.", 
                    CorrectBool = false,
                    Explanation = "Password reuse is a major risk. If one site is breached, all your accounts are vulnerable."
                },
                new Question { 
                    Text = "What does '2FA' stand for?", 
                    Options = new List<string> { "Two-Factor Authentication", "Two-File Access", "Total Firewall Activation", "Timed File Archive" },
                    CorrectOptionIndex = 0,
                    Explanation = "2FA adds a second layer of security beyond just a password."
                },
                new Question { 
                    Text = "Which of these is a sign of a phishing website?", 
                    Options = new List<string> { "HTTP instead of HTTPS", "Misspelled domain name", "Urgent pop-ups", "All of the above" },
                    CorrectOptionIndex = 3,
                    Explanation = "Scammers use many tricks to make fake sites look real or pressure you into acting fast."
                },
                new Question { 
                    Text = "True or False: Public Wi-Fi is generally safe for online banking.", 
                    CorrectBool = false,
                    Explanation = "Public Wi-Fi can be intercepted. Use a VPN or your mobile data for sensitive transactions."
                },
                new Question { 
                    Text = "What is 'Social Engineering'?", 
                    Options = new List<string> { "Designing social media apps", "Manipulating people into giving up secrets", "Building public infrastructure", "Studying group behavior" },
                    CorrectOptionIndex = 1,
                    Explanation = "Social engineering targets the 'human element' rather than technical vulnerabilities."
                },
                new Question { 
                    Text = "What should you do if you think your computer is infected with malware?", 
                    Options = new List<string> { "Restart it repeatedly", "Disconnect from the internet and run a scan", "Wait for it to fix itself", "Install more browser extensions" },
                    CorrectOptionIndex = 1,
                    Explanation = "Disconnecting prevents the malware from communicating with its controllers while you clean it."
                },
                new Question { 
                    Text = "True or False: A 'Passphrase' is usually stronger than a single complex password.", 
                    CorrectBool = true,
                    Explanation = "Passphrases are longer and harder for computers to crack but easier for humans to remember."
                },
                new Question { 
                    Text = "What is the purpose of an 'Incognito' or 'Private' browsing window?", 
                    Options = new List<string> { "Make you invisible to your ISP", "Prevent the browser from saving history/cookies", "Protect you from all viruses", "Hide your IP address" },
                    CorrectOptionIndex = 1,
                    Explanation = "Incognito only prevents local history storage; it doesn't make you anonymous online."
                },
                new Question { 
                    Text = "Which of the following is the strongest password?", 
                    Options = new List<string> { "Password123!", "Admin123", "BlueSky!Running#42", "12345678" },
                    CorrectOptionIndex = 2,
                    Explanation = "Length and randomness are key to a strong password."
                },
                new Question { 
                    Text = "True or False: Legitimate companies will often ask for your password over the phone.", 
                    CorrectBool = false,
                    Explanation = "No reputable company will ever ask for your password. This is a common scam tactic."
                }
            };
        }

        public void Start()
        {
            _currentIndex = 0;
            _score = 0;
        }

        public bool IsInProgress => _currentIndex >= 0 && _currentIndex < _questions.Count;

        public Question? GetCurrentQuestion() => IsInProgress ? _questions[_currentIndex] : null;

        public string ProcessAnswer(string answer)
        {
            if (!IsInProgress) return "No quiz in progress.";

            var q = _questions[_currentIndex];
            bool correct = false;

            if (q.IsTrueFalse)
            {
                bool userBool = answer.ToLower().Contains("true");
                correct = (userBool == q.CorrectBool);
            }
            else
            {
                // Simple index or text matching
                if (int.TryParse(answer, out int choice) && choice >= 1 && choice <= q.Options.Count)
                {
                    correct = (choice - 1 == q.CorrectOptionIndex);
                }
                else
                {
                    // Try matching the text of the option
                    for (int i = 0; i < q.Options.Count; i++)
                    {
                        if (answer.ToLower().Contains(q.Options[i].ToLower()))
                        {
                            correct = (i == q.CorrectOptionIndex);
                            break;
                        }
                    }
                }
            }

            if (correct) _score++;
            string feedback = correct ? "✅ Correct! " : "❌ Wrong. ";
            feedback += q.Explanation;

            _currentIndex++;
            return feedback;
        }

        public string GetFinalScore()
        {
            string feedback = _score > 8 ? "Great job! You're a cybersecurity pro!" : "Keep learning to stay safe online!";
            return $"Quiz complete! Your score: {_score}/{_questions.Count}. {feedback}";
        }
    }
}
