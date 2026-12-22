namespace App_FrontEnd.Pages.Shared
{
    /// <summary>
    /// View model for a summary metric card on the Home page dashboard.
    /// </summary>
    public class SummaryCardModel
    {
        /// <summary>
        /// Card title/label (e.g., "Total Rallies").
        /// </summary>
        public string Title { get; set; } = "";

        /// <summary>
        /// Formatted display value (e.g., "1,234" or "—" for unavailable).
        /// </summary>
        public string Value { get; set; } = "";

        /// <summary>
        /// Optional description/subtitle.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Optional navigation URL. When set, the card renders as a link.
        /// </summary>
        public string? Url { get; set; }

        /// <summary>
        /// Optional Bootstrap Icons class (e.g., "bi-trophy-fill").
        /// </summary>
        public string? IconClass { get; set; }

        /// <summary>
        /// Whether the data is available. False = API failed or unavailable.
        /// </summary>
        public bool IsAvailable { get; set; } = true;

        /// <summary>
        /// Additional CSS classes for the card wrapper.
        /// </summary>
        public string CssClass { get; set; } = "card summary-card h-100";
    }
}
