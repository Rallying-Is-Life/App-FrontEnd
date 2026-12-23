namespace App_FrontEnd.Pages.Shared
{
    public class PageHeaderModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string TitleLevel { get; set; } = "h1";
        public string TitleClass { get; set; }
        public string SubtitleClass { get; set; }
        public string ContainerClass { get; set; }
        public List<PageHeaderAction> Actions { get; set; }

        // Heading hierarchy extension for entity pages
        public string PageType { get; set; }      // Eyebrow label (e.g., "DRIVER", "RALLY", "CAR")
        public string EntityName { get; set; }     // Primary H1 content (e.g., "John Smith", "2024 Plains Rally")
        public string EyebrowLabel { get; set; }   // Alias for PageType for clarity
    }

    public class PageHeaderAction
    {
        public string Text { get; set; }
        public string Url { get; set; }
        public string OnClick { get; set; }
        public string CssClass { get; set; } = "btn btn-outline-primary btn-sm";
    }
}
