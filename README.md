\# Task \& Project Tracker



\# Overview

Task \& Project Tracker is a console-based C# application designed to help users manage and organize their tasks efficiently.



\# Features

\- Add new tasks.

\- View all tasks.

\- Edit existing tasks.

\- Delete tasks.

\- Search tasks by ID, title, description and assignee.

\- Sort tasks by priority and due date.

\- Update task status.

\- Track upcoming and overdue tasks.

\- Validate user inputs.



\# Technologies Used

\- C#

\- .NET

\- xUnit for unit testing

\- Visual Studio

\- Git and GitHub



\# How to Run

1\. Clone or download this repository.

2\. Open the solution in Visual Studio.

3\. Restore the required NuGet packages.

4\. Set `TaskProjectTracker` as the startup project.

5\. Build and run the application using Ctrl + F5.



Alternatively, run from the terminal:



```bash

dotnet run --project TaskProjectTracker

```



\# How to Run Unit Tests



Run the following command from the solution directory:



```bash

dotnet test

```



The project has 11 unit tests covering task management, searching, sorting and task status functionality.



\# Project Structure



\- `TaskProjectTracker` – Main application.

\- `TaskProjectTracker.Tests` – Unit testing project.

\- `Models` – Task and priority models.

\- `Services` – Task, search and sorting services.

\- `Interfaces` – Application interfaces.



\# Author

Developed as a C# Task \& Project Tracker project.

