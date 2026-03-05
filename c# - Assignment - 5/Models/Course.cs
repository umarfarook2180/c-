
using System;

namespace SkillProTrainingSystem.Models;

public enum CourseLevel { Beginner, Intermediate, Advanced }

public class Course
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public CourseLevel Level { get; init; }
    public int DurationHours { get; init; }

    public Course(int id, string title, CourseLevel level, int durationHours)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required", nameof(title));
        if (durationHours <= 0) throw new ArgumentOutOfRangeException(nameof(durationHours));

        Id = id;
        Title = title.Trim();
        Level = level;
        DurationHours = durationHours;
    }

    public override string ToString() => $"{Title} (Duration: {DurationHours} hrs)";
}
