using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbot.GUI
{
    public class ChatBot
    {
        private readonly ResponseEngine _responseEngine;
        private readonly SentimentDetector _sentimentDetector;
        private readonly MemoryStore _memory;
        private readonly DatabaseManager _db;
        private readonly ActivityLogger _logger;
        private readonly QuizEngine _quiz;
        private readonly IntentParser _intentParser;

        public event Action<string>? ResponseGenerated;
        public string UserName => _memory.Get("name") ?? "User";
        public bool IsNameSet => _memory.Has("name");

        private bool _awaitingTaskDesc = false;
        private string _pendingTaskTitle = "";

        public ChatBot()
        {
            _responseEngine = new ResponseEngine();
            _sentimentDetector = new SentimentDetector();
            _memory = new MemoryStore();
            _db = new DatabaseManager();
            _logger = new ActivityLogger();
            _quiz = new QuizEngine();
            _intentParser = new IntentParser();
        }

        public void ProcessInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                Respond("Please type a message.");
                return;
            }

            if (!IsNameSet)
            {
                _memory.Set("name", input.Trim());
                _logger.Log($"User set name to {UserName}");
                Respond($"Nice to meet you, {UserName}! I'm CyberBot — your cybersecurity assistant. I can now manage tasks, run quizzes, and keep an activity log. Type 'help' to see what's new!");
                return;
            }

            // Quiz mode takes priority
            if (_quiz.IsInProgress)
            {
                string feedback = _quiz.ProcessAnswer(input);
                Respond(feedback);
                _logger.Log("User answered quiz question.");

                if (_quiz.IsInProgress)
                {
                    var nextQ = _quiz.GetCurrentQuestion();
                    Respond(FormatQuestion(nextQ!));
                }
                else
                {
                    Respond(_quiz.GetFinalScore());
                    _logger.Log("User completed quiz.");
                }
                return;
            }

            // Task Description state
            if (_awaitingTaskDesc)
            {
                _db.AddTask(_pendingTaskTitle, input, null);
                _logger.Log($"Added task: {_pendingTaskTitle}");
                Respond($"Task added: '{_pendingTaskTitle}' with description: '{input}'.");
                _awaitingTaskDesc = false;
                return;
            }

            // NLP Intent Parsing
            var (intent, entities) = _intentParser.Parse(input);

            switch (intent)
            {
                case Intent.Greeting:
                    Respond($"Hello {UserName}! How can I help you today?");
                    break;

                case Intent.AddTask:
                    if (entities.ContainsKey("title"))
                    {
                        _pendingTaskTitle = entities["title"];
                        _awaitingTaskDesc = true;
                        Respond($"Adding task: '{_pendingTaskTitle}'. Please provide a short description or reminder note.");
                    }
                    else
                    {
                        Respond("What task would you like to add?");
                    }
                    break;

                case Intent.ShowTasks:
                    var tasks = _db.GetTasks();
                    if (tasks.Count == 0)
                    {
                        Respond("You have no tasks yet.");
                    }
                    else
                    {
                        string list = "Your Cybersecurity Tasks:\n" + string.Join("\n", tasks.Select(t => $"{t.Id}. [{ (t.IsCompleted ? "X" : " ") }] {t.Title} - {t.Description}"));
                        Respond(list);
                    }
                    _logger.Log("User viewed tasks.");
                    break;

                case Intent.DeleteTask:
                    if (entities.ContainsKey("id") && int.TryParse(entities["id"], out int id))
                    {
                        if (_db.DeleteTask(id))
                        {
                            Respond($"Task {id} deleted.");
                            _logger.Log($"Deleted task {id}");
                        }
                        else Respond($"Could not find task {id}.");
                    }
                    else Respond("Please specify the task ID to delete (e.g., 'delete task 1').");
                    break;

                case Intent.StartQuiz:
                    _quiz.Start();
                    _logger.Log("User started quiz.");
                    Respond("Starting the Cybersecurity Quiz! I'll ask you 11 questions. Type the number of your choice or 'True'/'False'.");
                    Respond(FormatQuestion(_quiz.GetCurrentQuestion()!));
                    break;

                case Intent.ShowLog:
                    var logs = _logger.GetRecentLogs();
                    Respond("Recent Activity Log:\n" + string.Join("\n", logs));
                    break;

                case Intent.Help:
                    Respond("I can help with:\n" +
                            "• Cybersecurity Tips (passwords, phishing, etc.)\n" +
                            "• Tasks (e.g., 'remind me to update password')\n" +
                            "• Quiz (e.g., 'start quiz')\n" +
                            "• Activity Log (e.g., 'show activity log')");
                    break;

                default:
                    // Fallback to original keyword logic
                    ProcessLegacyInput(input);
                    break;
            }
        }

        private void ProcessLegacyInput(string input)
        {
            string lower = input.ToLower();
            string? response = _responseEngine.GetResponse(input);
            if (response != null)
            {
                Respond(response);
                _logger.Log($"Bot provided tip on {_responseEngine.LastTopic}");
            }
            else
            {
                var sentiment = _sentimentDetector.DetectSentiment(input);
                string? sentimentReply = _sentimentDetector.GetSentimentResponse(sentiment);
                if (sentimentReply != null)
                {
                    Respond(sentimentReply);
                }
                else
                {
                    Respond($"I'm not sure I understand, {UserName}. Try asking for 'help' to see what I can do!");
                }
            }
        }

        private string FormatQuestion(Question q)
        {
            string text = $"Question: {q.Text}";
            if (q.IsTrueFalse)
            {
                text += "\n(True or False?)";
            }
            else
            {
                for (int i = 0; i < q.Options.Count; i++)
                {
                    text += $"\n{i + 1}. {q.Options[i]}";
                }
            }
            return text;
        }

        public string GetGreeting() =>
            "Hello! Welcome to the Cybersecurity Awareness Bot.\nBefore we start — what's your name?";

        private void Respond(string message) => ResponseGenerated?.Invoke(message);
    }
}
