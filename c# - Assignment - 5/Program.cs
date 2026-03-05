using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SkillProTrainingSystem.Models;
using SkillProTrainingSystem.Repositories;
using SkillProTrainingSystem.Services;

namespace SkillProTrainingSystem
{
    internal class Program
    {
        private static Employee? _employee;
        private static FeedbackService _feedbackSvc = default!;
        private static TaskManager _tasks = default!;
        private static NotificationService _notifier = default!;
        private static EnrollmentService _enroll = default!;
        private static IRepository<Employee> _employeeRepo = default!;

        private static readonly Dictionary<int, Course> _catalog = new()
        {
            {1, new Course(1, "C# Basics", CourseLevel.Beginner, 8)},
            {2, new Course(2, "Azure Fundamentals", CourseLevel.Beginner, 6)},
            {3, new Course(3, "LINQ Deep Dive", CourseLevel.Intermediate, 5)}
        };

        static async Task Main(string[] args)
        {
            // Wire services (match the implemented types)
            _enroll = new EnrollmentService(_catalog);
            _feedbackSvc = new FeedbackService();
            _tasks = new TaskManager();
            _notifier = new NotificationService();
            _employeeRepo = new InMemoryRepository<Employee>();

            // Subscribe to the course completed event
            _enroll.CourseCompleted += _notifier.OnCourseCompleted;

            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                Console.Write("Enter choice: ");
                var input = Console.ReadLine();

                if (!int.TryParse(input, out var choice))
                {
                    Console.WriteLine("❌ Invalid input. Enter a number 1-8.\n");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            RegisterEmployee();
                            break;

                        case 2:
                            ViewCourses();
                            break;

                        case 3:
                            EnrollInCourse();
                            break;

                        case 4:
                            SubmitFeedback();
                            break;

                        case 5:
                            AssignTasks();
                            break;

                        case 6:
                            CompleteTasks();
                            break;

                        case 7:
                            await GenerateFeedbackReportAsync();
                            break;

                        case 8:
                            exit = true;
                            Console.WriteLine("👋 Exiting SkillPro System...");
                            break;

                        default:
                            Console.WriteLine("❌ Invalid choice. Select 1-8.\n");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error: {ex.Message}\n");
                }
            }
        }

        // ---------------- Menu & Actions ----------------

        private static void PrintMenu()
        {
            Console.WriteLine("\n==============================");
            Console.WriteLine(" SkillPro Training System");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Register Employee");
            Console.WriteLine("2. View Courses");
            Console.WriteLine("3. Enroll in Course");
            Console.WriteLine("4. Submit Feedback");
            Console.WriteLine("5. Assign Tasks");
            Console.WriteLine("6. Complete Tasks");
            Console.WriteLine("7. Generate Feedback Report");
            Console.WriteLine("8. Exit");
        }

        private static void RegisterEmployee()
        {
            Console.Write("Name: ");
            var name = ReadRequired();

            Console.Write("Employee ID: ");
            var empId = ReadInt(min: 1);

            Console.Write("Department: ");
            var dept = ReadRequired();

            Console.Write("Years of Experience: ");
            var exp = ReadInt(min: 0);

            _employee = new Employee(name, empId, dept, exp);
            _employeeRepo.Add(_employee);

            Console.WriteLine("✅ Employee Registered Successfully");
            Console.WriteLine(_employee.ToString());
        }

        private static void ViewCourses()
        {
            Console.WriteLine("\nAvailable Courses:");
            foreach (var c in _catalog.Values)
            {
                Console.WriteLine($"- {c.Id}. {c.Title} (Level: {c.Level}, Duration: {c.DurationHours} hrs)");
            }
            Console.WriteLine();
        }

        private static void EnrollInCourse()
        {
            EnsureEmployee();

            Console.Write("Enter Course ID(s) to enroll (comma-separated): ");
            var raw = Console.ReadLine() ?? string.Empty;
            var ids = raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                         .Select(s => int.TryParse(s, out var id) ? id : -1)
                         .Where(id => id > 0 && _catalog.ContainsKey(id))
                         .Distinct()
                         .ToList();

            if (ids.Count == 0)
            {
                Console.WriteLine("No valid IDs provided.");
                return;
            }

            foreach (var id in ids)
            {
                _enroll.Enroll(_employee!, id);
            }

            Console.WriteLine("✅ Enrollment completed.");
            Console.WriteLine("Enrolled Courses:");
            foreach (var c in _employee!.EnrolledCourses)
                Console.WriteLine($"  • {c.Title}");
        }

        private static void SubmitFeedback()
        {
            EnsureEmployee();

            if (_employee!.EnrolledCourses.Count == 0)
            {
                Console.WriteLine("No enrolled courses. Enroll first.");
                return;
            }

            Console.WriteLine("Enrolled Courses:");
            foreach (var c in _employee.EnrolledCourses)
                Console.WriteLine($"- {c.Id}: {c.Title}");

            Console.Write("Enter Course ID to submit feedback: ");
            var courseId = ReadInt(min: 1);
            var course = _employee.EnrolledCourses.Find(c => c.Id == courseId);
            if (course is null)
            {
                Console.WriteLine("Not enrolled in that course.");
                return;
            }

            Console.Write("Rating (1-5): ");
            var rating = ReadInt(min: 1, max: 5);

            Console.Write("Comments (optional): ");
            var comment = Console.ReadLine();

            _feedbackSvc.SubmitFeedback(new Feedback(_employee.EmployeeId, course.Title, rating, comment));

            // Simulate completion (optional prompt)
            Console.Write("Mark this course as completed now? (y/n): ");
            if (ReadYesNo())
            {
                _enroll.CompleteCourse(_employee, course.Id); // triggers event -> notifier prints
            }

            Console.WriteLine("✅ Feedback submitted.");
        }

        private static void AssignTasks()
        {
            EnsureEmployee();

            Console.WriteLine("Enter tasks (comma-separated). Leave blank to use defaults:");
            Console.WriteLine("Example: Complete quiz, Submit project, Attend review call");
            var raw = Console.ReadLine();
            string[] assigned = (string.IsNullOrWhiteSpace(raw)
                ? new[] { "Complete quiz", "Submit project", "Attend review call" }
                : raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

            _tasks.AssignTasks(_employee!, assigned);
            Console.WriteLine("📌 Tasks Assigned.");
        }

        private static void CompleteTasks()
        {
            EnsureEmployee();

            if (_tasks.AllTasksCompleted(_employee!))
            {
                Console.WriteLine("No pending tasks.");
                return;
            }

            Console.WriteLine("Process tasks: press Enter to complete next, type 'all' to auto-complete, 'q' to stop.");
            while (!_tasks.AllTasksCompleted(_employee!))
            {
                Console.Write("Command [Enter/all/q]: ");
                var cmd = Console.ReadLine();
                if (string.Equals(cmd, "all", StringComparison.OrdinalIgnoreCase))
                {
                    while (!_tasks.AllTasksCompleted(_employee!))
                    {
                        var done = _tasks.CompleteNextTask(_employee!);
                        Console.WriteLine($"Task done: {done}");
                    }
                    break;
                }
                else if (string.Equals(cmd, "q", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
                else
                {
                    var done = _tasks.CompleteNextTask(_employee!);
                    if (done is null) break;
                    Console.WriteLine($"Task done: {done}");
                }
            }

            var (completed, total) = _tasks.GetProgress(_employee!);
            Console.WriteLine($"Progress: {completed}/{total} tasks completed.");

            if (completed == total && total > 0)
            {
                _notifier.OnCertificateIssued($"Certificate issued to {_employee!.Name}!");
            }
        }

        private static async Task GenerateFeedbackReportAsync()
        {
            var report = await _feedbackSvc.GenerateFeedbackReportAsync();
            Console.WriteLine("\n=== Feedback Summary ===");
            if (string.IsNullOrWhiteSpace(report))
                Console.WriteLine("(no ratings yet)");
            else
                Console.WriteLine(report);

            var top = _feedbackSvc.GetTopRatedCourse();
            if (top is { } t)
                Console.WriteLine($"Top-Rated: {t.courseTitle} (Avg: {t.average:0.0})");
            Console.WriteLine();
        }

        // ---------------- Utilities ----------------

        private static void EnsureEmployee()
        {
            if (_employee is null)
                throw new InvalidOperationException("Please register an employee first (Option 1).");
        }

        private static string ReadRequired()
        {
            while (true)
            {
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.Write("Value is required. Try again: ");
            }
        }

        private static int ReadInt(int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                var s = Console.ReadLine();
                if (int.TryParse(s, out var val) && val >= min && val <= max) return val;
                Console.Write($"Enter a valid integer between {min} and {max}: ");
            }
        }

        private static bool ReadYesNo()
        {
            while (true)
            {
                var s = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
                if (s is "y" or "yes") return true;
                if (s is "n" or "no") return false;
                Console.Write("Please enter y/n: ");
            }
        }
    }
}