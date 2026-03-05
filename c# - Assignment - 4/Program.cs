using System.Globalization;
using System.Linq;
using System.Timers;
using TaskManagementSystem.Core;
using TaskManagementSystem.Models;
using TaskManagementSystem.Services;

namespace TaskManagementSystem;

public class Program
{
    private static TaskService _taskService = null!;
    private static System.Timers.Timer _reminderTimer = null!;

    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        IRepository<TaskItem> repo = new Repository<TaskItem>();
        _taskService = new TaskService(repo);

        // Start reminder timer (checks every 15 seconds)
        _reminderTimer = new System.Timers.Timer(15000);
        _reminderTimer.Elapsed += OnReminderElapsed;
        _reminderTimer.AutoReset = true;
        _reminderTimer.Start();

        await SeedSampleAsync(); // Optional: pre-load a couple of tasks for demo

        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            Console.Write("Choose an option: ");
            string? choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    await AddTaskFlowAsync();
                    break;
                case "2":
                    await ShowTasksAsync(completed: false);
                    break;
                case "3":
                    await ShowTasksAsync(completed: true);
                    break;
                case "4":
                    await MarkCompleteFlowAsync();
                    break;
                case "5":
                    await SearchByDueDateFlowAsync();
                    break;
                case "6":
                    exit = true;
                    await ExportOnExitAsync();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.\n");
                    break;
            }
        }

        _reminderTimer.Stop();
        _reminderTimer.Dispose();
        Console.WriteLine("Goodbye!");
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== Task Manager ===");
        Console.WriteLine("1. Add Task");
        Console.WriteLine("2. View Pending Tasks");
        Console.WriteLine("3. View Completed Tasks");
        Console.WriteLine("4. Mark Task as Complete");
        Console.WriteLine("5. Search by Due Date");
        Console.WriteLine("6. Exit (exports tasks to JSON & TXT)");
        Console.WriteLine();
    }

    private static async Task AddTaskFlowAsync()
    {
        try
        {
            Console.Write("Enter Task ID (int): ");
            int id = int.Parse(Console.ReadLine()!);

            Console.Write("Enter Title: ");
            string title = Console.ReadLine()!.Trim();

            Console.Write("Enter Due Date (yyyy-MM-dd HH:mm, 24h): ");
            string dueRaw = Console.ReadLine()!.Trim();
            DateTime due = DateTime.ParseExact(dueRaw, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

            Console.Write("Priority (High/Medium/Low): ");
            string pr = Console.ReadLine()!.Trim();
            Priority priority = Enum.TryParse<Priority>(pr, true, out var p) ? p : Priority.Medium;

            Console.Write("Tags (comma separated, e.g., Work,Personal): ");
            string tagsRaw = Console.ReadLine() ?? string.Empty;
            var tags = tagsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

            var task = new TaskItem
            {
                Id = id,
                Title = title,
                DueDate = due,
                Priority = priority,
                Tags = tags
            };

            await _taskService.AddTaskAsync(task);
            Console.WriteLine($"Task Added: \"{task.Title}\" [Due: {task.DueDate:yyyy-MM-dd HH:mm}, Priority: {task.Priority}]\n");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Invalid input format. Please check ID and Date formats.\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}\n");
        }
    }

    private static async Task ShowTasksAsync(bool completed)
    {
        var tasks = completed ? await _taskService.GetCompletedTasksAsync() : await _taskService.GetPendingTasksAsync();
        if (tasks.Count == 0)
        {
            Console.WriteLine(completed ? "No completed tasks.\n" : "No pending tasks.\n");
            return;
        }

        Console.WriteLine(completed ? "--- Completed Tasks ---" : "--- Pending Tasks ---");
        foreach (var t in tasks.OrderBy(t => t.DueDate))
        {
            var tags = t.Tags.Count > 0 ? $" [Tags: {string.Join('/', t.Tags)}]" : string.Empty;
            Console.WriteLine($"ID {t.Id}: {t.Title} | Due: {t.DueDate:yyyy-MM-dd HH:mm} | Priority: {t.Priority}{tags}");
        }
        Console.WriteLine();
    }

    private static async Task MarkCompleteFlowAsync()
    {
        Console.Write("Enter Task ID to mark complete: ");
        string? raw = Console.ReadLine();
        try
        {
            int id = int.Parse(raw!);
            await _taskService.MarkCompleteAsync(id);
            Console.WriteLine($"Task Completed: ID {id}\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}\n");
        }
    }

    private static async Task SearchByDueDateFlowAsync()
    {
        Console.Write("Enter date to search (yyyy-MM-dd): ");
        string? raw = Console.ReadLine();
        try
        {
            DateTime date = DateTime.ParseExact(raw!.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var list = await _taskService.SearchByDueDateAsync(date.Date);
            if (list.Count == 0)
            {
                Console.WriteLine("No tasks due on that date.\n");
                return;
            }
            Console.WriteLine("--- Tasks on selected date ---");
            foreach (var t in list.OrderBy(t => t.DueDate))
            {
                Console.WriteLine($"ID {t.Id}: {t.Title} | Due: {t.DueDate:HH:mm} | Priority: {t.Priority}");
            }
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}\n");
        }
    }

    private static async Task ExportOnExitAsync()
    {
        string dir = Path.Combine(AppContext.BaseDirectory, "exports");
        Directory.CreateDirectory(dir);
        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string jsonPath = Path.Combine(dir, $"tasks_{stamp}.json");
        string txtPath = Path.Combine(dir, $"tasks_{stamp}.txt");
        await _taskService.ExportAllAsync(jsonPath, txtPath);
        Console.WriteLine($"Exported tasks to:\n - {jsonPath}\n - {txtPath}\n");
    }

    private static async void OnReminderElapsed(object? sender, ElapsedEventArgs e)
    {
        try
        {
            var pending = await _taskService.GetPendingTasksAsync();
            var now = DateTime.Now;
            foreach (var t in pending)
            {
                // Remind if due within next 1 hour or overdue, and not yet reminded
                if (!t.ReminderSent && t.DueDate <= now.AddHours(1))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n⏰ Reminder: Task '{t.Title}' (ID {t.Id}) is due at {t.DueDate:yyyy-MM-dd HH:mm}.");
                    Console.ResetColor();
                    t.ReminderSent = true; // avoid duplicates in this session
                }
            }
        }
        catch
        {
            // Swallow timer errors to keep app stable; all domain exceptions are handled elsewhere
        }
    }

    private static async Task SeedSampleAsync()
    {
        // Seed a couple of tasks to show the experience quickly
        var sample = new[]
        {
            new TaskItem { Id = 1, Title = "Submit weekly report", DueDate = DateTime.Now.AddMinutes(45), Priority = Priority.High, Tags = new List<string>{"Work"} },
            new TaskItem { Id = 2, Title = "Pay electricity bill", DueDate = DateTime.Now.AddDays(1).Date.AddHours(10), Priority = Priority.Medium, Tags = new List<string>{"Personal"} },
        };
        foreach (var t in sample)
        {
            try { await _taskService.AddTaskAsync(t); } catch { /* ignore if already added */ }
        }
    }
}