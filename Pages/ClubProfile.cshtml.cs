using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace App_FrontEnd.Pages;

public class ClubProfile : PageModel
{
    public string ClubName { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }
    public List<ClubRally> Rallies { get; set; } = new();
    private readonly IConfiguration _configuration;

    public ClubProfile(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync()
    {
        var id = Request.Query["id"].ToString();
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var c = new HttpClient();
        c.BaseAddress = new Uri(baseUrl + "/");
        var data = await c.GetFromJsonAsync<ClubProfileApiResponse>($"/profiles/club?id={id}");
        if (data != null) 
        { 
            ClubName = data.clubName; 
            Website = data.website; 
            LogoUrl = data.logoUrl; 
            Rallies = data.rallies ?? new(); 
        }
    }

    public class ClubRally { public string rallyName { get; set; } = ""; public int year { get; set; } public string rallyRowKey { get; set; } = ""; }
    public class ClubProfileApiResponse { public string clubName { get; set; } = ""; public string? website { get; set; } public string? logoUrl { get; set; } public List<ClubRally>? rallies { get; set; } }
}