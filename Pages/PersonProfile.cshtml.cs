using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using App_FrontEnd.Helpers;

namespace App_FrontEnd.Pages;

public class PersonProfile : PageModel
{
    public string FirstName { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string FlagCode { get; set; } = string.Empty;
    public string FlagUrl => FlagHelper.GetFlagUrl(FlagCode);
    public List<PersonEvent> Events { get; set; } = new();
    private readonly IConfiguration _configuration;

    public PersonProfile(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync()
    {
        var id = Request.Query["id"].ToString();
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var c = new HttpClient();
        c.BaseAddress = new Uri(baseUrl + "/");
        var data = await c.GetFromJsonAsync<PersonProfileApiResponse>($"/profiles/person?id={id}");
        if (data != null)
        {
            FirstName = data.firstName;
            Surname = data.surname;
            Nationality = data.nationality;
            FlagCode = data.flagCode;
            Events = data.events ?? new();
        }
    }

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

    public class PersonEvent
    {
        public int year { get; set; }
        public string rallyName { get; set; } = "";
        public string rallyRowKey { get; set; } = "";
        public string role { get; set; } = "";
        public string partnerName { get; set; } = "";
        public string carMake { get; set; } = "";
        public string carModel { get; set; } = "";
        public string carVrm { get; set; } = "";
        public string status { get; set; } = "";
        public int? overallPosition { get; set; }
        public int? classPosition { get; set; }
    }

    public class PersonProfileApiResponse
    {
        public string personRowKey { get; set; } = "";
        public string firstName { get; set; } = "";
        public string surname { get; set; } = "";
        public string nationality { get; set; } = "";
        public string flagCode { get; set; } = "";
        public List<PersonEvent> events { get; set; } = new();
    }
}
