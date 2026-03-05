
using System;

namespace SkillProTrainingSystem.Models;

public class Feedback
{
    public int EmployeeId { get; init; }
    public string CourseTitle { get; init; } = string.Empty;
    public int Rating { get; init; } // 1..5
    public string? Comment { get; init; }

    public Feedback(int employeeId, string courseTitle, int rating, string? comment = null)
    {
        if (rating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5");
        EmployeeId = employeeId;
        CourseTitle = courseTitle;
        Rating = rating;
        Comment = comment;
    }
}
