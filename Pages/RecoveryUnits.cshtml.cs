using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using App_FrontEnd.Models;

namespace App_FrontEnd.Pages;

public class RecoveryUnitsModel : PageModel
{
    public List<UnitItem> Units { get; set; } = new();
    private readonly IConfiguration _configuration;

    public RecoveryUnitsModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync(int page = 1)
    {
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");
        Units = await client.GetFromJsonAsync<List<UnitItem>>($"recovery?page={page}") ?? new List<UnitItem>();
    }
}