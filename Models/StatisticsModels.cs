namespace App_FrontEnd.Models;

public class RankedItem
{
    public int Rank { get; set; }
    public string Name { get; set; } = "";
    public string FlagCode { get; set; } = "";
    public int Value { get; set; }
    public int Starts { get; set; }
    public double WinRate { get; set; }
    public string ProfileUrl { get; set; } = "";
    public bool IsPerson { get; set; }
    public string VRM { get; set; } = "";
}

// Response DTOs matching API
public class StatisticsResponse
{
    public CategoryStats Drivers { get; set; } = new();
    public CategoryStats CoDrivers { get; set; } = new();
    public CarCategoryStats Cars { get; set; } = new();
    public WoodenSpoonsStats WoodenSpoons { get; set; } = new();
    public BogeyTimesStats BogeyTimes { get; set; } = new();
    public EventsEnteredStats EventsEntered { get; set; } = new();
    public EventsFinishedStats EventsFinished { get; set; } = new();
    public DateTimeOffset GeneratedAt { get; set; }
}

public class CategoryStats
{
    public List<RankedPerson> OverallWins { get; set; } = new();
    public List<RankedPerson> ClassWins { get; set; } = new();
}

public class CarCategoryStats
{
    public List<RankedCar> OverallWins { get; set; } = new();
    public List<RankedCar> ClassWins { get; set; } = new();
}

public class WoodenSpoonsStats
{
    public List<RankedPerson> Drivers { get; set; } = new();
    public List<RankedPerson> CoDrivers { get; set; } = new();
    public List<RankedCar> Cars { get; set; } = new();
}

public class BogeyTimesStats
{
    public List<RankedPerson> Drivers { get; set; } = new();
    public List<RankedPerson> CoDrivers { get; set; } = new();
    public List<RankedCar> Cars { get; set; } = new();
}

public class EventsEnteredStats
{
    public List<RankedPerson> Drivers { get; set; } = new();
    public List<RankedPerson> CoDrivers { get; set; } = new();
    public List<RankedCar> Cars { get; set; } = new();
}

public class EventsFinishedStats
{
    public List<RankedPerson> Drivers { get; set; } = new();
    public List<RankedPerson> CoDrivers { get; set; } = new();
    public List<RankedCar> Cars { get; set; } = new();
}

public class RankedPerson
{
    public int Rank { get; set; }
    public string PersonRowKey { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string Surname { get; set; } = "";
    public string FlagCode { get; set; } = "";
    public int Value { get; set; }
    public int Starts { get; set; }
    public double WinRate { get; set; }
}

public class RankedCar
{
    public int Rank { get; set; }
    public string VRM { get; set; } = "";
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public string CarRowKey { get; set; } = "";
    public int Value { get; set; }
    public int Starts { get; set; }
    public double WinRate { get; set; }
}