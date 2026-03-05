
using System.Collections.Generic;
using SkillProTrainingSystem.Models;

namespace SkillProTrainingSystem.Services;

public class TaskManager
{
    private readonly Dictionary<int, Queue<string>> _taskQueues = new();
    private readonly Dictionary<int, Stack<string>> _completedStacks = new();

    public void AssignTasks(Employee employee, IEnumerable<string> tasks)
    {
        var q = GetQueue(employee.EmployeeId);
        foreach (var t in tasks)
            q.Enqueue(t);
    }

    public string? CompleteNextTask(Employee employee)
    {
        var q = GetQueue(employee.EmployeeId);
        if (q.Count == 0) return null;
        var next = q.Dequeue();
        GetCompleted(employee.EmployeeId).Push(next);
        return next;
    }

    public (int completed, int total) GetProgress(Employee employee)
    {
        var completed = GetCompleted(employee.EmployeeId).Count;
        var total = completed + GetQueue(employee.EmployeeId).Count;
        return (completed, total);
    }

    public IEnumerable<string> GetCompletedTasks(Employee employee) => GetCompleted(employee.EmployeeId);

    public bool AllTasksCompleted(Employee employee) => GetQueue(employee.EmployeeId).Count == 0;

    private Queue<string> GetQueue(int empId)
    {
        if (!_taskQueues.TryGetValue(empId, out var q))
        {
            q = new Queue<string>();
            _taskQueues[empId] = q;
        }
        return q;
    }

    private Stack<string> GetCompleted(int empId)
    {
        if (!_completedStacks.TryGetValue(empId, out var s))
        {
            s = new Stack<string>();
            _completedStacks[empId] = s;
        }
        return s;
    }
}
