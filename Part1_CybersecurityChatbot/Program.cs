using System;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Entry point for the Cybersecurity Awareness Chatbot console application.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Application entry point — creates and starts the ChatBot.
        /// </summary>
        /// <param name="args">Command-line arguments (not used).</param>
        static void Main(string[] args)
        {
            Console.Title = "CyberBot — Cybersecurity Awareness Chatbot";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var bot = new ChatBot();
            bot.Start();

            Console.WriteLine("\nPress any key to close...");
            Console.ReadKey();
        }
    }
}
