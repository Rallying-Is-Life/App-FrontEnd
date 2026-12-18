using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using App_FrontEnd.Helpers;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class PersonProfile : PageModel
{
    public string FirstName { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string NicknamePosition { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string FlagCode { get; set; } = string.Empty;
    public string FlagUrl => FlagHelper.GetFlagUrl(FlagCode);
    public List<PersonEvent> Events { get; set; } = new();

    private readonly IApiClient _apiClient;
    private readonly ILogger<PersonProfile> _logger;

    public PersonProfile(IApiClient apiClient, ILogger<PersonProfile> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        var id = Request.Query["id"].ToString();
        try
        {
            var data = await _apiClient.GetFromJsonAsync<PersonProfileApiResponse>($"/profiles/person?id={id}");
            if (data != null)
            {
                FirstName = data.firstName;
                Surname = data.surname;
                Nickname = data.nickname;
                NicknamePosition = data.nicknamePosition;
                DisplayName = data.displayName;
                Nationality = data.nationality;
                FlagCode = data.flagCode;
                Events = data.events ?? new();
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load person profile {Id}", id);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout loading person profile {Id}", id);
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
        public string nickname { get; set; } = "";
        public string nicknamePosition { get; set; } = "";
        public string displayName { get; set; } = "";
        public string nationality { get; set; } = "";
        public string flagCode { get; set; } = "";
        public List<PersonEvent> events { get; set; } = new();
    }
}
