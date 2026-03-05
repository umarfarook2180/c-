
using System.Text;
using System.Text.Json;
using TaskManagementSystem.Core;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Services;

/// <summary>
/// Domain service encapsulating task-specific business logic.
/// </summary>
public class TaskService
{
    private readonly IRepository<TaskItem> _repository;

    public TaskService(IRepository<TaskItem> repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Adds a new task with validation and simulated latency.
    /// </summary>
    public async Task AddTaskAsync(TaskItem task)
    {
        await Task.Delay(200); // simulate I/O latency

        // Validate
        var existing = await _repository.FindByIdAsync(task.Id);
        if (existing is not null)
            throw new DuplicateTaskIdException(task.Id);

        if (task.DueDate <= DateTime.Now)
            throw new InvalidDueDateException(task.DueDate);

        await _repository.AddAsync(task);
    }

    public async Task<List<TaskItem>> GetPendingTasksAsync()
    {
        await Task.Delay(100);
        var all = await _repository.GetAllAsync();
        return all.Where(t => !t.IsCompleted)
                  .OrderBy(t => t.DueDate)
                  .ToList();
    }

    public async Task<List<TaskItem>> GetCompletedTasksAsync()
    {
        await Task.Delay(100);
        var all = await _repository.GetAllAsync();
        return all.Where(t => t.IsCompleted)
                  .OrderBy(t => t.DueDate)
                  .ToList();
    }

    public async Task MarkCompleteAsync(int taskId)
    {
        await Task.Delay(100);
        var task = await _repository.FindByIdAsync(taskId);
        if (task is null)
            throw new TaskNotFoundException(taskId);
        task.IsCompleted = true;
    }

    /// <summary>
    /// Returns tasks whose DueDate falls on the specified calendar date.
    /// </summary>
    public async Task<List<TaskItem>> SearchByDueDateAsync(DateTime date)
    {
        await Task.Delay(100);
        var all = await _repository.GetAllAsync();
        return all.Where(t => t.DueDate.Date == date.Date)
                  .OrderBy(t => t.DueDate)
                  .ToList();
    }

    /// <summary>
    /// Exports all tasks to JSON and TXT.
    /// </summary>
    public async Task ExportAllAsync(string jsonPath, string txtPath)
    {
        var all = await _repository.GetAllAsync();
        // JSON
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(all, options);
        await File.WriteAllTextAsync(jsonPath, json, Encoding.UTF8);

        // TXT (human-readable)
        var sb = new StringBuilder();
        sb.AppendLine("=== Task List Export ===");
        foreach (var t in all.OrderBy(t => t.DueDate))
        {
            var tags = t.Tags.Count > 0 ? $" [Tags: {string.Join(',', t.Tags)}]" : string.Empty;
            sb.AppendLine($"ID {t.Id} | Title: {t.Title} | Due: {t.DueDate:yyyy-MM-dd HH:mm} | Completed: {t.IsCompleted} | Priority: {t.Priority}{tags}");
        }
        await File.WriteAllTextAsync(txtPath, sb.ToString(), Encoding.UTF8);
    }
}
