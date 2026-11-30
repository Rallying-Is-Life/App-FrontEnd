using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;

namespace App_FrontEnd.Pages;

public class CoDriversModel : PageModel
{
    public List<PersonItem> People { get; set; } = new();
    private readonly IConfiguration _configuration;

    public CoDriversModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync(string q = null)
    {
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");
        var resp = await client.GetFromJsonAsync<PeopleResp>($"people?type=co-driver{(q != null ? $"&q={q}" : "")}") ?? new();
        People = resp?.items ?? new();
    }
}