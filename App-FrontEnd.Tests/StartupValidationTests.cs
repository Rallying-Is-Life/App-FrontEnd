using Xunit;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using FluentAssertions;

namespace App_FrontEnd.Tests;

public class StartupValidationTests
{
    [Fact]
    public void ValidateApiBaseUrl_Throws_When_Missing()
    {
        var config = new ConfigurationBuilder().Build();
        var act = () => ValidateApiBaseUrl(config, "Development");
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*ApiBaseUrl*");
    }

    [Fact]
    public void ValidateApiBaseUrl_Throws_When_Not_Https()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "http://invalid") })
            .Build();
        var act = () => ValidateApiBaseUrl(config, "Development");
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*HTTPS*");
    }

    [Fact]
    public void ValidateApiBaseUrl_Throws_When_Production_Uses_Dev_Host()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://dev-rallyingislife-api.azurewebsites.net") })
            .Build();
        var act = () => ValidateApiBaseUrl(config, "Production");
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*not allowed for Production*");
    }

    [Fact]
    public void ValidateApiBaseUrl_Throws_When_Development_Uses_Prod_Host()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://rallyingislife-api.azurewebsites.net") })
            .Build();
        var act = () => ValidateApiBaseUrl(config, "Development");
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*not allowed for Development*");
    }

    [Fact]
    public void ValidateApiBaseUrl_Throws_When_Production_Uses_Invalid_Host()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://invalid.example.com") })
            .Build();
        var act = () => ValidateApiBaseUrl(config, "Production");
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*not allowed for Production*");
    }

    [Fact]
    public void ValidateApiBaseUrl_Throws_When_Development_Uses_Invalid_Host()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://invalid.example.com") })
            .Build();
        var act = () => ValidateApiBaseUrl(config, "Development");
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*not allowed for Development*");
    }

    [Fact]
    public void ValidateApiBaseUrl_Succeeds_With_Valid_Dev_Config()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://dev-rallyingislife-api.azurewebsites.net") })
            .Build();
        var result = ValidateApiBaseUrl(config, "Development");
        result.Should().Be("https://dev-rallyingislife-api.azurewebsites.net");
    }

    [Fact]
    public void ValidateApiBaseUrl_Succeeds_With_Valid_Prod_Config()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://rallyingislife-api.azurewebsites.net") })
            .Build();
        var result = ValidateApiBaseUrl(config, "Production");
        result.Should().Be("https://rallyingislife-api.azurewebsites.net");
    }

    [Fact]
    public void ValidateApiBaseUrl_Succeeds_With_Prod_Custom_Domain()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://api.loverallying.uk") })
            .Build();
        var result = ValidateApiBaseUrl(config, "Production");
        result.Should().Be("https://api.loverallying.uk");
    }

    [Fact]
    public void ValidateApiBaseUrl_Trims_Trailing_Slash()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://dev-rallyingislife-api.azurewebsites.net/") })
            .Build();
        var result = ValidateApiBaseUrl(config, "Development");
        result.Should().Be("https://dev-rallyingislife-api.azurewebsites.net");
    }

    [Fact]
    public void ValidateApiBaseUrl_Throws_When_Production_Uses_Dev_Host_With_Custom_Domain()
    {
        // Production using a dev host should fail regardless of domain
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://dev-api.loverallying.uk") })
            .Build();
        var act = () => ValidateApiBaseUrl(config, "Production");
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*not allowed for Production*");
    }

    // Extracted validation logic from Program.cs for testability
    private static string ValidateApiBaseUrl(IConfiguration configuration, string environment)
    {
        var apiBaseUrlConfig = configuration["ApiBaseUrl"]?.TrimEnd('/');
        if (string.IsNullOrEmpty(apiBaseUrlConfig))
        {
            throw new InvalidOperationException(
                "ApiBaseUrl configuration is required. Set the 'ApiBaseUrl' app setting or environment variable.");
        }

        if (!Uri.TryCreate(apiBaseUrlConfig, UriKind.Absolute, out var apiBaseUrlUri) || apiBaseUrlUri.Scheme != "https")
        {
            throw new InvalidOperationException("ApiBaseUrl must be a valid HTTPS URL.");
        }

        var isDevelopment = environment == "Development";
        var isProduction = environment == "Production";

        // Environment-specific allowlists (matching Program.cs)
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
            var envName = isProduction ? "Production" : isDevelopment ? "Development" : environment;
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

        return apiBaseUrlConfig;
    }
}