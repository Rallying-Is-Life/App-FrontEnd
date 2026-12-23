namespace App_FrontEnd.Pages.Shared
{
    /// <summary>
    /// View model for the directory summary bar showing counts and clear-filters action.
    /// </summary>
    public class DirectorySummaryModel
    {
        /// <summary>
        /// Total number of entities in the directory (unfiltered).
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Number of entities after filtering (optional).
        /// </summary>
        public int? FilteredCount { get; set; }

        /// <summary>
        /// Current search query (if any).
        /// </summary>
        public string SearchQuery { get; set; } = "";

        /// <summary>
        /// URL to clear filters (typically the base directory URL).
        /// </summary>
        public string ClearUrl { get; set; } = "";

        /// <summary>
        /// Plural entity name for display (e.g., "Rallies", "Drivers", "Cars").
        /// </summary>
        public string EntityName { get; set; } = "";
    }
}
