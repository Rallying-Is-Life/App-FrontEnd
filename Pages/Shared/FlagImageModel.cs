namespace App_FrontEnd.Pages.Shared
{
    public class FlagImageModel
    {
        /// <summary>
        /// Country/region code for the flag (e.g., "gb", "gb-wls", "fr").
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Accessible label for the flag image.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Additional CSS classes for the flag image.
        /// </summary>
        public string CssClass { get; set; }

        /// <summary>
        /// Whether to use lazy loading. Default is true.
        /// </summary>
        public bool Lazy { get; set; } = true;
    }
}
