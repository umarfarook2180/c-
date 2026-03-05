using System;
using System.Collections.Generic;

namespace SmartSurveySystem
{
    internal class Program
    {
        private static SurveyManager _surveyManager = new SurveyManager();
        private static UserRepository _repo = new UserRepository();

        static void Main(string[] args)
        {
            Console.Title = "Smart Survey System (.NET 10)";
            _surveyManager.LoadQuestions("survey_config.json");

            bool exit = false;
            while (!exit)
            {
                DrawHeader("Smart Survey System");
                Console.WriteLine("1) Start new survey");
                Console.WriteLine("2) View summary report");
                Console.WriteLine("3) Export responses to users.json");
                Console.WriteLine("4) Exit");
                Console.Write("\nSelect an option (1-4): ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        StartSurveyFlow();
                        break;
                    case "2":
                        ShowSummary();
                        Pause();
                        break;
                    case "3":
                        ExportJson();
                        Pause();
                        break;
                    case "4":
                        exit = true;
                        break;
                    default:
                        WriteColored("Invalid option. Please choose 1-4.", ConsoleColor.Red);
                        Pause();
                        break;
                }
            }
        }

        private static void StartSurveyFlow()
        {
            DrawHeader("New Survey");
            var profile = _surveyManager.AcquireUserProfile();
            var ageGroup = SegmentEngine.DetermineAgeGroup(profile.Age);
            var incomeGroup = SegmentEngine.DetermineIncomeGroup(profile.MonthlyIncome);

            WriteColored($"\nSegmented as: AgeGroup={ageGroup}, IncomeGroup={incomeGroup}", ConsoleColor.Yellow);

            var answers = _surveyManager.RunSurvey(ageGroup);
            var record = new UserRecord
            {
                Profile = profile,
                AgeGroup = ageGroup,
                IncomeGroup = incomeGroup,
                Answers = answers,
                TimestampUtc = DateTime.UtcNow
            };
            _repo.Add(record);

            WriteColored("\nThank you! Responses recorded.", ConsoleColor.Green);
            Pause();
        }

        private static void ShowSummary()
        {
            DrawHeader("Summary Report");
            var all = _repo.GetAll();
            Console.WriteLine($"Total users surveyed: {all.Count}");

            var counts = new Dictionary<AgeGroup, int>();
            foreach (AgeGroup g in Enum.GetValues(typeof(AgeGroup))) counts[g] = 0;
            foreach (var r in all) counts[r.AgeGroup]++;

            foreach (var kv in counts)
            {
                Console.WriteLine($"- {kv.Key}: {kv.Value}");
            }

            Console.WriteLine();
            foreach (var r in all)
            {
                WriteColored($"{r.Profile.Name} (Age {r.Profile.Age}, {r.Profile.Gender}, {r.Profile.Location ?? "N/A"})", ConsoleColor.Cyan);
                Console.WriteLine($"  Segment: {r.AgeGroup} | {r.IncomeGroup}");
                foreach (var qa in r.Answers)
                {
                    Console.WriteLine($"  Q: {qa.Key}\n  A: {qa.Value}");
                }
                Console.WriteLine();
            }
        }

        private static void ExportJson()
        {
            var path = "users.json";
            _repo.ExportToJson(path);
            WriteColored($"Exported { _repo.GetAll().Count } responses to {path}", ConsoleColor.Green);
        }

        private static void DrawHeader(string title)
        {
            Console.Clear();
            WriteColored("======================================", ConsoleColor.DarkGray);
            WriteColored($"   {title}", ConsoleColor.Magenta);
            WriteColored("======================================\n", ConsoleColor.DarkGray);
        }

        private static void WriteColored(string text, ConsoleColor color)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = prev;
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }
    }
}
