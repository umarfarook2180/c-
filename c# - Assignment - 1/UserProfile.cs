using System;

namespace SmartSurveySystem
{
    public enum Gender { Male, Female, Other }

    public class UserProfile
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public string? Location { get; set; }
        public double MonthlyIncome { get; set; }

        public static bool ValidateName(string? input, out string value)
        {
            value = (input ?? string.Empty).Trim();
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool ValidateAge(string? input, out int age)
        {
            if (int.TryParse(input, out age))
            {
                if (age >= 0 && age < 120) return true;
            }
            return false;
        }

        public static bool ValidateIncome(string? input, out double income)
        {
            if (double.TryParse(input, out income))
            {
                if (income >= 0) return true;
            }
            return false;
        }

        public static bool TryParseGender(string? input, out Gender gender)
        {
            return Enum.TryParse<Gender>(input, true, out gender);
        }
    }
}
