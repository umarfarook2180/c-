 using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SmartSurveySystem
{
    public class SurveyManager
    {
        private Dictionary<string, List<string>> _questions = new Dictionary<string, List<string>>();

        public void LoadQuestions(string path)
        {
            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var dict = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json);
                    if (dict != null && dict.Count > 0)
                    {
                        _questions = dict;
                        return;
                    }
                }
                catch { /* fallback to defaults below */ }
            }

            // Fallback defaults if config missing/invalid
            _questions = new Dictionary<string, List<string>>
            {
                ["Student"] = new List<string>
                {
                    "Do you use online learning platforms?",
                    "What subject do you enjoy most?"
                },
                ["Professional"] = new List<string>
                {
                    "Are you satisfied with your job?",
                    "Do you work remotely?"
                },
                ["Retired"] = new List<string>
                {
                    "Do you volunteer regularly?",
                    "What hobbies keep you engaged?"
                }
            };
        }

        public UserProfile AcquireUserProfile()
        {
            var profile = new UserProfile();

            // Name
            while (true)
            {
                WritePrompt("Enter name (required): ");
                var input = Console.ReadLine();
                if (UserProfile.ValidateName(input, out var name)) { profile.Name = name; break; }
                WriteError("Name cannot be empty.");
            }

            // Age
            while (true)
            {
                WritePrompt("Enter age (0-119): ");
                var input = Console.ReadLine();
                if (UserProfile.ValidateAge(input, out var age)) { profile.Age = age; break; }
                WriteError("Invalid age. Please enter a number between 0 and 119.");
            }

            // Gender
            while (true)
            {
                WritePrompt("Enter gender (Male/Female/Other): ");
                var input = Console.ReadLine();
                if (UserProfile.TryParseGender(input, out var gender)) { profile.Gender = gender; break; }
                WriteError("Invalid gender. Try Male, Female, or Other.");
            }

            // Location (optional)
            WritePrompt("Enter location (optional, press ENTER to skip): ");
            profile.Location = Console.ReadLine();

            // Monthly income
            while (true)
            {
                WritePrompt("Enter monthly income (>= 0): ");
                var input = Console.ReadLine();
                if (UserProfile.ValidateIncome(input, out var income)) { profile.MonthlyIncome = income; break; }
                WriteError("Invalid income. Please enter a non-negative number.");
            }

            return profile;
        }

        public Dictionary<string, string> RunSurvey(AgeGroup ageGroup)
        {
            var key = ageGroup.ToString();
            var answers = new Dictionary<string, string>();

            if (_questions.TryGetValue(key, out var qs))
            {
                foreach (var q in qs)
                {
                    Console.WriteLine();
                    WriteQuestion(q);
                    Console.Write("Your answer: ");
                    var ans = Console.ReadLine() ?? string.Empty;
                    answers[q] = ans.Trim();
                }
            }
            else
            {
                WriteError($"No questions configured for {key}. Skipping.");
            }

            return answers;
        }

        private void WritePrompt(string text)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(text);
            Console.ForegroundColor = prev;
        }

        private void WriteQuestion(string text)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ForegroundColor = prev;
        }

        private void WriteError(string text)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ForegroundColor = prev;
        }
    }
}
