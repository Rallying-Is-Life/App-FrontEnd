using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System;
using App_FrontEnd.Helpers;

namespace RallyingIsLife.Pages
{
    public class RallyItem
    {
        public int Year { get; set; }
        public string EventName { get; set; } = "";
        public string RowKey { get; set; } = "";
        public double CompetitiveDistanceKm { get; set; }
        public string DistanceUnit { get; set; } = "";
        public string FormattedDistance => DistanceUnits.Format(CompetitiveDistanceKm, DistanceUnit);
        public string? Country { get; set; }
        public string? Region { get; set; }
        public string? FlagCode { get; set; }
    }

    public class RalliesModel : PageModel
    {
        public System.Collections.Generic.List<RallyItem> Rallies { get; set; } = new();
        public int Page { get; set; } = 1;

        [BindProperty(SupportsGet = true, Name = "page")]
        public int PageParam { get; set; }

        private readonly IConfiguration _configuration;

        public RalliesModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task OnGetAsync()
        {
            int qPage = 1;
            int.TryParse(Request.Query["page"], out qPage);
            Page = (PageParam > 0 ? PageParam : (qPage > 0 ? qPage : 1));

            var baseUrl = _configuration["ApiBaseUrl"]!;
            using var c = new HttpClient();
            c.BaseAddress = new Uri(baseUrl + "/");
            Rallies = await c.GetFromJsonAsync<System.Collections.Generic.List<RallyItem>>($"rallies?page={Page}&size=20") ?? new();
        }
    }
}