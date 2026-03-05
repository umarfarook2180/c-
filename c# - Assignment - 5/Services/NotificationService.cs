
using System;

namespace SkillProTrainingSystem.Services;

public class NotificationService
{
    public void OnCourseCompleted(string message)
    {
        Console.WriteLine($"[EVENT] {message}");
    }

    public void OnCertificateIssued(string message)
    {
        Console.WriteLine($"[EVENT] {message}");
    }
}
