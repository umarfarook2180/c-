using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SmartSurveySystem
{
    public class UserRecord
    {
        public UserProfile Profile { get; set; } = new UserProfile();
        public AgeGroup AgeGroup { get; set; }
        public IncomeGroup IncomeGroup { get; set; }
        public Dictionary<string, string> Answers { get; set; } = new Dictionary<string, string>();
        public DateTime TimestampUtc { get; set; }
    }

    public class UserRepository
    {
        private readonly List<UserRecord> _records = new List<UserRecord>();

        public void Add(UserRecord record) => _records.Add(record);
        public List<UserRecord> GetAll() => new List<UserRecord>(_records);

        public void ExportToJson(string path)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_records, options);
            File.WriteAllText(path, json);
        }
    }
}
