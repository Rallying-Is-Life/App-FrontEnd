using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace App_FrontEnd.Services;

/// <summary>
/// Implementation of <see cref="IApiClient"/> using a named HttpClient from IHttpClientFactory.
/// The HttpClient is configured in Program.cs with base address, timeout, and Polly resilience policies.
/// </summary>
public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiClient> _logger;

    public ApiClient(IHttpClientFactory httpClientFactory, ILogger<ApiClient> logger)
    {
        _httpClient = httpClientFactory?.CreateClient("Api") ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<T?> GetFromJsonAsync<T>(string path, JsonSerializerOptions? options = null, CancellationToken ct = default) where T : class
    {
        try
        {
            _logger.LogDebug("API GET {Path}", path);
            var result = await _httpClient.GetFromJsonAsync<T>(path, options, ct);
            _logger.LogDebug("API GET {Path} succeeded", path);
            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "API GET {Path} failed: {Message}", path, ex.Message);
            throw;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || ct.IsCancellationRequested)
        {
            _logger.LogError(ex, "API GET {Path} timed out", path);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API GET {Path} unexpected error", path);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<HttpResponseMessage> GetAsync(string path, CancellationToken ct = default)
    {
        try
        {
            _logger.LogDebug("API GET (raw) {Path}", path);
            var response = await _httpClient.GetAsync(path, ct);
            _logger.LogDebug("API GET (raw) {Path} returned {StatusCode}", path, response.StatusCode);
            return response;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "API GET (raw) {Path} failed: {Message}", path, ex.Message);
            throw;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || ct.IsCancellationRequested)
        {
            _logger.LogError(ex, "API GET (raw) {Path} timed out", path);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API GET (raw) {Path} unexpected error", path);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<TResponse?> PostAsJsonAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default)
        where TRequest : class
        where TResponse : class
    {
        try
        {
            _logger.LogDebug("API POST {Path}", path);
            var response = await _httpClient.PostAsJsonAsync(path, body, ct);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("API POST {Path} returned {StatusCode}: {Error}", path, response.StatusCode, errorContent);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken: ct);
            _logger.LogDebug("API POST {Path} succeeded", path);
            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "API POST {Path} failed: {Message}", path, ex.Message);
            throw;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || ct.IsCancellationRequested)
        {
            _logger.LogError(ex, "API POST {Path} timed out", path);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API POST {Path} unexpected error", path);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<TResponse?> PatchAsJsonAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default)
        where TRequest : class
        where TResponse : class
    {
        try
        {
            _logger.LogDebug("API PATCH {Path}", path);
            var response = await _httpClient.PatchAsJsonAsync(path, body, ct);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("API PATCH {Path} returned {StatusCode}: {Error}", path, response.StatusCode, errorContent);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken: ct);
            _logger.LogDebug("API PATCH {Path} succeeded", path);
            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "API PATCH {Path} failed: {Message}", path, ex.Message);
            throw;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || ct.IsCancellationRequested)
        {
            _logger.LogError(ex, "API PATCH {Path} timed out", path);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API PATCH {Path} unexpected error", path);
            throw;
        }
    }
}
