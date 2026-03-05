
using System;
using System.Collections.Generic;
using SkillProTrainingSystem.Models;

namespace SkillProTrainingSystem.Services;

public class EnrollmentService
{
    private readonly Dictionary<int, Course> _catalog;

    public event Action<string>? CourseCompleted;

    public EnrollmentService(Dictionary<int, Course> catalog)
    {
        _catalog = catalog;
    }

    public void Enroll(Employee employee, int courseId)
    {
        if (!_catalog.TryGetValue(courseId, out var course))
            throw new KeyNotFoundException($"Course {courseId} not found");
        Enroll(employee, course);
    }

    public void Enroll(Employee employee, Course course)
    {
        if (employee.EnrolledCourses.Exists(c => c.Id == course.Id)) return;
        employee.EnrolledCourses.Add(course);
    }

    public void CompleteCourse(Employee employee, int courseId)
    {
        var course = employee.EnrolledCourses.Find(c => c.Id == courseId)
            ?? throw new InvalidOperationException("Employee not enrolled in this course");
        CourseCompleted?.Invoke($"{employee.Name} completed {course.Title}");
    }
}
