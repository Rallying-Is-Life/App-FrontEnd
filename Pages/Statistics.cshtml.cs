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
        "drivers-overall" => "Overall Wins",
        "drivers-class" => "Class Wins",
        "codrivers-overall" => "Overall Wins",
        "codrivers-class" => "Class Wins",
        "cars-overall" => "Overall Wins",
        "cars-class" => "Class Wins",
        "drivers-retirements" => "Most Retirements",
        "codrivers-retirements" => "Most Retirements",
        "cars-retirements" => "Most Retirements",
        "drivers-bogey" => "Most Bogey Hits",
        "codrivers-bogey" => "Most Bogey Hits",
        "cars-bogey" => "Most Bogey Hits",
        "drivers-events-entered" => "Events Entered",
        "codrivers-events-entered" => "Events Entered",
        "cars-events-entered" => "Events Entered",
        "drivers-events-finished" => "Events Finished",
        "codrivers-events-finished" => "Events Finished",
        "cars-events-finished" => "Events Finished",
        _ => category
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

        "drivers-events-entered" => Data.EventsEntered?.Drivers?.Select((x, i) => new RankedItem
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

        "codrivers-events-entered" => Data.EventsEntered?.CoDrivers?.Select((x, i) => new RankedItem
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

        "cars-events-entered" => Data.EventsEntered?.Cars?.Select((x, i) => new RankedItem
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

        "drivers-events-finished" => Data.EventsFinished?.Drivers?.Select((x, i) => new RankedItem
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

        "codrivers-events-finished" => Data.EventsFinished?.CoDrivers?.Select((x, i) => new RankedItem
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

        "cars-events-finished" => Data.EventsFinished?.Cars?.Select((x, i) => new RankedItem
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