namespace SmartSurveySystem
{
    public enum AgeGroup { Student, Professional, Retired }
    public enum IncomeGroup { LowIncome, MidIncome, HighIncome }

    public static class SegmentEngine
    {
        public static AgeGroup DetermineAgeGroup(int age)
        {
            if (age < 18) return AgeGroup.Student;
            if (age <= 60) return AgeGroup.Professional;
            return AgeGroup.Retired;
        }

        public static IncomeGroup DetermineIncomeGroup(double monthlyIncome)
        {
            if (monthlyIncome < 10000) return IncomeGroup.LowIncome;
            if (monthlyIncome <= 100000) return IncomeGroup.MidIncome;
            return IncomeGroup.HighIncome;
        }
    }
}
