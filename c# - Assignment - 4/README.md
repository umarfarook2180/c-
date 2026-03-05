
# Task Management System (Console, .NET 10)

A modular, asynchronous console Task Manager demonstrating layered architecture, generic repository pattern, custom exceptions, and a simple interactive UI.

## Features
- Add tasks with *Id*, *Title*, *DueDate*, *Priority*, and *Tags*
- View **Pending** / **Completed** tasks
- Mark task **Complete**
- **Search by Due Date** (yyyy-MM-dd)
- **Reminders** using `System.Timers.Timer` (alerts for tasks due within the next hour)
- **Export on Exit** → JSON and TXT written to `exports/`

## Tech
- Target Framework: **.NET 10.0**
- Language: **C# (latest)**
- Async with `async/await` and simulated latency via `Task.Delay`
- Clean layering with namespaces and in-memory generic repository

## Project Structure
```
TaskManagementSystem/
├── Core/
│   ├── IRepository.cs
│   ├── Repository.cs
│   └── CustomExceptions.cs
├── Models/
│   └── TaskItem.cs
├── Services/
│   └── TaskService.cs
├── Program.cs
├── TaskManagementSystem.csproj
└── exports/ (created at runtime)
```

## Run
```bash
# Ensure you have .NET SDK 10.0.102 (check with `dotnet --version`)
cd TaskManagementSystem
 dotnet build
 dotnet run
```

### Sample Walkthrough
```
=== Task Manager ===
1. Add Task
2. View Pending Tasks
3. View Completed Tasks
4. Mark Task as Complete
5. Search by Due Date
6. Exit (exports tasks to JSON & TXT)

Choose an option: 2
--- Pending Tasks ---
ID 1: Submit weekly report | Due: 2026-02-11 10:40 | Priority: High [Tags: Work]
ID 2: Pay electricity bill | Due: 2026-02-12 10:00 | Priority: Medium [Tags: Personal]

Choose an option: 1
Enter Task ID (int): 3
Enter Title: Renew car insurance
Enter Due Date (yyyy-MM-dd HH:mm, 24h): 2026-02-15 12:00
Priority (High/Medium/Low): High
Tags (comma separated, e.g., Work,Personal): Personal,Finance
Task Added: "Renew car insurance" [Due: 2026-02-15 12:00, Priority: High]

Choose an option: 4
Enter Task ID to mark complete: 1
Task Completed: ID 1

Choose an option: 6
Exported tasks to:
 - <path>/exports/tasks_YYYYMMDD_HHMMSS.json
 - <path>/exports/tasks_YYYYMMDD_HHMMSS.txt
Goodbye!
```

## Assumptions & Notes
- In-memory persistence for simplicity (resets on each run)
- Duplicate Task IDs are not allowed
- Due date must be in the future
- Reminders are session-only; a flag prevents repeating the same reminder in a single run

## Known Limitations
- No persistent storage beyond export files
- Minimal validation (e.g., title non-empty)
```
