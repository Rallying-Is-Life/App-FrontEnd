using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.Resource;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using App_FrontEnd.Helpers;

namespace App_FrontEnd.Pages;

[Authorize]
[AuthorizeForScopes(ScopeKeySection = "DownstreamApi:Scopes")]
public class UserProfile : PageModel
{
    private readonly ITokenAcquisition _tokenAcquisition;
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;

    public string FirstName { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string NicknamePosition { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string EntraOid { get; set; } = string.Empty;
    public string CompetitorLicense { get; set; } = string.Empty;
    public string MarshalLicense { get; set; } = string.Empty;
    public string FlagCode { get; set; } = string.Empty;
    public string FlagUrl => FlagHelper.GetFlagUrl(FlagCode);
    public string PersonRowKey { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public string SuccessMessage { get; set; } = string.Empty;

    public SelectList Countries { get; set; } = new SelectList(new List<CountryItem>(), "Code", "Name");
    public SelectList Regions { get; set; } = new SelectList(new List<string>());

    public UserProfile(ITokenAcquisition tokenAcquisition, IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _tokenAcquisition = tokenAcquisition;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
    }

    public async Task OnGetAsync()
    {
        await LoadReferenceDataAsync();
        await LoadProfileAsync();
    }

    public async Task<IActionResult> OnPostAsync(string firstName, string surname, string country, string region, string nickname, string nicknamePosition)
    {
        await LoadReferenceDataAsync();

        var baseUrl = _configuration["ApiBaseUrl"]!;
        var scopes = GetScopes("Write");

        try
        {
            var token = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes, authenticationScheme: "OpenIdConnect");
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var request = new
            {
                FirstName = firstName,
                Surname = surname,
                Country = country,
                Region = region,
                Nickname = nickname,
                NicknamePosition = nicknamePosition
            };

            var response = await client.PatchAsJsonAsync($"{baseUrl}/api/userprofile", request);

            if (response.IsSuccessStatusCode)
            {
                SuccessMessage = "Profile updated successfully.";
                await LoadProfileAsync();
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                ErrorMessage = $"Failed to update profile: {response.StatusCode} - {errorContent}";
            }
        }
        catch (MicrosoftIdentityWebChallengeUserException)
        {
            // Consent/conditional access required - re-throw to let the consent handler process it
            throw;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error updating profile: {ex.Message}";
        }

        return Page();
    }

    private string[] GetScopes(string operation)
    {
        var requestedScope = $"Api.{operation}";
        var configuredScopes = _configuration.GetSection("DownstreamApi:Scopes")
            .GetChildren()
            .Select(scope => scope.Value)
            .Where(scope => !string.IsNullOrWhiteSpace(scope))
            .Cast<string>();
        var scope = configuredScopes.FirstOrDefault(candidate =>
            candidate.Equals(requestedScope, StringComparison.OrdinalIgnoreCase) ||
            candidate.EndsWith($"/{requestedScope}", StringComparison.OrdinalIgnoreCase));

        if (scope is null)
        {
            throw new InvalidOperationException(
                $"DownstreamApiScopes must include the API scope '{requestedScope}' (for example, api://<API application ID>/{requestedScope}).");
        }

        return new[] { scope };
    }

    private async Task LoadReferenceDataAsync()
    {
        var baseUrl = _configuration["ApiBaseUrl"]!;
        var scopes = GetScopes("Read");

        try
        {
            var token = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes, authenticationScheme: "OpenIdConnect");
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var countryList = new List<CountryItem>
            {
                new() { Code = "GB", Name = "United Kingdom" },
                new() { Code = "IE", Name = "Ireland" },
                new() { Code = "FR", Name = "France" },
                new() { Code = "DE", Name = "Germany" },
                new() { Code = "ES", Name = "Spain" },
                new() { Code = "IT", Name = "Italy" },
                new() { Code = "BE", Name = "Belgium" },
                new() { Code = "NL", Name = "Netherlands" },
                new() { Code = "FI", Name = "Finland" },
                new() { Code = "SE", Name = "Sweden" },
                new() { Code = "NO", Name = "Norway" },
                new() { Code = "DK", Name = "Denmark" },
                new() { Code = "AT", Name = "Austria" },
                new() { Code = "CH", Name = "Switzerland" },
                new() { Code = "PL", Name = "Poland" },
                new() { Code = "CZ", Name = "Czech Republic" },
                new() { Code = "US", Name = "United States" },
                new() { Code = "CA", Name = "Canada" },
                new() { Code = "AU", Name = "Australia" },
                new() { Code = "NZ", Name = "New Zealand" }
            }.OrderBy(c => c.Name).ToList();

            Countries = new SelectList(countryList, "Code", "Name");
            Regions = new SelectList(new List<string> { "England", "Scotland", "Wales", "Northern Ireland" });
        }
        catch (MicrosoftIdentityWebChallengeUserException)
        {
            // Consent required - re-throw to let the consent handler process it
            throw;
        }
        catch
        {
            Countries = new SelectList(new List<CountryItem> { new() { Code = "GB", Name = "United Kingdom" } }, "Code", "Name");
            Regions = new SelectList(new List<string> { "England", "Scotland", "Wales", "Northern Ireland" });
        }
    }

    private async Task LoadProfileAsync()
    {
        var baseUrl = _configuration["ApiBaseUrl"]!;
        var scopes = GetScopes("Read");

        try
        {
            var token = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes, authenticationScheme: "OpenIdConnect");
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{baseUrl}/api/userprofile");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<UserProfileApiResponse>();
                if (data != null)
                {
                    PersonRowKey = data.personRowKey;
                    FirstName = data.firstName;
                    Surname = data.surname;
                    Nickname = data.nickname;
                    NicknamePosition = data.nicknamePosition;
                    DisplayName = data.displayName;
                    Country = data.country;
                    Region = data.region;
                    EntraOid = data.entraOid;
                    CompetitorLicense = data.competitorLicense;
                    MarshalLicense = data.marshalLicense;
                    FlagCode = data.flagCode;
                }
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var authChallenge = string.Join(", ", response.Headers.WwwAuthenticate.Select(value => value.ToString()));
                var details = new List<string>();
                if (!string.IsNullOrWhiteSpace(errorContent))
                {
                    details.Add(errorContent);
                }
                if (!string.IsNullOrWhiteSpace(authChallenge))
                {
                    details.Add($"WWW-Authenticate: {authChallenge}");
                }

                ErrorMessage = $"Failed to load profile: {(int)response.StatusCode} {response.StatusCode}" +
                    (details.Count > 0 ? $" - {string.Join("; ", details)}" : "");
            }
        }
        catch (MicrosoftIdentityWebChallengeUserException)
        {
            // Consent required - re-throw to let the consent handler process it
            throw;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading profile: {ex.Message}";
        }
    }

    public class CountryItem
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class UserProfileApiResponse
    {
        public string personRowKey { get; set; } = "";
        public string firstName { get; set; } = "";
        public string surname { get; set; } = "";
        public string nickname { get; set; } = "";
        public string nicknamePosition { get; set; } = "";
        public string displayName { get; set; } = "";
        public string country { get; set; } = "";
        public string region { get; set; } = "";
        public string entraOid { get; set; } = "";
        public string competitorLicense { get; set; } = "";
        public string marshalLicense { get; set; } = "";
        public string flagCode { get; set; } = "";
    }
}
