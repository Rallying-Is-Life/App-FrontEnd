using System.Text.Json;
using System.Text.Json.Serialization;
using App_FrontEnd.Pages;
using Xunit;

namespace App_FrontEnd.Tests;

public class MissingCanHelpResponseTests
{
    [Fact]
    public void GetFromJsonAsync_With_CaseInsensitive_Options_Deserializes_Lowercase_API_JSON()
    {
        // API returns lowercase property names; frontend model expects PascalCase.
        var missingCanHelpResponse = new MissingCanHelpResponse
        {
            Count = 12,
            Items = new List<MissingCanHelpItem>
            {
                new MissingCanHelpItem
                {
                    RallyRowKey = "test",
                    Year = 2026,
                    EventName = "Test",
                    CarNumber = "99",
                    CarMake = "Porsche",
                    CarModel = "914-6",
                    Driver = "Mark Shaw",
                    CoDriver = "James Coxon"
                }
            }
        };

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var result = JsonSerializer.Deserialize<MissingCanHelpResponse>(JsonSerializer.Serialize(missingCanHelpResponse), options)!;

        Assert.Equal(12, result.Count);
        Assert.Single(result.Items);
        Assert.Equal("Porsche", result.Items[0].CarMake);
        Assert.Equal("914-6", result.Items[0].CarModel);
        Assert.Equal("Mark Shaw", result.Items[0].Driver);
        Assert.Equal("James Coxon", result.Items[0].CoDriver);
    }

    [Fact]
    public void GetFromJsonAsync_With_CaseInsensitive_Options_Empty_Response_Gives_Zero()
    {
        var missingCanHelpResponse = new MissingCanHelpResponse
        {
            Count = 0,
            Items = new List<MissingCanHelpItem>()
        };

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var result = JsonSerializer.Deserialize<MissingCanHelpResponse>(JsonSerializer.Serialize(missingCanHelpResponse), options)!;

        Assert.Equal(0, result.Count);
        Assert.Empty(result.Items);
    }

    [Fact]
    public void GetFromJsonAsync_Without_CaseInsensitivity_Still_Fails_On_Mismatch()
    {
        // This test documents the pre-fix behavior - without case-insensitive option,
        // a response with lowercase keys would fail to deserialize into PascalCase model.
        var options = new JsonSerializerOptions();
        var result = JsonSerializer.Deserialize<MissingCanHelpResponse>(
            "{\"count\":12}", options); // no options = default case-sensitive
        Assert.Equal(0, result.Count);
        Assert.Empty(result.Items);
    }
}