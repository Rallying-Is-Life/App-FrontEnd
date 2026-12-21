using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using Polly;
using System.Net.Http.Headers;
using App_FrontEnd.Services;
using RallyingIsLife.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Azure AD / Entra External ID (CIAM) settings (from web-app settings, never committed)
// For CIAM: Instance = Authority = CIAM URL (e.g., https://tenant.ciamlogin.com/tenant/v2.0)
// For regular Entra ID: Instance = https://login.microsoftonline.com, Authority = organizations/v2.0 or tenant/v2.0
var tenantId = Environment.GetEnvironmentVariable("TenantID")
    ?? Environment.GetEnvironmentVariable("AzureAd__TenantId")
    ?? Environment.GetEnvironmentVariable("Auth__TenantId") ?? "";
var clientId = Environment.GetEnvironmentVariable("ClientID")
    ?? Environment.GetEnvironmentVariable("AzureAd__ClientId") ?? "";
var clientSecret = Environment.GetEnvironmentVariable("ClientSecret")
    ?? Environment.GetEnvironmentVariable("AzureAd__ClientSecret") ?? "";
var domain = Environment.GetEnvironmentVariable("AzureAd__Domain") ?? ""; // Required for CIAM
var ciamTenantName = Environment.GetEnvironmentVariable("CiamTenantName") ?? ""; // CIAM tenant subdomain

// Downstream API (custom API) configuration
var apiClientId = Environment.GetEnvironmentVariable("ApiClientId") ?? "";
var apiBaseUrl = Environment.GetEnvironmentVariable("ApiBaseUrl") ?? "";
var downstreamApiScopes = Environment.GetEnvironmentVariable("DownstreamApiScopes")
    ?? Environment.GetEnvironmentVariable("ApiScopes")
    ?? (string.IsNullOrEmpty(apiClientId) ? "Api.Read,Api.Write" : $"api://{apiClientId}/Api.Read,api://{apiClientId}/Api.Write");

// Build Instance and Authority for CIAM vs regular Entra ID
// For CIAM: Instance = https://{tenant-name}.ciamlogin.com/, Authority = https://{tenant-name}.ciamlogin.com/{tenant-id}/v2.0
// For regular Entra ID: Instance = https://login.microsoftonline.com, Authority = organizations/v2.0 or tenant/v2.0
var instance = string.IsNullOrEmpty(ciamTenantName)
    ? (Environment.GetEnvironmentVariable("AzureAd__Instance") ?? "https://login.microsoftonline.com/")
    : $"https://{ciamTenantName}.ciamlogin.com/";
var authority = string.IsNullOrEmpty(ciamTenantName)
    ? (string.IsNullOrEmpty(tenantId) ? $"{instance.TrimEnd('/')}/organizations/v2.0" : $"{instance.TrimEnd('/')}/{tenantId}/v2.0")
    : $"{instance.TrimEnd('/')}/{tenantId}/v2.0";
var domainForConfig = string.IsNullOrEmpty(ciamTenantName)
    ? domain
    : $"{ciamTenantName}.onmicrosoft.com";

// Map env vars to AzureAd config section for Microsoft.Identity.Web token acquisition
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
    ["AzureAd:Instance"] = instance,
    ["AzureAd:TenantId"] = tenantId,
    ["AzureAd:ClientId"] = clientId,
    ["AzureAd:ClientSecret"] = clientSecret,
    ["AzureAd:CallbackPath"] = "/signin-oidc",
    ["AzureAd:SignedOutCallbackPath"] = "/signout-callback-oidc",
    ["AzureAd:Authority"] = authority,
    ["AzureAd:Domain"] = domainForConfig,
    ["ApiClientId"] = apiClientId,
    ["DownstreamApiScopes"] = downstreamApiScopes
});

var scopeValues = downstreamApiScopes
    .Replace(',', ' ')
    .Replace(';', ' ')
    .Split((char[]?)null, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
for (var i = 0; i < scopeValues.Length; i++)
{
    builder.Configuration[$"DownstreamApi:Scopes:{i}"] = scopeValues[i];
}

// ApiBaseUrl validation and registration (R-07)
var apiBaseUrlConfig = builder.Configuration["ApiBaseUrl"]?.TrimEnd('/');
if (string.IsNullOrEmpty(apiBaseUrlConfig))
{
    throw new InvalidOperationException(
        "ApiBaseUrl configuration is required. Set the 'ApiBaseUrl' app setting or environment variable.");
}

if (!Uri.TryCreate(apiBaseUrlConfig, UriKind.Absolute, out var apiBaseUrlUri) || apiBaseUrlUri.Scheme != "https")
{
    throw new InvalidOperationException("ApiBaseUrl must be a valid HTTPS URL.");
}

// Environment-specific hostname validation
var isDevelopment = builder.Environment.IsDevelopment();
var isProduction = builder.Environment.IsProduction();

// Environment-specific allowlists
string[] allowedApiHosts;
if (isProduction)
{
    allowedApiHosts = new[] { "rallyingislife-api.azurewebsites.net", "api.loverallying.uk" };
}
else if (isDevelopment)
{
    allowedApiHosts = new[] { "dev-rallyingislife-api.azurewebsites.net" };
}
else
{
    // Staging or other environments - require explicit configuration
    allowedApiHosts = Array.Empty<string>();
}

if (!allowedApiHosts.Contains(apiBaseUrlUri.Host, StringComparer.OrdinalIgnoreCase))
{
    var envName = isProduction ? "Production" : isDevelopment ? "Development" : builder.Environment.EnvironmentName;
    throw new InvalidOperationException(
        $"ApiBaseUrl host '{apiBaseUrlUri.Host}' is not allowed for {envName} environment. " +
        $"Allowed: {string.Join(", ", allowedApiHosts)}");
}

// Cross-environment protection (defence in depth)
if (isProduction && apiBaseUrlUri.Host.Contains("dev-", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "Production environment cannot use a Development API hostname (contains 'dev-').");
}

if (isDevelopment && apiBaseUrlUri.Host.Equals("rallyingislife-api.azurewebsites.net", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "Development environment cannot use the Production API hostname.");
}

// Register validated ApiBaseUrl as singleton for DI
builder.Services.AddSingleton(apiBaseUrlConfig);

// Bind DVLA Vehicle Service configuration
builder.Services.Configure<DvlaVehicleServiceOptions>(builder.Configuration.GetSection("DvlaVehicleService"));

// Register DVLA Vehicle Enquiry Service with named HttpClient and resilience
builder.Services.AddHttpClient("Dvla", (sp, client) =>
{
    var opts = sp.GetRequiredService<IOptions<DvlaVehicleServiceOptions>>().Value;
    client.BaseAddress = new Uri(opts.BaseUrl);
    client.DefaultRequestHeaders.Add("x-api-key", opts.ApiKey);
    client.Timeout = opts.Timeout;
})
.AddStandardResilienceHandler(options =>
{
    // Retry on 429/5xx with exponential backoff
    options.Retry.MaxRetryAttempts = 3;
    options.Retry.Delay = TimeSpan.FromSeconds(1);
    options.Retry.BackoffType = DelayBackoffType.Exponential;
    options.Retry.UseJitter = true;
    options.Retry.ShouldHandle = args => ValueTask.FromResult(
        args.Outcome.Result?.StatusCode is System.Net.HttpStatusCode.TooManyRequests
        or System.Net.HttpStatusCode.InternalServerError
        or System.Net.HttpStatusCode.ServiceUnavailable
    );
});

builder.Services.AddScoped<IDvlaVehicleService, DvlaVehicleService>();

// Register typed API client for App-API calls (R-15)
builder.Services.Configure<ApiClientOptions>(builder.Configuration.GetSection("ApiClient"));

// Read ApiClient options for resilience handler configuration
var apiClientOptions = builder.Configuration.GetSection("ApiClient").Get<ApiClientOptions>() ?? new ApiClientOptions();

builder.Services.AddHttpClient("Api", (sp, client) =>
{
    var apiBaseUrl = sp.GetRequiredService<string>(); // Validated singleton from R-07
    var opts = sp.GetRequiredService<IOptions<ApiClientOptions>>().Value;

    client.BaseAddress = new Uri(apiBaseUrl + "/");
    client.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds);
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
})
.AddStandardResilienceHandler(options =>
{
    options.Retry.MaxRetryAttempts = apiClientOptions.MaxRetryAttempts;
    options.Retry.Delay = TimeSpan.FromSeconds(apiClientOptions.RetryDelaySeconds);
    options.Retry.BackoffType = DelayBackoffType.Exponential;
    options.Retry.UseJitter = apiClientOptions.UseJitter;
    options.Retry.ShouldHandle = args => ValueTask.FromResult(
        args.Outcome.Result?.StatusCode is System.Net.HttpStatusCode.TooManyRequests
        or System.Net.HttpStatusCode.InternalServerError
        or System.Net.HttpStatusCode.ServiceUnavailable
        or System.Net.HttpStatusCode.GatewayTimeout
        or System.Net.HttpStatusCode.RequestTimeout
    );
    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(apiClientOptions.TimeoutSeconds);
});

builder.Services.AddScoped<IApiClient, ApiClient>();

builder.Services.AddRazorPages();

// Add forwarded headers for Azure App Service (load balancer)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// Distributed cache for session token cache (survives restarts/scale-out)
// Requires REDIS_CONNECTION_STRING env var in Azure App Service
var redisConn = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING");
if (!string.IsNullOrEmpty(redisConn))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConn;
        options.InstanceName = "RallyingIsLife:";
    });
}
else
{
    // Fallback: in-memory (dev only) - does NOT survive restarts
    builder.Services.AddDistributedMemoryCache();
}

builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
.AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
    .EnableTokenAcquisitionToCallDownstreamApi(Array.Empty<string>())
    .AddDistributedTokenCaches(); // Uses distributed cache (Redis or memory)

var cookieDomain = Environment.GetEnvironmentVariable("CookieDomain") ?? "";

// Configure cookie authentication to work with custom domain (www.loverallying.uk)
// Uses PostConfigure to run after Microsoft.Identity.Web sets up the cookie scheme
if (!string.IsNullOrEmpty(cookieDomain))
{
    builder.Services.PostConfigure<CookieAuthenticationOptions>(
        CookieAuthenticationDefaults.AuthenticationScheme,
        options =>
        {
            options.Cookie.Domain = cookieDomain; // e.g., ".loverallying.uk"
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });
}

// OIDC correlation and nonce cookies must be sent on the identity provider's
// cross-site POST back to /signin-oidc. SameSite=None requires Secure.
builder.Services.Configure<OpenIdConnectOptions>(
    OpenIdConnectDefaults.AuthenticationScheme,
    options =>
    {
        if (!string.IsNullOrEmpty(cookieDomain))
        {
            options.CorrelationCookie.Domain = cookieDomain;
            options.NonceCookie.Domain = cookieDomain;
        }
        // Keep the correlation cookie available across the sign-in and callback paths.
        options.CorrelationCookie.Path = "/";
        options.CorrelationCookie.SameSite = SameSiteMode.None;
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.CorrelationCookie.HttpOnly = true;
        options.CorrelationCookie.IsEssential = true;

        options.NonceCookie.SameSite = SameSiteMode.None;
        options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.NonceCookie.HttpOnly = true;
        options.NonceCookie.IsEssential = true;
    });

builder.Services.AddControllersWithViews(options =>
{
    // Handle consent/conditional access challenges for Razor Pages and Controllers
    options.Filters.Add<ConsentChallengeFilter>();
}).AddMicrosoftIdentityUI();

builder.Services.AddControllers();
builder.Services.AddCors(options => options.AddPolicy("AllowFE", p => p.WithOrigins(Environment.GetEnvironmentVariable("feRallyingIsLifeBaseURL") ?? "https://localhost:3000").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddAuthorization();

// Configure Security Headers (CSP, etc.) — reads from "Security" section (appsettings / Azure App Settings)
builder.Services.Configure<RallyingIsLife.Middleware.SecurityHeadersOptions>(builder.Configuration.GetSection("Security"));

// Sanitize all log output before it is written (Issue #368: REPO-LOGS-ZIP)
builder.Logging.AddSanitizingLogger();

// Session required by AddDistributedTokenCaches() (stores tokens in distributed cache).
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

var app = builder.Build();

// Initialize FlagHelper with configuration for CDN flag URLs
App_FrontEnd.Helpers.FlagHelper.Initialize(app.Configuration);

// Initialize SiteLogoHelper with configuration for site logo/favicon URLs
App_FrontEnd.Helpers.SiteLogoHelper.Initialize(app.Configuration);

// Initialize CarLogoHelper with configuration for car manufacturer logo URLs
App_FrontEnd.Helpers.CarLogoHelper.Initialize(app.Configuration);

// Use forwarded headers BEFORE authentication middleware
app.UseForwardedHeaders();

// Security headers (CSP, etc.) — must be early to apply to all responses
app.UseMiddleware<RallyingIsLife.Middleware.SecurityHeadersMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// CORS between UseRouting and UseAuthentication (handles preflights on protected endpoints)
app.UseCors("AllowFE");

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.MapControllers();
app.MapLoginAndLogout();

app.MapGet("/health", () => Results.Json(new { status = "healthy", service = "App-FrontEnd" }));

app.Run();

// MVC filter to handle consent challenges (MicrosoftIdentityWebChallengeUserException)
// Redirects to Microsoft Identity UI Account controller for interactive consent
public class ConsentChallengeFilter : IAsyncExceptionFilter
{
    public Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.Exception is MicrosoftIdentityWebChallengeUserException)
        {
            // Don't redirect if already in consent flow or callback path
            var path = context.HttpContext.Request.Path.Value ?? "";
            if (path.StartsWith("/MicrosoftIdentity/Account/SignIn", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/signin-oidc", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/signout-callback-oidc", StringComparison.OrdinalIgnoreCase))
            {
                return Task.CompletedTask; // Let it propagate
            }

            // Redirect to the Microsoft Identity UI Account controller for consent
            var redirectUri = $"/MicrosoftIdentity/Account/SignIn?redirectUri={Uri.EscapeDataString(context.HttpContext.Request.Path + context.HttpContext.Request.QueryString)}";
            context.HttpContext.Response.Redirect(redirectUri);
            context.ExceptionHandled = true;
        }
        return Task.CompletedTask;
    }
}
