namespace App_FrontEnd.Pages.Shared
{
    public class StatusBadgeModel
    {
        /// <summary>
        /// Status text (e.g., "Finished", "Retired", "Running").
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Explicit text to display (overrides Status).
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Variant for theme-aware badges: success, danger, warning, info, dark, secondary, primary.
        /// </summary>
        public string Variant { get; set; }

        /// <summary>
        /// Size variant: normal, sm, lg.
        /// </summary>
        public string Size { get; set; } = "normal";

        /// <summary>
        /// Whether to use design tokens (true) or legacy Bootstrap classes (false).
        /// </summary>
        public bool UseDesignTokens { get; set; } = true;

        /// <summary>
        /// Additional CSS classes.
        /// </summary>
        public string CssClass { get; set; }
    }
}
