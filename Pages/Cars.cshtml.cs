using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Globalization;

namespace App_FrontEnd.Pages;

class CountResp { public int count { get; set; } }

public class CarsModel : PageModel 
{
    public static string LogoKey(string make) 
    {
        if (string.IsNullOrEmpty(make)) return "";
        var normalized = make.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized) 
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
    }

    public List<CarItem> Cars { get; set; } = new();
    public int Page { get; set; } = 1;

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageParam { get; set; } = 1;

    public int TotalCount { get; set; } = 0;

    private readonly IConfiguration _configuration;

    public CarsModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync() 
    {
        int qPage = 1;
        int.TryParse(Request.Query["p"], out qPage);
        Page = (PageParam > 0 ? PageParam : (qPage > 0 ? qPage : 1));
        if (Page < 1) Page = 1;

        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");
        
        var url = $"cars?page={Page}&pageSize=20";
        if (!string.IsNullOrWhiteSpace(Request.Query["q"])) 
            url += $"&q={Uri.EscapeDataString(Request.Query["q"])}";

        var countUrl = "cars?countOnly=true";
        if (!string.IsNullOrWhiteSpace(Request.Query["q"])) 
            countUrl += $"&q={Uri.EscapeDataString(Request.Query["q"])}";

        var countRespRaw = await client.GetAsync(countUrl);
        var countJson = await countRespRaw.Content.ReadAsStringAsync();
        var countObj = System.Text.Json.JsonSerializer.Deserialize<CountResp>(countJson, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        TotalCount = countObj?.count ?? 0;

        Cars = await client.GetFromJsonAsync<List<CarItem>>(url) ?? new List<CarItem>();
    }
}