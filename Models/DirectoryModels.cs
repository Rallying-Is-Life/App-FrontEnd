namespace App_FrontEnd.Models;

public class CountResp
{
    public int count { get; set; }
}

public class PagedResponse<T>
{
    public int count { get; set; }
    public List<T> items { get; set; } = new();
}

public class PersonItem
{
    public string personRowKey { get; set; }
    public string firstName { get; set; }
    public string surname { get; set; }
    public string? nickname { get; set; }
    public string? nicknamePosition { get; set; }
    public string displayName { get; set; }
    public string nationality { get; set; }
    public string flagCode { get; set; }
    public int eventCount { get; set; }
}

public class PeopleResp
{
    public List<PersonItem> items { get; set; }
}
