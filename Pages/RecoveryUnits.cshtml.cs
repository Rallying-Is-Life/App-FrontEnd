using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Models;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class RecoveryUnitsModel : PageModel
{
    public List<UnitItem> Units { get; set; } = new();
    public PagerModel Pager { get; set; } = new();
    public string SearchQuery { get; set; } = "";
    private readonly IApiClient _apiClient;
    private readonly ILogger<RecoveryUnitsModel> _logger;

    public RecoveryUnitsModel(IApiClient apiClient, ILogger<RecoveryUnitsModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync([FromQuery] string? q = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        SearchQuery = q ?? "";

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        try
        {
            // Get total count
            var countPath = $"recovery?countOnly=true{(string.IsNullOrEmpty(q) ? "" : $"&q={Uri.EscapeDataString(q)}")}";
            var countResp = await _apiClient.GetFromJsonAsync<CountResp>(countPath);
            var totalCount = countResp?.count ?? 0;

            // Get paged items - API returns {count, items}
            var itemsPath = $"recovery?page={page}&pageSize={pageSize}{(string.IsNullOrEmpty(q) ? "" : $"&q={Uri.EscapeDataString(q)}")}";
            var pagedResp = await _apiClient.GetFromJsonAsync<PagedResponse<UnitItem>>(itemsPath);
            Units = pagedResp?.items ?? new List<UnitItem>();

            // Filtered count is the total count when searching, otherwise null (same as total)
            var filteredCount = string.IsNullOrEmpty(SearchQuery) ? (int?)null : totalCount;

            Pager = new PagerModel
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                FilteredCount = filteredCount,
                SearchQuery = SearchQuery,
                PageName = "RecoveryUnits"
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load recovery units list");
            Units = new();
            Pager = new PagerModel { Page = page, PageSize = pageSize, TotalCount = 0, SearchQuery = SearchQuery, PageName = "RecoveryUnits" };
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading recovery units list");
            Units = new();
            Pager = new PagerModel { Page = page, PageSize = pageSize, TotalCount = 0, SearchQuery = SearchQuery, PageName = "RecoveryUnits" };
        }
    }
}
