using App_FrontEnd.Models;

namespace App_FrontEnd.Pages;

public class StatCardData
{
    public string Title { get; set; } = "";
    public List<RankedItem> Items { get; set; } = new();
    public bool ShowFlag { get; set; }
}