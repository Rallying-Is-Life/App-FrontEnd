using App_FrontEnd.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class StageClassification : PageModel
{
    public string RallyRowKey { get; set; } = string.Empty;
    public string RallyName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public List<StageSelectorItem> StageList { get; set; } = new();
    public int? SelectedStageSeq { get; set; }
    public string? SelectedStageName { get; set; }
    public string? ClassId { get; set; }
    public List<StageClassificationItem> Entries { get; set; } = new();
    public StageInfo? SelectedStageInfo { get; set; }

    private readonly IApiClient _apiClient;
    private readonly ILogger<StageClassification> _logger;

    public StageClassification(IApiClient apiClient, ILogger<StageClassification> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        RallyRowKey = Request.Query["id"].ToString();
        var stageSeqStr = Request.Query["stageSeq"].ToString();
        ClassId = Request.Query["classId"].ToString();

        if (string.IsNullOrEmpty(RallyRowKey))
            return;

        if (int.TryParse(stageSeqStr, out var seq))
            SelectedStageSeq = seq;

        // Get rally profile for name/date
        try
        {
            var rally = await _apiClient.GetFromJsonAsync<RallyProfileItem>($"/profiles/rally?id={RallyRowKey}");
            if (rally != null)
            {
                RallyName = rally.RallyName;
                EventDate = rally.EventDate;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load rally profile for stage classification {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading rally profile for stage classification {RallyRowKey}", RallyRowKey);
        }

        // Get stage list for dropdown
        try
        {
            var stages = await _apiClient.GetFromJsonAsync<List<StageInfo>>($"/profiles/rally/stages?id={RallyRowKey}");
            if (stages != null)
            {
                StageList = stages.Select(s => new StageSelectorItem
                {
                    StageNumber = s.StageNumber,
                    StageName = s.StageName
                }).ToList();
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load stage list for rally {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading stage list for rally {RallyRowKey}", RallyRowKey);
        }

        // Get stage details for selected stage (for Bogey/Max times)
        if (SelectedStageSeq.HasValue)
        {
            try
            {
                var stages = await _apiClient.GetFromJsonAsync<List<StageInfo>>($"/profiles/rally/stages?id={RallyRowKey}");
                if (stages != null)
                {
                    SelectedStageInfo = stages.FirstOrDefault(s => s.StageNumber == SelectedStageSeq.Value);
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to load stage info for rally {RallyRowKey} stage {StageSeq}", RallyRowKey, SelectedStageSeq);
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                _logger.LogError(ex, "Timeout loading stage info for rally {RallyRowKey} stage {StageSeq}", RallyRowKey, SelectedStageSeq);
            }

            // Get stage classification if stage selected
            try
            {
                var url = $"/leaderboard/stage?id={RallyRowKey}&stageSeq={SelectedStageSeq.Value}" + ClassFilterUrl.QueryFragment(ClassId);

                var data = await _apiClient.GetFromJsonAsync<StageClassificationResponse>(url);
                if (data != null)
                {
                    Entries = data.Items ?? new();
                    SelectedStageName = data.StageName;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to load stage classification for rally {RallyRowKey} stage {StageSeq}", RallyRowKey, SelectedStageSeq);
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                _logger.LogError(ex, "Timeout loading stage classification for rally {RallyRowKey} stage {StageSeq}", RallyRowKey, SelectedStageSeq);
            }
        }
    }

    public string FormatTime(double? seconds)
    {
        if (!seconds.HasValue) return "—";
        var ts = TimeSpan.FromSeconds(seconds.Value);
        if (ts.TotalHours >= 1)
            return $"{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
        return $"{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}".TrimEnd('0').TrimEnd('.');
    }

    public string GetTrophyEmoji(int position)
    {
        return position switch
        {
            1 => " 🥇",
            2 => " 🥈",
            3 => " 🥉",
            _ => ""
        };
    }
}
