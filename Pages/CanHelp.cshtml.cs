using System.Text.Json;
using System.Net.Http;
using System.Net;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class CanHelpModel : PageModel
{
    public List<MissingCanHelpItem> Items { get; set; } = new();
    public int Count { get; set; }

    private readonly IApiClient _apiClient;
    private readonly ILogger<CanHelpModel> _logger;

    public CanHelpModel(IApiClient apiClient, ILogger<CanHelpModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        try
        {
            var data = await _apiClient.GetFromJsonAsync<MissingCanHelpResponse>("/entries/helpneeded/cars", new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (data != null)
            {
                Items = data.Items ?? new();
                Count = data.Count;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch CanHelp data");
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout fetching CanHelp data");
        }
    }
}
