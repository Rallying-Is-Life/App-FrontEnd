using System.Text.RegularExpressions;

namespace RallyingIsLife.Middleware;

/// <summary>
/// Redacts known sensitive patterns from log messages before they reach any logger.
/// Implement as an ILoggerProvider wrapper so every logger in the app is covered,
/// not just request middleware logging (Issue #368, REPO-LOGS-ZIP).
/// </summary>
public static partial class LogSanitizer
{
    // Authorization: Bearer <token>, basic auth, api-key style headers
    [GeneratedRegex(@"(?i)(authorization\s*[:=]\s*)(bearer|basic)\s+[A-Za-z0-9\-._~+/]+=*", RegexOptions.None)]
    private static partial Regex AuthorizationRegex();

    [GeneratedRegex(@"(?i)(x-api-key\s*[:=]\s*)\S+")]
    private static partial Regex ApiKeyRegex();

    // Cookie values / session identifiers
    [GeneratedRegex(@"(?i)((?:\.AspNetCore\.[A-Za-z\.\-]+|ASP\.NET_SessionId|ai_session|ai_user)\s*=\s*)[^\s;]+")]
    private static partial Regex CookieRegex();

    // Email addresses
    [GeneratedRegex(@"(?i)\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}\b")]
    private static partial Regex EmailRegex();

    // Entra user object ids / oid claims (GUIDs) and named identifiers
    [GeneratedRegex(@"(?i)\b[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}\b")]
    private static partial Regex GuidRegex();

    // Stack trace file paths: at Foo.Bar() in /home/site/wwwroot/File.cs:line 12
    [GeneratedRegex(@"(?i)\bin\s+[A-Za-z]:?[/\\][^\s:]+\.cs(?::line\s*\d+)?")]
    private static partial Regex SourcePathRegex();

    // Connection strings and common secret assignments
    [GeneratedRegex(@"(?i)((?:connectionstring|password|secret|clientsecret|apikey|access[_-]?key)\s*[:=]\s*)[^\s;,""']+")]
    private static partial Regex SecretRegex();

    private const string Redacted = "[REDACTED]";

    /// <summary>
    /// Applies all redaction rules to a single log message.
    /// Order matters: header-specific rules run before generic secret rules.
    /// </summary>
    public static string Sanitize(string? message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return string.Empty;
        }

        message = AuthorizationRegex().Replace(message, m => m.Groups[1].Value + m.Groups[2].Value + " " + Redacted);
        message = ApiKeyRegex().Replace(message, m => m.Groups[1].Value + Redacted);
        message = CookieRegex().Replace(message, m => m.Groups[1].Value + Redacted);
        message = EmailRegex().Replace(message, Redacted);
        message = SourcePathRegex().Replace(message, Redacted);
        message = SecretRegex().Replace(message, m => m.Groups[1].Value + Redacted);
        // GUIDs last so header/cookie rules keep their prefix context.
        message = GuidRegex().Replace(message, Redacted);

        return message;
    }
}

/// <summary>
/// Wraps an <see cref="ILogger"/> and sanitizes every message and exception
/// string before delegating to the underlying logger.
/// </summary>
public sealed partial class SanitizingLogger : ILogger
{
    private readonly ILogger _inner;

    public SanitizingLogger(ILogger inner) => _inner = inner;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => _inner.BeginScope(state);

    public bool IsEnabled(LogLevel logLevel) => _inner.IsEnabled(logLevel);

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!_inner.IsEnabled(logLevel))
        {
            return;
        }

        var sanitized = LogSanitizer.Sanitize(formatter(state, exception));

        // Redact file paths and tokens from exception messages/stack traces while
        // keeping the exception type for debugging.
        string? sanitizedException = null;
        if (exception is not null)
        {
            var message = LogSanitizer.Sanitize(exception.Message);
            var stack = exception.StackTrace is null ? null : LogSanitizer.Sanitize(exception.StackTrace);
            sanitizedException = message + (stack is null ? string.Empty : Environment.NewLine + stack);
        }

        _inner.Log(logLevel, eventId, sanitized, null, static (s, _) => s ?? string.Empty);
        if (sanitizedException is not null && logLevel >= LogLevel.Error)
        {
            _inner.Log(logLevel, eventId, sanitizedException, null, static (s, _) => s ?? string.Empty);
        }
    }
}

/// <summary>
/// Wraps every logger created by the app in a <see cref="SanitizingLogger"/>.
/// </summary>
public sealed class SanitizingLoggerProvider : ILoggerProvider
{
    private readonly ILoggerFactory _factory;

    public SanitizingLoggerProvider(ILoggerFactory factory) => _factory = factory;

    public ILogger CreateLogger(string categoryName) =>
        new SanitizingLogger(_factory.CreateLogger(categoryName));

    public void Dispose() { }
}

/// <summary>
/// Extension method for registering the sanitizing logger provider.
/// </summary>
public static class SanitizingLoggerExtensions
{
    /// <summary>
    /// Registers a decorator over the built-in logger factory so all app log
    /// output is redacted before being written (Issue #368).
    /// </summary>
    public static ILoggingBuilder AddSanitizingLogger(this ILoggingBuilder builder)
    {
        builder.Services.AddSingleton<ILoggerProvider>(sp =>
        {
            // Use the already-configured factory (console, app insights, etc.).
            var factory = sp.GetRequiredService<ILoggerFactory>();
            return new SanitizingLoggerProvider(factory);
        });
        return builder;
    }
}
