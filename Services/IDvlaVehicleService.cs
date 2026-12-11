using App_FrontEnd.Models;

namespace App_FrontEnd.Services
{
    /// <summary>
    /// Service for querying the DVLA Vehicle Enquiry Service API.
    /// </summary>
    public interface IDvlaVehicleService
    {
        /// <summary>
        /// Looks up a vehicle by VRM (Vehicle Registration Mark).
        /// </summary>
        /// <param name="vrm">The VRM to look up (spaces and non-alphanumeric chars will be stripped).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Lookup result with vehicle data or error details.</returns>
        Task<DvlaLookupResult> LookupWithResultAsync(string vrm, CancellationToken ct = default);

        /// <summary>
        /// Normalizes a VRM by removing spaces and non-alphanumeric characters, converting to uppercase.
        /// </summary>
        /// <param name="vrm">Raw VRM input (e.g., "WJ53 DHC", "LTE 591P").</param>
        /// <returns>Normalized VRM (e.g., "WJ53DHC", "LTE591P").</returns>
        static string NormalizeVrm(string vrm)
        {
            if (string.IsNullOrWhiteSpace(vrm))
                return string.Empty;

            // Remove all non-alphanumeric characters and convert to uppercase
            return new string(vrm.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        }
    }
}
