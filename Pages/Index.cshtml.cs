using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace RallyingIsLife.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public IndexModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string ApiBaseUrl { get; private set; } = "";

        public void OnGet()
        {
            ApiBaseUrl = _configuration["ApiBaseUrl"]?.TrimEnd('/') ?? "";
            ViewData["ApiBaseUrl"] = ApiBaseUrl;
        }
    }
}