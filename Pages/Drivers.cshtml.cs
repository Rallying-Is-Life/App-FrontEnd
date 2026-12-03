using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using App_FrontEnd.Helpers;

namespace App_FrontEnd.Pages;

public class DriversModel : PageModel
{
    public List<PersonItem> People { get; set; } = new();
    private readonly IConfiguration _configuration;

    public DriversModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync(string q = null)
    {
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");
        var resp = await client.GetFromJsonAsync<PeopleResp>($"people?type=driver{(q != null ? $"&q={q}" : "")}") ?? new();
        People = resp?.items ?? new();
    }
}

public class PersonItem 
{ 
    public string personRowKey { get; set; } 
    public string firstName { get; set; } 
    public string surname { get; set; } 
    public string nationality { get; set; } 
    public string flagCode { get; set; } 
    public int eventCount { get; set; }
    public string FlagUrl => FlagHelper.GetFlagUrl(flagCode);
}

public class PeopleResp 
{ 
    public List<PersonItem> items { get; set; } 
}