using App_FrontEnd.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class Leaderboard : PageModel
{
    public string RallyRowKey { get; set; } = string.Empty;
    public string RallyName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string? ClassId { get; set; }
    public List<LeaderboardItem> Entries { get; set; } = new();
    public int TotalCount { get; set; }

    private readonly IApiClient _apiClient;
    private readonly ILogger<Leaderboard> _logger;

    public Leaderboard(IApiClient apiClient, ILogger<Leaderboard> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        RallyRowKey = Request.Query["id"].ToString();
        ClassId = Request.Query["classId"].ToString();

        if (string.IsNullOrEmpty(RallyRowKey))
            return;

        try
        {
            // Get rally profile for name/date
            var rally = await _apiClient.GetFromJsonAsync<RallyProfileItem>($"/profiles/rally?id={RallyRowKey}");
            if (rally != null)
            {
                RallyName = rally.RallyName;
                EventDate = rally.EventDate;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load rally profile for leaderboard {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading rally profile for leaderboard {RallyRowKey}", RallyRowKey);
        }

        // Get leaderboard data
        try
        {
            var url = $"/leaderboard?id={RallyRowKey}" + ClassFilterUrl.QueryFragment(ClassId);

            var data = await _apiClient.GetFromJsonAsync<LeaderboardResponse>(url);
            if (data != null)
            {
                Entries = data.Items ?? new();
                TotalCount = data.Count;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load leaderboard for rally {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading leaderboard for rally {RallyRowKey}", RallyRowKey);
        }
    }

    public string FormatTime(double? totalSeconds)
    {
        if (!totalSeconds.HasValue) return "—";
        var ts = TimeSpan.FromSeconds(totalSeconds.Value);
        if (ts.TotalHours >= 1)
            return $"{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
        return $"{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
    }

    public string FormatGap(double? gapSeconds)
    {
        if (!gapSeconds.HasValue) return "—";
        if (gapSeconds.Value == 0) return "+00:00.000".TrimEnd('0').TrimEnd('.');
        var ts = TimeSpan.FromSeconds(gapSeconds.Value);
        if (ts.TotalHours >= 1)
            return $"+{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
        return $"+{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
    }

    public string FormatPosition(int? position, List<LeaderboardItem> entries)
    {
        if (!position.HasValue) return "—";
        var pos = position.Value;
        // A position shared by more than one entry is a tie — show "=3" style
        var count = entries.Count(e => e.OverallPosition == pos);
        return count > 1 ? $"={pos}" : pos.ToString();
    }

    public string FormatClassPosition(int? classPosition, string raceClass, List<LeaderboardItem> entries)
    {
        if (!classPosition.HasValue) return "—";
        var pos = classPosition.Value;
        // Tie within this class: same class position shared by more than one entry of the same class
        var count = entries.Count(e =>
            string.Equals(e.RaceClass, raceClass, StringComparison.OrdinalIgnoreCase) &&
            e.ClassPosition == pos);
        return count > 1 ? $"={pos}" : pos.ToString();
    }
}
