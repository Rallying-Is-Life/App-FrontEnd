using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using App_FrontEnd.Models;
using App_FrontEnd.Pages.Shared;
using App_FrontEnd.Services;

namespace App_FrontEnd.Pages;

public class IndexModel : PageModel
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(IApiClient apiClient, ILogger<IndexModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    // Summary cards data
    public SummaryCardModel TotalRalliesCard { get; private set; } = new() { Title = "Total Rallies", IconClass = "bi-trophy-fill", Url = "/Rallies" };
    public SummaryCardModel TotalDriversCard { get; private set; } = new() { Title = "Total Drivers", IconClass = "bi-person-fill", Url = "/Drivers" };
    public SummaryCardModel TotalCoDriversCard { get; private set; } = new() { Title = "Total Co-Drivers", IconClass = "bi-person-badge-fill", Url = "/CoDrivers" };
    public SummaryCardModel TotalCarsCard { get; private set; } = new() { Title = "Total Cars", IconClass = "bi-car-front-fill", Url = "/Cars" };
    public SummaryCardModel TotalClubsCard { get; private set; } = new() { Title = "Total Clubs", IconClass = "bi-building-fill", Url = "/Clubs" };
    public SummaryCardModel TotalRescueRecoveryCard { get; private set; } = new() { Title = "Rescue + Recovery Units", IconClass = "bi-ambulance-fill", Url = "/RescueUnits" };

    // Featured cards data
    public SummaryCardModel? LatestRallyCard { get; private set; }
    public SummaryCardModel? TopDriverCard { get; private set; }
    public SummaryCardModel? TopCarCard { get; private set; }

    public async Task OnGetAsync()
    {
        // Run three independent API calls concurrently
        var statsTask = SafeCallAsync(() => _apiClient.GetFromJsonAsync<StatsResponse>("/stats"), "stats");
        var ralliesTask = SafeCallAsync(() => _apiClient.GetFromJsonAsync<RalliesResponse>("/rallies?page=1&pageSize=1&sort=timestamp"), "rallies");
        var leaderboardsTask = SafeCallAsync(() => _apiClient.GetFromJsonAsync<StatisticsResponse>("/statistics/leaderboards"), "leaderboards");

        await Task.WhenAll(statsTask, ralliesTask, leaderboardsTask);

        // Process stats response (summary cards)
        var statsResult = await statsTask;
        if (statsResult.Success && statsResult.Data != null)
        {
            var data = statsResult.Data;
            TotalRalliesCard.Value = data.Rallies.ToString("N0");
            TotalDriversCard.Value = data.Drivers.ToString("N0");
            TotalCoDriversCard.Value = data.CoDrivers.ToString("N0");
            TotalCarsCard.Value = data.Cars.ToString("N0");
            TotalClubsCard.Value = data.Clubs.ToString("N0");
            TotalRescueRecoveryCard.Value = (data.RescueUnits + data.RecoveryUnits).ToString("N0");
        }
        else
        {
            SetUnavailable(TotalRalliesCard, TotalDriversCard, TotalCoDriversCard, TotalCarsCard, TotalClubsCard, TotalRescueRecoveryCard);
            _logger.LogWarning("Failed to load /stats: {Error}", statsResult.ErrorMessage);
        }

        // Process rallies response (latest rally featured card)
        var ralliesResult = await ralliesTask;
        if (ralliesResult.Success && ralliesResult.Data?.Items?.Count > 0)
        {
            var rally = ralliesResult.Data.Items[0];
            var locationParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(rally.Region)) locationParts.Add(rally.Region);
            if (!string.IsNullOrWhiteSpace(rally.Country)) locationParts.Add(rally.Country);
            var location = locationParts.Count > 0 ? string.Join(", ", locationParts) : "Location unknown";

            LatestRallyCard = new SummaryCardModel
            {
                Title = "Latest Rally",
                Value = rally.EventName,
                Description = $"{rally.Year} • {location}",
                Url = $"/RallyProfile?id={rally.RowKey}",
                IconClass = "bi-flag-fill",
                IsAvailable = true
            };
        }
        else
        {
            LatestRallyCard = null; // Omit card when no data
            if (!ralliesResult.Success)
            {
                _logger.LogWarning("Failed to load /rallies: {Error}", ralliesResult.ErrorMessage);
            }
        }

        // Process leaderboards response (top driver & top car featured cards)
        var leaderboardsResult = await leaderboardsTask;
        if (leaderboardsResult.Success && leaderboardsResult.Data != null)
        {
            var data = leaderboardsResult.Data;

            // Top Driver
            var topDriver = data.Drivers?.OverallWins?.FirstOrDefault();
            if (topDriver != null)
            {
                var name = $"{topDriver.FirstName} {topDriver.Surname}".Trim();
                TopDriverCard = new SummaryCardModel
                {
                    Title = "Most Successful Driver",
                    Value = name,
                    Description = $"{topDriver.Value} overall wins • {topDriver.Starts} starts",
                    Url = $"/PersonProfile?id={topDriver.PersonRowKey}",
                    IconClass = "bi-trophy-fill",
                    IsAvailable = true
                };
            }

            // Top Car
            var topCar = data.Cars?.OverallWins?.FirstOrDefault();
            if (topCar != null)
            {
                var carName = $"{topCar.Make} {topCar.Model}".Trim();
                TopCarCard = new SummaryCardModel
                {
                    Title = "Most Successful Car",
                    Value = carName,
                    Description = $"{topCar.Value} overall wins • {topCar.Starts} starts",
                    Url = $"/CarProfile?id={topCar.CarRowKey}",
                    IconClass = "bi-car-front-fill",
                    IsAvailable = true
                };
            }
        }
        else
        {
            TopDriverCard = null;
            TopCarCard = null;
            if (!leaderboardsResult.Success)
            {
                _logger.LogWarning("Failed to load /statistics/leaderboards: {Error}", leaderboardsResult.ErrorMessage);
            }
        }
    }

    /// <summary>
    /// Executes an API call with error handling, returning a result wrapper.
    /// </summary>
    private async Task<ApiResult<T>> SafeCallAsync<T>(Func<Task<T>> apiCall, string endpointName) where T : class
    {
        try
        {
            var result = await apiCall();
            return ApiResult<T>.Ok(result);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "HTTP error calling {Endpoint}", endpointName);
            return ApiResult<T>.Fail($"HTTP error: {ex.Message}");
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogWarning(ex, "Timeout calling {Endpoint}", endpointName);
            return ApiResult<T>.Fail("Request timed out");
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogInformation(ex, "Request cancelled for {Endpoint}", endpointName);
            return ApiResult<T>.Fail("Request cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling {Endpoint}", endpointName);
            return ApiResult<T>.Fail("Unexpected error");
        }
    }

    private static void SetUnavailable(params SummaryCardModel[] cards)
    {
        foreach (var card in cards)
        {
            card.Value = "—";
            card.IsAvailable = false;
        }
    }
}
