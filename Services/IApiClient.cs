using System.Net.Http;
using System.Text.Json;

namespace App_FrontEnd.Services;

/// <summary>
/// Typed HTTP client for calling the App-API.
/// Provides timeout, retry, and logging via IHttpClientFactory registration.
/// </summary>
public interface IApiClient
{
    /// <summary>
    /// GET request with JSON deserialization.
    /// </summary>
    Task<T?> GetFromJsonAsync<T>(string path, JsonSerializerOptions? options = null, CancellationToken ct = default) where T : class;

    /// <summary>
    /// GET request returning raw response for custom handling.
    /// </summary>
    Task<HttpResponseMessage> GetAsync(string path, CancellationToken ct = default);

    /// <summary>
    /// POST request with JSON body and JSON response deserialization.
    /// </summary>
    Task<TResponse?> PostAsJsonAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default)
        where TRequest : class
        where TResponse : class;

    /// <summary>
    /// PATCH request with JSON body and JSON response deserialization.
    /// </summary>
    Task<TResponse?> PatchAsJsonAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default)
        where TRequest : class
        where TResponse : class;
}
