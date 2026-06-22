# Cybersecurity Awareness Chatbot - POE (Part 3)

GitHub Repository:
https://github.com/modestsnake/CybersecurityChatbotPOEPart2.git

This project is the final submission for the Programming 2A (PROG6221) POE. It extends the previous Part 2 GUI chatbot with advanced features including database integration, a cybersecurity quiz, NLP-based intent parsing, and an activity log.

## Features Added in Part 3

### 1. Database Integration (MySQL)
- **Persistent Task Storage**: Users can now add cybersecurity-related tasks (e.g., "Update passwords") which are stored in a local MySQL database.
- **Task Management**: View, track, and delete tasks directly through the chat interface.
- **Database Schema**: Uses `CyberBotDB` with a `Tasks` table for reliable data persistence.

### 2. Cybersecurity Mini-Game (Quiz)
- **Interactive Learning**: A comprehensive quiz with 11 questions covering phishing, 2FA, social engineering, and more.
- **Multiple Formats**: Includes both Multiple-Choice and True/False questions.
- **Immediate Feedback**: Provides explanations for every answer to reinforce learning.
- **Score Tracking**: Displays a final score and personalized feedback upon completion.

### 3. NLP Simulation (Natural Language Processing)
- **Flexible Intent Detection**: The chatbot uses keyword matching and regex to understand varied user phrasing.
- **Command Recognition**: Handles requests like "remind me to...", "show my tasks", "start the quiz", and "what have you done?".
- **Improved Responsiveness**: Reduces generic "I don't understand" replies by accurately identifying user goals.

### 4. Activity Log
- **Action Tracking**: Automatically logs key events such as adding tasks, starting quizzes, and setting names.
- **History View**: Users can view their recent actions with timestamps by asking "show activity log" or "what have you done for me?".

## Technical Details
- **Framework**: WPF (.NET 10.0-windows)
- **Database**: MySQL 8.0
- **Libraries**: MySql.Data
- **Architecture**: Modular design with dedicated engines for Quiz, Database, Activity Logging, and Intent Parsing.

## How to Run
1. Ensure MySQL is installed and running on `localhost`.
2. Create a database named `CyberBotDB`.
3. Create a user `cyberbot` with password `password123` and grant it privileges on `CyberBotDB`.
4. Open the solution in Visual Studio 2022 or later.
5. Restore NuGet packages.
6. Build and Run the `CybersecurityChatbot.GUI` project.

## References
- Freeman, E. and Robson, E. (2021) Head First Design Patterns: Building Extensible and Maintainable Object-Oriented Software. 2nd edn. Sebastopol: O'Reilly Media.
- Microsoft (2024) SoundPlayer Class — System.Media. Available at: https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer [Accessed 12 May 2026].
- Microsoft (2024) Windows Presentation Foundation (WPF) for .NET. Available at: https://learn.microsoft.com/en-us/dotnet/desktop/wpf [Accessed 12 May 2026].
- National Cyber Security Centre (NCSC) (2023) Phishing Attacks: Defending Your Organisation. Available at: https://www.ncsc.gov.uk/guidance/phishing [Accessed 13 May 2026].
- Nielsen, J. (1994) Usability Engineering. San Francisco: Morgan Kaufmann.
- Picard, R.W. (1997) Affective Computing. Cambridge: MIT Press.
- Russell, S. and Norvig, P. (2021) Artificial Intelligence: A Modern Approach. 4th edn. Hoboken: Pearson.
- SANS Institute (2023) Security Awareness Training: Building a Security Culture. Available at: https://www.sans.org/security-awareness-training [Accessed 14 May 2026].
- Weizenbaum, J. (1966) 'ELIZA — A Computer Program for the Study of Natural Language Communication Between Man and Machine', *Communications of the ACM*, 9(1), pp. 36–45.
