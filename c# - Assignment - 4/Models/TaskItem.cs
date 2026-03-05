
namespace TaskManagementSystem.Models;

/// <summary>
/// Represents a task in the system.
/// </summary>
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public bool IsCompleted { get; set; }

    // Stretch features
    public Priority Priority { get; set; } = Priority.Medium;
    public List<string> Tags { get; set; } = new();

    // Session-level flag to avoid repeating reminders
    public bool ReminderSent { get; set; } = false;
}

public enum Priority
{
    High,
    Medium,
    Low
}
