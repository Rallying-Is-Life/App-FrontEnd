using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using App_FrontEnd.Models;

namespace App_FrontEnd.Services
{
    /// <summary>
    /// Implementation of DVLA Vehicle Enquiry Service client.
    /// </summary>
    public class DvlaVehicleService : IDvlaVehicleService
    {
        private readonly HttpClient _httpClient;
        private readonly DvlaVehicleServiceOptions _options;
        private readonly ILogger<DvlaVehicleService> _logger;
        private readonly SemaphoreSlim _rateLimitSemaphore;
        private readonly TimeSpan _minInterval;
        private static DateTime _lastRequestTime = DateTime.MinValue;

        public DvlaVehicleService(
            IHttpClientFactory httpClientFactory,
            IOptions<DvlaVehicleServiceOptions> options,
            ILogger<DvlaVehicleService> logger)
        {
            _httpClient = httpClientFactory?.CreateClient("Dvla") ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            // Rate limiting: ensure minimum interval between requests
            _minInterval = TimeSpan.FromMilliseconds(1000.0 / Math.Max(1, _options.RateLimitRps));
            _rateLimitSemaphore = new SemaphoreSlim(1, 1);
        }

        public async Task<DvlaLookupResult> LookupWithResultAsync(string vrm, CancellationToken ct = default)
        {
            var normalizedVrm = NormalizeVrm(vrm);

            if (string.IsNullOrWhiteSpace(normalizedVrm))
            {
                return DvlaLookupResult.Fail(DvlaErrorCode.InvalidFormat, "VRM cannot be empty");
            }

            // Basic UK VRM format validation (lenient - let DVLA be the authority)
            if (!IsPlausibleVrm(normalizedVrm))
            {
                _logger.LogWarning("DVLA lookup rejected: implausible VRM format {Vrm}", MaskVrm(normalizedVrm));
                return DvlaLookupResult.Fail(DvlaErrorCode.InvalidFormat, "Invalid registration number format");
            }

            // Rate limiting
            await _rateLimitSemaphore.WaitAsync(ct);
            try
            {
                var lastRequestTime = _lastRequestTime;
                var elapsed = DateTime.UtcNow - lastRequestTime;
                if (elapsed < _minInterval)
                {
                    await Task.Delay(_minInterval - elapsed, ct);
                }
                _lastRequestTime = DateTime.UtcNow;
            }
            finally
            {
                _rateLimitSemaphore.Release();
            }

            var requestBody = new { registrationNumber = normalizedVrm };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            _logger.LogInformation("DVLA lookup requested for VRM {Vrm}", MaskVrm(normalizedVrm));

            try
            {
                using var response = await _httpClient.PostAsync("vehicle-enquiry/v1/vehicles", content, ct);

                _logger.LogInformation("DVLA lookup response: {StatusCode} for VRM {Vrm}", response.StatusCode, MaskVrm(normalizedVrm));

                switch (response.StatusCode)
                {
                    case HttpStatusCode.OK:
                        var responseJson = await response.Content.ReadAsStringAsync(ct);
                        var vehicle = JsonSerializer.Deserialize<DvlaVehicleResponse>(responseJson, JsonOptions);
                        if (vehicle != null)
                        {
                            _logger.LogInformation("DVLA lookup success for VRM {Vrm}: {Make} {Colour}", MaskVrm(normalizedVrm), vehicle.Make, vehicle.Colour);
                            return DvlaLookupResult.Ok(vehicle);
                        }
                        return DvlaLookupResult.Fail(DvlaErrorCode.ServerError, "Invalid response from DVLA");

                    case HttpStatusCode.BadRequest:
                        _logger.LogWarning("DVLA lookup bad request for VRM {Vrm}", MaskVrm(normalizedVrm));
                        return DvlaLookupResult.Fail(DvlaErrorCode.InvalidFormat, "Invalid registration number format");

                    case HttpStatusCode.NotFound:
                        _logger.LogInformation("DVLA lookup not found for VRM {Vrm}", MaskVrm(normalizedVrm));
                        return DvlaLookupResult.Fail(DvlaErrorCode.NotFound, "Vehicle not found in DVLA records");

                    case HttpStatusCode.TooManyRequests:
                        _logger.LogWarning("DVLA rate limit exceeded for VRM {Vrm}", MaskVrm(normalizedVrm));
                        return DvlaLookupResult.Fail(DvlaErrorCode.RateLimited, "DVLA service is busy. Please wait a moment and try again.");

                    case HttpStatusCode.InternalServerError:
                    case HttpStatusCode.ServiceUnavailable:
                        _logger.LogError("DVLA server error {StatusCode} for VRM {Vrm}", response.StatusCode, MaskVrm(normalizedVrm));
                        return DvlaLookupResult.Fail(DvlaErrorCode.ServerError, "DVLA service temporarily unavailable");

                    default:
                        _logger.LogError("DVLA unexpected status {StatusCode} for VRM {Vrm}", response.StatusCode, MaskVrm(normalizedVrm));
                        return DvlaLookupResult.Fail(DvlaErrorCode.Unknown, $"DVLA service returned {response.StatusCode}");
                }
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || ct.IsCancellationRequested)
            {
                _logger.LogWarning("DVLA lookup timeout for VRM {Vrm}", MaskVrm(normalizedVrm));
                return DvlaLookupResult.Fail(DvlaErrorCode.NetworkError, "Request timed out");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "DVLA network error for VRM {Vrm}", MaskVrm(normalizedVrm));
                return DvlaLookupResult.Fail(DvlaErrorCode.NetworkError, "Could not reach DVLA service");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "DVLA response parsing error for VRM {Vrm}", MaskVrm(normalizedVrm));
                return DvlaLookupResult.Fail(DvlaErrorCode.ServerError, "Invalid response from DVLA");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DVLA lookup unexpected error for VRM {Vrm}", MaskVrm(normalizedVrm));
                return DvlaLookupResult.Fail(DvlaErrorCode.Unknown, "An unexpected error occurred");
            }
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas = true
        };

        /// <summary>
        /// Normalizes a VRM by removing spaces and non-alphanumeric characters, converting to uppercase.
        /// </summary>
        public static string NormalizeVrm(string vrm)
        {
            if (string.IsNullOrWhiteSpace(vrm))
                return string.Empty;

            // Remove all non-alphanumeric characters and convert to uppercase
            return new string(vrm.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        }

        /// <summary>
        /// Basic plausibility check for UK VRM formats.
        /// Lenient - allows current, prefix, suffix, and dateless formats.
        /// </summary>
        private static bool IsPlausibleVrm(string vrm)
        {
            if (string.IsNullOrWhiteSpace(vrm))
                return false;

            // Must be alphanumeric only (already normalized)
            if (!vrm.All(char.IsLetterOrDigit))
                return false;

            // Length check: UK VRMs are typically 2-7 characters
            if (vrm.Length < 2 || vrm.Length > 7)
                return false;

            // At least one letter and one digit
            if (!vrm.Any(char.IsLetter) || !vrm.Any(char.IsDigit))
                return false;

            return true;
        }

        /// <summary>
        /// Masks VRM for logging (shows first 2 and last 2 chars).
        /// </summary>
        private static string MaskVrm(string vrm)
        {
            if (string.IsNullOrEmpty(vrm) || vrm.Length <= 4)
                return "****";
            return vrm.Substring(0, 2) + "****" + vrm.Substring(vrm.Length - 2);
        }
    }
}
