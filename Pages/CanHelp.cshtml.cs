using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace App_FrontEnd.Pages
{
    public class CanHelpModel : PageModel
    {
        public List<MissingCanHelpItem> Items { get; set; } = new();
        public int Count { get; set; }

        private readonly IConfiguration _configuration;

        public CanHelpModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task OnGetAsync()
        {
            var baseUrl = _configuration["ApiBaseUrl"]!;
            using var c = new HttpClient();
            c.BaseAddress = new Uri(baseUrl + "/");

            try
            {
                var data = await c.GetFromJsonAsync<MissingCanHelpResponse>("/helpneeded/cars");
                if (data != null)
                {
                    Items = data.Items ?? new();
                    Count = data.Count;
                }
            }
            catch (Exception ex)
            {
                var logger = HttpContext.RequestServices.GetRequiredService<ILogger<CanHelpModel>>();
                logger.LogError(ex, "Failed to fetch CanHelp data from {Url}", baseUrl);
            }
        }
    }
}
