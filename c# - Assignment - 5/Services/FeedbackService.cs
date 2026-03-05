using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SkillProTrainingSystem.Models;

namespace SkillProTrainingSystem.Services;

public class FeedbackService
{
    // CourseTitle -> list of ratings
    private readonly Dictionary<string, List<int>> _ratings = new();
    private readonly List<Feedback> _feedbacks = new();

    public void SubmitFeedback(Feedback feedback)
    {
        _feedbacks.Add(feedback);
        if (!_ratings.TryGetValue(feedback.CourseTitle, out var list))
        {
            list = new List<int>();
            _ratings[feedback.CourseTitle] = list;
        }
        list.Add(feedback.Rating);
    }

    public double GetAverageRating(string courseTitle)
        => _ratings.TryGetValue(courseTitle, out var list) && list.Count > 0
            ? list.Average()
            : 0.0;

    public (string courseTitle, double average)? GetTopRatedCourse()
    {
        if (_ratings.Count == 0) return null;
        var kvp = _ratings
            .Select(kv => (Title: kv.Key, Avg: kv.Value.Average()))
            .OrderByDescending(t => t.Avg)
            .First();
        return (kvp.Title, kvp.Avg);
    }

    public async Task<string> GenerateFeedbackReportAsync()
    {
        await Task.Delay(200);
        var lines = new List<string>();
        foreach (var kv in _ratings)
            lines.Add($"- {kv.Key}: Avg {kv.Value.Average():0.0}");
        return string.Join('\n', lines);
    }
}