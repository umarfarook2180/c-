
using System;
using System.Collections.Generic;

namespace SkillProTrainingSystem.Models;

public class Employee
{
    public string Name { get; init; }
    public int EmployeeId { get; init; }
    public string Department { get; init; }
    public int YearsOfExperience { get; init; }

    public Guid RegistrationId { get; } = Guid.NewGuid();

    public List<Course> EnrolledCourses { get; } = new();

    public Employee(string name, int employeeId, string department, int yearsOfExperience)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required", nameof(name));
        if (employeeId <= 0) throw new ArgumentOutOfRangeException(nameof(employeeId), "EmployeeId must be positive");
        if (yearsOfExperience < 0) throw new ArgumentOutOfRangeException(nameof(yearsOfExperience), "YOE cannot be negative");

        Name = name.Trim();
        EmployeeId = employeeId;
        Department = department.Trim();
        YearsOfExperience = yearsOfExperience;
    }

    public override string ToString() => $"{Name} (ID: {EmployeeId}, Dept: {Department}, YOE: {YearsOfExperience})";
}
