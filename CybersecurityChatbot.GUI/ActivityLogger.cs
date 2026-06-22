using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbot.GUI
{
    public class ActivityEntry
    {
        public DateTime Timestamp { get; set; }
        public string Action { get; set; } = string.Empty;

        public override string ToString() => $"[{Timestamp:HH:mm:ss}] {Action}";
    }

    public class ActivityLogger
    {
        private readonly List<ActivityEntry> _logs = new List<ActivityEntry>();

        public void Log(string action)
        {
            _logs.Add(new ActivityEntry
            {
                Timestamp = DateTime.Now,
                Action = action
            });
        }

        public List<string> GetRecentLogs(int count = 10)
        {
            return _logs.OrderByDescending(l => l.Timestamp)
                        .Take(count)
                        .Select(l => l.ToString())
                        .ToList();
        }
    }
}
