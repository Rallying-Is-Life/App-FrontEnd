namespace App_FrontEnd.Models
{
    /// <summary>
    /// Response from DVLA Vehicle Enquiry Service API.
    /// </summary>
    public class DvlaVehicleResponse
    {
        public string RegistrationNumber { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public int? EngineCapacity { get; set; }
        public string Colour { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public int? YearOfFirstRegistration { get; set; }
        public int? YearOfManufacture { get; set; }
        public int? Co2Emissions { get; set; }
        public string EuroStatus { get; set; } = string.Empty;
        public string MotStatus { get; set; } = string.Empty;
        public string TaxStatus { get; set; } = string.Empty;
        public string VehicleStatus { get; set; } = string.Empty;
        public bool MarkedAsScrapped { get; set; }
        public bool MarkedForExport { get; set; }
        public int? RevenueWeight { get; set; }
        public string TypeApproval { get; set; } = string.Empty;
        public string WheelPlan { get; set; } = string.Empty;
        public string RealDrivingEmissions { get; set; } = string.Empty;
        public bool AutomatedVehicle { get; set; }
        public string ArtEndDate { get; set; } = string.Empty;
        public string DateOfLastV5CIssued { get; set; } = string.Empty;
        public int? MonthOfFirstRegistration { get; set; }
        public int? MonthOfFirstRegistrationWithDVLA { get; set; }
        public string TaxDueDate { get; set; } = string.Empty;
        public string MotExpiry { get; set; } = string.Empty;
    }

    /// <summary>
    /// DVLA lookup request model.
    /// </summary>
    public class DvlaLookupRequest
    {
        public string Vrm { get; set; } = string.Empty;
    }

    /// <summary>
    /// Error codes returned by DVLA lookup operations.
    /// </summary>
    public enum DvlaErrorCode
    {
        InvalidFormat,
        NotFound,
        RateLimited,
        ServerError,
        NetworkError,
        Unknown
    }

    /// <summary>
    /// Result of a DVLA vehicle lookup operation.
    /// </summary>
    public record DvlaLookupResult
    {
        public bool Success { get; init; }
        public DvlaVehicleResponse? Data { get; init; }
        public string? ErrorMessage { get; init; }
        public DvlaErrorCode? ErrorCode { get; init; }

        public static DvlaLookupResult Ok(DvlaVehicleResponse data) =>
            new() { Success = true, Data = data };

        public static DvlaLookupResult Fail(DvlaErrorCode code, string message) =>
            new() { Success = false, ErrorCode = code, ErrorMessage = message };
    }

    /// <summary>
    /// Car DVLA status enum for display.
    /// </summary>
    public enum CarDvlaStatus
    {
        DeadScrapped,
        Exported,
        AliveTaxedAndMotd,
        AliveTaxedNoMot,
        NonUk,
        Unknown,
        Unavailable
    }
}
