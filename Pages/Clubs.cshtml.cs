using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using App_FrontEnd.Models;

namespace App_FrontEnd.Pages;

public class ClubsModel : PageModel
{
    public List<ClubItem> Clubs { get; set; } = new();
    private readonly IConfiguration _configuration;

    public ClubsModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync()
    {
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");
        Clubs = await client.GetFromJsonAsync<List<ClubItem>>("clubs?page=1&pageSize=20") ?? new List<ClubItem>();
    }
}