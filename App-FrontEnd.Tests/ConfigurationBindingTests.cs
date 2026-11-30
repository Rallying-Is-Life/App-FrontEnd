using Xunit;
using Microsoft.Extensions.Configuration;
using FluentAssertions;

namespace App_FrontEnd.Tests;

public class ConfigurationBindingTests
{
    [Fact]
    public void ApiBaseUrl_Binds_From_Environment_Variable()
    {
        Environment.SetEnvironmentVariable("APIBASEURL", "https://from-env.example.com/");
        try
        {
            var config = new ConfigurationBuilder()
                .AddEnvironmentVariables()
                .Build();
            config["ApiBaseUrl"].Should().Be("https://from-env.example.com/");
        }
        finally
        {
            Environment.SetEnvironmentVariable("APIBASEURL", null);
        }
    }

    [Fact]
    public void ApiBaseUrl_Binds_From_AppSettings()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://from-config.example.com") })
            .Build();
        config["ApiBaseUrl"].Should().Be("https://from-config.example.com");
    }

    [Fact]
    public void ApiBaseUrl_Trims_Trailing_Slash_In_Validation_Not_Binding()
    {
        // Binding preserves the value; validation in Program.cs trims it
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string?>("ApiBaseUrl", "https://test/") })
            .Build();
        config["ApiBaseUrl"].Should().Be("https://test/");
    }
}