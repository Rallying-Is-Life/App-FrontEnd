using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Helpers;
using App_FrontEnd.Models;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class RallyItem
{
    public int Year { get; set; }
    public string EventName { get; set; } = "";
    public string RowKey { get; set; } = "";
    public double CompetitiveDistanceKm { get; set; }
    public string DistanceUnit { get; set; } = "";
    public string FormattedDistance => DistanceUnits.Format(CompetitiveDistanceKm, DistanceUnit);
    public string? Country { get; set; }
    public string? Region { get; set; }
    public string? FlagCode { get; set; }
}

public class RalliesModel : PageModel
{
    public List<RallyItem> Rallies { get; set; } = new();
    public PagerModel Pager { get; set; } = new();
    public string SearchQuery { get; set; } = "";

    [BindProperty(SupportsGet = true, Name = "q")]
    public string? SearchQueryParam { get; set; }

    private readonly IApiClient _apiClient;
    private readonly ILogger<RalliesModel> _logger;

    public RalliesModel(IApiClient apiClient, ILogger<RalliesModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync(
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        SearchQuery = q ?? SearchQueryParam ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        try
        {
            // Get total count
            var countPath = $"rallies?countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}";
            var countResp = await _apiClient.GetFromJsonAsync<CountResp>(countPath);
            var totalCount = countResp?.count ?? 0;

            // Get paged items - API returns {count, items}
            var itemsPath = $"rallies?page={page}&pageSize={pageSize}{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}";
            var pagedResp = await _apiClient.GetFromJsonAsync<PagedResponse<RallyItem>>(itemsPath);
            Rallies = pagedResp?.items ?? new List<RallyItem>();

            // Filtered count is the total count when searching, otherwise null (same as total)
            var filteredCount = string.IsNullOrEmpty(SearchQuery) ? (int?)null : totalCount;

            Pager = new PagerModel
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                FilteredCount = filteredCount,
                SearchQuery = SearchQuery,
                PageName = "Rallies"
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load rallies list");
            Rallies = new();
            Pager = new PagerModel { Page = page, PageSize = pageSize, TotalCount = 0, SearchQuery = SearchQuery, PageName = "Rallies" };
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading rallies list");
            Rallies = new();
            Pager = new PagerModel { Page = page, PageSize = pageSize, TotalCount = 0, SearchQuery = SearchQuery, PageName = "Rallies" };
        }
    }
}
