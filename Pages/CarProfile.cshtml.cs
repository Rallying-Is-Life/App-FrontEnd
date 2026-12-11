using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Linq;
using App_FrontEnd.Models;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class CarProfile : PageModel
{
    private readonly IConfiguration _configuration;
    private readonly IDvlaVehicleService _dvlaService;

    public CarProfile(IConfiguration configuration, IDvlaVehicleService dvlaService)
    {
        _configuration = configuration;
        _dvlaService = dvlaService;
    }

    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string VRM { get; set; } = string.Empty;
    public List<CarRally> Rallies { get; set; } = new();
    public CarDvlaStatus DvlaStatus { get; set; } = CarDvlaStatus.Unknown;
    public string DvlaStatusLabel { get; set; } = string.Empty;
    public string DvlaStatusBadgeClass { get; set; } = "bg-secondary";
    public string DvlaStatusIcon { get; set; } = "❓";

    public async Task OnGetAsync()
    {
        var id = Request.Query["id"].ToString();
        var baseUrl = _configuration["ApiBaseUrl"]!;
        using var c = new HttpClient();
        c.BaseAddress = new Uri(baseUrl + "/");
        var data = await c.GetFromJsonAsync<CarProfileApiResponse>($"/profiles/car?id={id}");
        if (data != null)
        {
            Make = data.make;
            Model = data.model;
            VRM = data.vrm;
            Rallies = data.rallies ?? new();
        }

        // Compute DVLA status (live call - Phase 1: read-only)
        (DvlaStatus, DvlaStatusLabel, DvlaStatusBadgeClass, DvlaStatusIcon) = await ComputeDvlaStatusAsync(VRM);

        // For each rally, fetch leaderboard to get position/status for this car
        if (Rallies.Any())
        {
            foreach (var rally in Rallies)
            {
                try
                {
                    var lbData = await c.GetFromJsonAsync<LeaderboardResponse>($"/leaderboard?id={rally.rallyRowKey}");
                    if (lbData != null)
                    {
                        var entrant = lbData.Items.FirstOrDefault(x =>
                            string.Equals(x.EntrantId, rally.EntrantId, StringComparison.OrdinalIgnoreCase));
                        if (entrant != null)
                        {
                            rally.Status = entrant.Status;
                            rally.OverallPosition = entrant.OverallPosition;
                            rally.ClassPosition = entrant.ClassPosition;
                        }
                    }
                }
                catch { }
            }
        }
    }

    private async Task<(CarDvlaStatus Status, string Label, string BadgeClass, string Icon)> ComputeDvlaStatusAsync(string vrm)
    {
        if (string.IsNullOrWhiteSpace(vrm))
            return (CarDvlaStatus.Unknown, "No VRM", "bg-secondary", "❓");

        var result = await _dvlaService.LookupWithResultAsync(vrm);

        if (!result.Success)
        {
            return result.ErrorCode switch
            {
                DvlaErrorCode.NotFound => (CarDvlaStatus.NonUk, "Non-UK / Not on DVLA", "bg-primary", "🌍"),
                DvlaErrorCode.RateLimited => (CarDvlaStatus.Unavailable, "Status Unavailable (rate limited)", "bg-light text-dark", "☁️"),
                DvlaErrorCode.ServerError => (CarDvlaStatus.Unavailable, "Status Unavailable (DVLA error)", "bg-light text-dark", "☁️"),
                DvlaErrorCode.NetworkError => (CarDvlaStatus.Unavailable, "Status Unavailable (network)", "bg-light text-dark", "☁️"),
                DvlaErrorCode.InvalidFormat => (CarDvlaStatus.Unknown, "Invalid VRM format", "bg-secondary", "❓"),
                _ => (CarDvlaStatus.Unavailable, "Status Unavailable", "bg-light text-dark", "☁️")
            };
        }

        var dvla = result.Data!;

        // Scrapped = definitive dead
        if (dvla.MarkedAsScrapped)
            return (CarDvlaStatus.DeadScrapped, "Dead — Scrapped", "bg-danger", "💀");

        // Exported = definitive dead
        if (dvla.MarkedForExport)
            return (CarDvlaStatus.Exported, "Exported", "bg-warning text-dark", "📦");

        // Alive: Taxed + MOT
        if (string.Equals(dvla.TaxStatus, "Taxed", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(dvla.MotStatus, "Valid", StringComparison.OrdinalIgnoreCase))
            return (CarDvlaStatus.AliveTaxedAndMotd, "Alive — Taxed & MOT'd", "bg-success", "✅");

        // Alive: Taxed only
        if (string.Equals(dvla.TaxStatus, "Taxed", StringComparison.OrdinalIgnoreCase))
            return (CarDvlaStatus.AliveTaxedNoMot, "Alive — Taxed, No MOT", "bg-warning text-dark", "⚠️");

        // Unknown: SORN, historic, race, etc.
        return (CarDvlaStatus.Unknown, "Status Unknown (SORN/historic/race)", "bg-secondary", "❓");
    }

    public class CarRally
    {
        public string rallyName { get; set; } = "";
        public int year { get; set; }
        public string rallyRowKey { get; set; } = "";
        public string? EntrantId { get; set; }
        public string? Status { get; set; }
        public int? OverallPosition { get; set; }
        public int? ClassPosition { get; set; }
    }

    public class CarProfileApiResponse
    {
        public string make { get; set; } = "";
        public string model { get; set; } = "";
        public string vrm { get; set; } = "";
        public string rowKey { get; set; } = "";
        public List<CarRally>? rallies { get; set; }
    }

    public class LeaderboardResponse
    {
        public List<LeaderboardItem> Items { get; set; } = new();
    }

    public class LeaderboardItem
    {
        public string EntrantId { get; set; } = "";
        public string Status { get; set; } = "";
        public int? OverallPosition { get; set; }
        public int? ClassPosition { get; set; }
    }
}
