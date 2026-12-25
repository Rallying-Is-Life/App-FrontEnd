using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Linq;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class RallyProfile : PageModel
{
    public string RallyName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public DateTime? EndDate { get; set; }
    public double LengthKm { get; set; }
    public int StageCount { get; set; }
    public int EntryCount { get; set; }
    public int FinishCount { get; set; }
    public int RetireCount { get; set; }
    public string Website { get; set; } = string.Empty;
    public List<StageInfo> Stages { get; set; } = new();
    public string? Country { get; set; }
    public string? Region { get; set; }
    public string? CountryDisplay
    {
        get
        {
            if (!string.Equals(Country, "GB", StringComparison.OrdinalIgnoreCase))
                return Country;

            if (string.IsNullOrWhiteSpace(Region))
                return "GB";

            return Region.Trim().ToLowerInvariant() switch
            {
                "england" => "England",
                "scot" or "scotland" => "Scotland",
                "wales" => "Wales",
                "n.ireland" or "northern ireland" or "ni" => "Northern Ireland",
                _ => Region.Trim()
            };
        }
    }
    public string? FlagCode { get; set; }
    public string? LogoUrl { get; set; }
    public string RallyRowKey { get; set; } = string.Empty;

    private readonly IApiClient _apiClient;
    private readonly ILogger<RallyProfile> _logger;

    public RallyProfile(IApiClient apiClient, ILogger<RallyProfile> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        var id = Request.Query["id"].ToString();
        if (!string.IsNullOrEmpty(id))
        {
            try
            {
                var data = await _apiClient.GetFromJsonAsync<RallyProfileItem>($"/profiles/rally?id={id}");
                if (data != null)
                {
                    RallyName = data.RallyName;
                    EventDate = data.EventDate;
                    EndDate = data.EndDate;
                    LogoUrl = data.LogoUrl;
                    LengthKm = data.LengthKm;
                    StageCount = data.StageCount;
                    EntryCount = data.EntryCount;
                    FinishCount = data.FinishCount;
                    RetireCount = data.RetireCount;
                    Website = data.Website ?? "";
                    Stages = data.Stages ?? new();
                    Country = data.Country;
                    Region = data.Region;
                    FlagCode = data.FlagCode;
                    RallyRowKey = data.RallyRowKey;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to load rally profile {Id}", id);
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                _logger.LogError(ex, "Timeout loading rally profile {Id}", id);
            }

            if (!Stages.Any() && !string.IsNullOrEmpty(id))
            {
                try
                {
                    var stages = await _apiClient.GetFromJsonAsync<List<StageInfo>>($"/profiles/rally/stages?id={id}");
                    if (stages != null) Stages = stages;
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError(ex, "Failed to load stages for rally {Id}", id);
                }
                catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
                {
                    _logger.LogError(ex, "Timeout loading stages for rally {Id}", id);
                }
            }

            // Fetch finish/retire counts from leaderboard endpoints
            try
            {
                var lbData = await _apiClient.GetFromJsonAsync<LeaderboardResponse>($"/leaderboard?id={id}");
                if (lbData != null)
                {
                    FinishCount = lbData.Items?.Count(x => string.Equals(x.Status, "Finished", StringComparison.OrdinalIgnoreCase)) ?? 0;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to load leaderboard for rally {Id}", id);
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                _logger.LogError(ex, "Timeout loading leaderboard for rally {Id}", id);
            }

            try
            {
                var retData = await _apiClient.GetFromJsonAsync<RetirementsResponse>($"/leaderboard/retirements?id={id}");
                if (retData != null)
                {
                    RetireCount = retData.Count;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to load retirements for rally {Id}", id);
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                _logger.LogError(ex, "Timeout loading retirements for rally {Id}", id);
            }
        }
    }
}
