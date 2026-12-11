namespace App_FrontEnd.Services
{
    /// <summary>
    /// Configuration options for the DVLA Vehicle Enquiry Service client.
    /// </summary>
    public class DvlaVehicleServiceOptions
    {
        /// <summary>
        /// API Key for authentication (stored in Key Vault, injected via App Service settings).
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// Base URL for the DVLA API endpoint.
        /// Dev: https://uat.driver-vehicle-licensing.api.gov.uk
        /// Prod: https://driver-vehicle-licensing.api.gov.uk
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// Maximum requests per second (DVLA default limit is 2 RPS).
        /// </summary>
        public int RateLimitRps { get; set; } = 2;

        /// <summary>
        /// HTTP timeout for DVLA API calls.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);
    }
}
