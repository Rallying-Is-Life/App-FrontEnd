using Microsoft.Extensions.Configuration;

namespace App_FrontEnd.Helpers
{
    /// <summary>
    /// Helper for generating site logo URLs from the configured CDN base URL.
    /// Uses AzureStoragePublicBaseUrl (e.g., https://media.loverallying.uk or https://dev-media.loverallying.uk)
    /// with /assets/loverallying.svg path.
    /// </summary>
    public static class SiteLogoHelper
    {
        private static string? _baseUrl;

        /// <summary>
        /// Initializes the helper with the configuration. Call once at startup.
        /// </summary>
        public static void Initialize(IConfiguration configuration)
        {
            var baseUrl = configuration["AzureStoragePublicBaseUrl"]
                          ?? Environment.GetEnvironmentVariable("AzureStoragePublicBaseUrl");
            if (!string.IsNullOrEmpty(baseUrl))
            {
                _baseUrl = baseUrl.TrimEnd('/');
            }
        }

        /// <summary>
        /// Gets the full CDN URL for the site logo.
        /// Returns empty string if helper not initialized.
        /// </summary>
        public static string GetLogoUrl()
        {
            if (string.IsNullOrEmpty(_baseUrl))
                return string.Empty;

            return $"{_baseUrl}/assets/loverallying.svg";
        }

        /// <summary>
        /// Gets the full CDN URL for the site favicon.
        /// Returns empty string if helper not initialized.
        /// </summary>
        public static string GetFaviconUrl()
        {
            return GetLogoUrl(); // Same SVG file used for both logo and favicon
        }

        /// <summary>
        /// Checks if the logo helper is configured and ready to use.
        /// </summary>
        public static bool IsConfigured => !string.IsNullOrEmpty(_baseUrl);
    }
}