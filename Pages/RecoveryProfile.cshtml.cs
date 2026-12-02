using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace App_FrontEnd.Pages;

public class RecoveryProfile : PageModel
{
    public string Name { get; set; } = "";
    public string? Website { get; set; }
    public string RowKey { get; set; } = "";
    public List<RecoveryEvent> Events { get; set; } = new();
    private readonly IConfiguration _configuration;

    public RecoveryProfile(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync()
    {
        var id = Request.Query["id"].ToString();
        RowKey = id;
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var c = new HttpClient();
        c.BaseAddress = new Uri(baseUrl + "/");
        var data = await c.GetFromJsonAsync<RecoveryResp>($"/profiles/recovery?id={id}");
        if (data != null)
        {
            Name = data.name ?? "";
            Website = data.website;
            Events = data.events ?? new();
        }
    }

    public class RecoveryEvent
    {
        public string? pointType { get; set; }
        public int? stageNumber { get; set; }
        public int? year { get; set; }
        public string? eventName { get; set; }
        public string? stageName { get; set; }
    }

    public class RecoveryResp
    {
        public string? name { get; set; }
        public string? website { get; set; }
        public List<RecoveryEvent>? events { get; set; }
    }
}