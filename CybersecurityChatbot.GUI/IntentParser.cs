using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CybersecurityChatbot.GUI
{
    public enum Intent
    {
        Unknown,
        AddTask,
        ShowTasks,
        DeleteTask,
        StartQuiz,
        ShowLog,
        Help,
        Greeting
    }

    public class IntentParser
    {
        public (Intent intent, Dictionary<string, string> entities) Parse(string input)
        {
            string lower = input.ToLower();
            var entities = new Dictionary<string, string>();

            if (lower.Contains("add task") || lower.Contains("remind me") || lower.Contains("set a reminder"))
            {
                // Try to extract task title
                var match = Regex.Match(input, @"(?:add task|remind me to|set a reminder for)\s+(.+?)(?:\s+in\s+|\s+on\s+|\s+at\s+|$)", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    entities["title"] = match.Groups[1].Value.Trim();
                }
                return (Intent.AddTask, entities);
            }

            if (lower.Contains("show tasks") || lower.Contains("view tasks") || lower.Contains("what are my tasks"))
                return (Intent.ShowTasks, entities);

            if (lower.Contains("delete task") || lower.Contains("remove task"))
            {
                var match = Regex.Match(lower, @"(?:delete|remove) task\s+(\d+)");
                if (match.Success) entities["id"] = match.Groups[1].Value;
                return (Intent.DeleteTask, entities);
            }

            if (lower.Contains("quiz") || lower.Contains("game") || lower.Contains("test me"))
                return (Intent.StartQuiz, entities);

            if (lower.Contains("activity log") || lower.Contains("what have you done") || lower.Contains("history"))
                return (Intent.ShowLog, entities);

            if (lower.Contains("help") || lower.Contains("topic") || lower.Contains("what can you do"))
                return (Intent.Help, entities);

            if (lower.Contains("hello") || lower.Contains("hi ") || lower == "hi")
                return (Intent.Greeting, entities);

            return (Intent.Unknown, entities);
        }
    }
}
