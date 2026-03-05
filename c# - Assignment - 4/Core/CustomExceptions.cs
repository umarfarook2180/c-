
namespace TaskManagementSystem.Core;

public class DuplicateTaskIdException : Exception
{
    public DuplicateTaskIdException(int id)
        : base($"Task with ID {id} already exists.") {}
}

public class InvalidDueDateException : Exception
{
    public InvalidDueDateException(DateTime due)
        : base($"Invalid due date: {due:yyyy-MM-dd HH:mm}. Due date must be in the future.") {}
}

public class TaskNotFoundException : Exception
{
    public TaskNotFoundException(int id)
        : base($"Task with ID {id} not found.") {}
}
