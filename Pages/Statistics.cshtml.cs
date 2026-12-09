using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Linq;
using App_FrontEnd.Helpers;
using App_FrontEnd.Models;

namespace App_FrontEnd.Pages;

public class StatisticsModel : PageModel
{
    public StatisticsResponse Data { get; set; } = new();
    private readonly IConfiguration _configuration;

    public StatisticsModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task OnGetAsync()
    {
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var client = new HttpClient();
        client.BaseAddress = new Uri(baseUrl + "/");
        
        try
        {
            var data = await client.GetFromJsonAsync<StatisticsResponse>("/statistics/leaderboards");
            if (data != null)
            {
                Data = data;
            }
        }
        catch (Exception ex)
        {
            // Log error in production
        }
    }

    public string FormatValue(int value, string category) => category switch
    {
        "wins" => value.ToString(),
        "retirements" => value.ToString(),
        "bogey" => value.ToString(),
        _ => value.ToString()
    };

    public string GetCardTitle(string category) => category switch
    {
        "drivers-overall" => "Drivers — Overall Wins",
        "drivers-class" => "Drivers — Class Wins",
        "codrivers-overall" => "Co-Drivers — Overall Wins",
        "codrivers-class" => "Co-Drivers — Class Wins",
        "cars-overall" => "Cars — Overall Wins",
        "cars-class" => "Cars — Class Wins",
        "drivers-retirements" => "Wooden Spoon — Drivers (Most Retirements)",
        "codrivers-retirements" => "Wooden Spoon — Co-Drivers (Most Retirements)",
        "cars-retirements" => "Wooden Spoon — Cars (Most Retirements)",
        "drivers-bogey" => "Bogey Times — Drivers (Most Hits)",
        "codrivers-bogey" => "Bogey Times — Co-Drivers (Most Hits)",
        "cars-bogey" => "Bogey Times — Cars (Most Hits)",
        _ => category
    };

    public string GetCardColor(string category) => category switch
    {
        var c when c.EndsWith("-overall") || c.EndsWith("-class") => "success",
        var c when c.EndsWith("-retirements") => "danger",
        var c when c.EndsWith("-bogey") => "warning",
        _ => "secondary"
    };

    public string GetValueLabel(string category) => category switch
    {
        var c when c.EndsWith("-overall") => "Overall Wins",
        var c when c.EndsWith("-class") => "Class Wins",
        var c when c.EndsWith("-retirements") => "Retirements",
        var c when c.EndsWith("-bogey") => "Bogey Hits",
        _ => "Value"
    };

    public List<RankedItem> GetItems(string category) => category switch
    {
        "drivers-overall" => Data.Drivers?.OverallWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "drivers-class" => Data.Drivers?.ClassWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-overall" => Data.CoDrivers?.OverallWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-class" => Data.CoDrivers?.ClassWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "cars-overall" => Data.Cars?.OverallWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        "cars-class" => Data.Cars?.ClassWins?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        "drivers-retirements" => Data.WoodenSpoons?.Drivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-retirements" => Data.WoodenSpoons?.CoDrivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "cars-retirements" => Data.WoodenSpoons?.Cars?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        "drivers-bogey" => Data.BogeyTimes?.Drivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "codrivers-bogey" => Data.BogeyTimes?.CoDrivers?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.FirstName} {x.Surname}".Trim(),
            FlagCode = x.FlagCode,
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/PersonProfile?id={x.PersonRowKey}",
            IsPerson = true
        }).ToList() ?? new(),

        "cars-bogey" => Data.BogeyTimes?.Cars?.Select((x, i) => new RankedItem
        {
            Rank = i + 1,
            Name = $"{x.Make} {x.Model}".Trim(),
            FlagCode = "",
            Value = x.Value,
            Starts = x.Starts,
            WinRate = x.WinRate,
            ProfileUrl = $"/CarProfile?id={x.CarRowKey}",
            IsPerson = false,
            VRM = x.VRM
        }).ToList() ?? new(),

        _ => new()
    };
}