using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace App_FrontEnd.Pages
{
    public class Retirements : PageModel
    {
        public string RallyRowKey { get; set; } = string.Empty;
        public string RallyName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? ClassId { get; set; }
        public List<RetirementItem> Entries { get; set; } = new();
        public int TotalCount { get; set; }

        private readonly IConfiguration _configuration;

        public Retirements(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task OnGetAsync()
        {
            RallyRowKey = Request.Query["id"].ToString();
            ClassId = Request.Query["classId"].ToString();

            if (string.IsNullOrEmpty(RallyRowKey))
                return;

            var baseUrl = _configuration["ApiBaseUrl"]!;
            using var c = new HttpClient();
            c.BaseAddress = new Uri(baseUrl + "/");

            // Get rally profile for name/date
            try
            {
                var rally = await c.GetFromJsonAsync<RallyProfileItem>($"/profiles/rally?id={RallyRowKey}");
                if (rally != null)
                {
                    RallyName = rally.RallyName;
                    EventDate = rally.EventDate;
                }
            }
            catch { }

            // Get retirements data
            try
            {
                var url = $"/leaderboard/retirements?id={RallyRowKey}";
                if (!string.IsNullOrEmpty(ClassId))
                    url += $"&classId={ClassId}";

                var data = await c.GetFromJsonAsync<RetirementsResponse>(url);
                if (data != null)
                {
                    Entries = data.Items ?? new();
                    TotalCount = data.Count;
                }
            }
            catch { }
        }
    }
}
