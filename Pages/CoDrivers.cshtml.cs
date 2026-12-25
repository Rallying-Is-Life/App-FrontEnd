using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Models;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class CoDriversModel : PageModel
{
    public List<PersonItem> People { get; set; } = new();
    public PagerModel Pager { get; set; } = new();
    public string SearchQuery { get; set; } = "";
    private readonly IApiClient _apiClient;
    private readonly ILogger<CoDriversModel> _logger;

    public CoDriversModel(IApiClient apiClient, ILogger<CoDriversModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync(
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        SearchQuery = q ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        try
        {
            // Get total count
            var countPath = $"people?type=co-driver&countOnly=true{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}";
            _logger.LogInformation("DEBUG CoDrivers countPath: {Path}", countPath);
            var countResp = await _apiClient.GetFromJsonAsync<CountResp>(countPath);
            var totalCount = countResp?.count ?? 0;
            _logger.LogInformation("DEBUG CoDrivers countResp count: {TotalCount}", totalCount);

            // Get paged items
            var itemsPath = $"people?type=co-driver&page={page}&pageSize={pageSize}{(string.IsNullOrEmpty(SearchQuery) ? "" : $"&q={Uri.EscapeDataString(SearchQuery)}")}";
            _logger.LogInformation("DEBUG CoDrivers itemsPath: {Path}", itemsPath);
            var resp = await _apiClient.GetFromJsonAsync<PeopleResp>(itemsPath) ?? new();
            People = resp?.items ?? new();
            _logger.LogInformation("DEBUG CoDrivers people count: {PeopleCount}", People.Count);

            // Filtered count is the total count when searching, otherwise null (same as total)
            var filteredCount = string.IsNullOrEmpty(SearchQuery) ? (int?)null : totalCount;

            Pager = new PagerModel
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                FilteredCount = filteredCount,
                SearchQuery = SearchQuery,
                PageName = "CoDrivers"
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load co-drivers list");
            People = new();
            Pager = new PagerModel { Page = page, PageSize = pageSize, TotalCount = 0, SearchQuery = SearchQuery, PageName = "CoDrivers" };
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading co-drivers list");
            People = new();
            Pager = new PagerModel { Page = page, PageSize = pageSize, TotalCount = 0, SearchQuery = SearchQuery, PageName = "CoDrivers" };
        }
    }
}
