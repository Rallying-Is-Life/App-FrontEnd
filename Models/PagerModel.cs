namespace App_FrontEnd.Models;

public class PagerModel
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }
    public int? FilteredCount { get; set; }
    public string SearchQuery { get; set; } = "";
    public string PageName { get; set; } = "";

    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public int StartItem => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int EndItem => Math.Min(Page * PageSize, TotalCount);

    public int StartPage => Math.Max(1, Page - 2);
    public int EndPage => Math.Min(TotalPages, Page + 2);

    public string PageUrl(int pageNumber)
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = pageNumber.ToString(),
            ["pageSize"] = PageSize.ToString()
        };
        if (!string.IsNullOrEmpty(SearchQuery))
            query["q"] = SearchQuery;

        var queryString = string.Join("&", query.Where(kvp => kvp.Value != null).Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value!)}"));
        return $"/{PageName}?{queryString}";
    }
}
