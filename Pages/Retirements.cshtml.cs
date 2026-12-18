using App_FrontEnd.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class Retirements : PageModel
{
    public string RallyRowKey { get; set; } = string.Empty;
    public string RallyName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string? ClassId { get; set; }
    public List<RetirementItem> Entries { get; set; } = new();
    public int TotalCount { get; set; }

    private readonly IApiClient _apiClient;
    private readonly ILogger<Retirements> _logger;

    public Retirements(IApiClient apiClient, ILogger<Retirements> logger)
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
            _logger.LogError(ex, "Failed to load rally profile for retirements {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading rally profile for retirements {RallyRowKey}", RallyRowKey);
        }

        // Get retirements data
        try
        {
            var url = $"/leaderboard/retirements?id={RallyRowKey}" + ClassFilterUrl.QueryFragment(ClassId);

            var data = await _apiClient.GetFromJsonAsync<RetirementsResponse>(url);
            if (data != null)
            {
                Entries = data.Items ?? new();
                TotalCount = data.Count;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load retirements for rally {RallyRowKey}", RallyRowKey);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading retirements for rally {RallyRowKey}", RallyRowKey);
        }
    }
}
