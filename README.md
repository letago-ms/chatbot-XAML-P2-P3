Cybersurfer App Description
Cybersurfer is a .NET 10 WPF desktop application that acts as a cybersecurity awareness assistant. It combines a rule-based chatbot, cybersecurity knowledge base, task manager, quiz system, and activity logger.
Chatbot

The chatbot can:
•	Ask for and remember the user’s name during the session
•	Respond to greetings and general questions
•	Explain its purpose and available capabilities
•	Provide cybersecurity advice about:
•	Passwords and password managers
•	Phishing
•	Online scams
•	Privacy
•	Safe web browsing
•	Multi-factor authentication
•	Malware and ransomware
•	Device security
•	Data breaches
•	Social engineering
•	Backups
•	Detect common cybersecurity keywords and related phrases
•	Provide different responses from an external knowledge file
•	Remember the user’s favorite cybersecurity topic
•	Track the user’s conversation count and recent mood
•	Recall information when asked what it remembers
•	Respond to follow-up requests such as:
•	“Tell me more”
•	“Continue”
•	“What else?”
•	“Explain more”
•	Display a thinking state while generating responses
•	Accept messages using either the Send button or the Enter key
The chatbot’s responses are stored in KnowledgeBase.json, which makes the cybersecurity content easier to edit and expand without changing the C# code.
Task Management
The application includes a task system for managing cybersecurity-related actions.
Users can:
•	Add tasks with titles and descriptions
•	Add tasks through the chatbot
•	Complete tasks
•	Delete tasks
•	View all tasks
•	Set reminders such as:
•	“Remind me to change my password tomorrow”
•	“Create a task to review privacy settings in 3 days”
•	“Remind me to update my software next week”
•	See task completion status and reminder dates

Example Command:
Add task review my email security
View tasks
Complete task #1
Delete task #2
Remind me to enable MFA tomorrow

Cybersecurity Quiz
The quiz section provides an interactive cybersecurity knowledge test.
It includes questions about:
•	Phishing
•	Password security
•	HTTPS
•	Multi-factor authentication
•	Public Wi-Fi
•	Social engineering
•	Account compromise
•	Ransomware
The quiz:
•	Randomizes the question order
•	Displays multiple-choice answers
•	Provides immediate feedback
•	Explains why an answer is correct or incorrect
•	Tracks the current score
•	Displays a final summary when complete
The quiz can be started from the interface or by typing:
Start quiz

Activity Log
The app records important events such as:
•	Application startup
•	User messages
•	Chatbot responses
•	Tasks added, completed, or deleted
•	Quiz activity
•	Reminders
•	Help requests
•	Memory recalls
•	Errors
The Activity Log tab allows users to:
•	Refresh the activity list
•	View recent events
•	Clear the activity log

The chatbot can also display recent activity using commands such as:
Show activity log
View log
Show history
