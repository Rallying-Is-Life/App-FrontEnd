using Microsoft.Extensions.Configuration;
using System.Text;
using System.Globalization;

namespace App_FrontEnd.Helpers
{
    /// <summary>
    /// Helper for generating car manufacturer logo URLs from the configured CDN base URL.
    /// Uses AzureStoragePublicBaseUrl (e.g., https://media.loverallying.uk or https://dev-media.loverallying.uk)
    /// with /mfrlogo/{make}.png path.
    /// </summary>
    public static class CarLogoHelper
    {
        private static string? _baseUrl;

        /// <summary>
        /// Initializes the helper with the configuration. Call once at startup.
        /// </summary>
        public static void Initialize(IConfiguration configuration)
        {
            var publicBaseUrl = configuration["AzureStoragePublicBaseUrl"]
                                ?? Environment.GetEnvironmentVariable("AzureStoragePublicBaseUrl");
            if (!string.IsNullOrEmpty(publicBaseUrl))
            {
                _baseUrl = publicBaseUrl.TrimEnd('/') + "/mfrlogo";
            }
        }

        /// <summary>
        /// Gets the full CDN URL for a car manufacturer logo (e.g., "Ford", "Alfa Romeo").
        /// Returns empty string if make is null/empty or helper not initialized.
        /// </summary>
        public static string GetLogoUrl(string? make)
        {
            if (string.IsNullOrEmpty(make) || string.IsNullOrEmpty(_baseUrl))
                return string.Empty;

            return $"{_baseUrl}/{LogoKey(make)}.png";
        }

        /// <summary>
        /// Normalizes a manufacturer name to a logo key (lowercase, no diacritics, no spaces).
        /// Example: "Alfa Romeo" -> "alfaromeo"
        /// </summary>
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

        /// <summary>
        /// Checks if the logo helper is configured and ready to use.
        /// </summary>
        public static bool IsConfigured => !string.IsNullOrEmpty(_baseUrl);
    }
}
