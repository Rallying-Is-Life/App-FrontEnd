namespace App_FrontEnd.Pages.Shared
{
    public class ProfileHeaderModel : PageHeaderModel
    {
        /// <summary>
        /// URL to logo/image for the entity.
        /// </summary>
        public string LogoUrl { get; set; }

        /// <summary>
        /// Alt text for the logo image.
        /// </summary>
        public string LogoAlt { get; set; }

        /// <summary>
        /// CSS class for logo sizing (e.g., "ril-logo-car", "ril-logo-rally", "ril-logo-club").
        /// </summary>
        public string LogoCssClass { get; set; } = "ril-logo-profile";

        /// <summary>
        /// Icon class (e.g., "bi bi-person") as alternative to logo.
        /// </summary>
        public string IconClass { get; set; }

        /// <summary>
        /// Color class for the icon (e.g., "text-primary", "text-success").
        /// </summary>
        public string IconColor { get; set; }

        /// <summary>
        /// Meta information items displayed below the title.
        /// </summary>
        public List<ProfileMetaItem> MetaItems { get; set; }

        /// <summary>
        /// Badges to display in the header.
        /// </summary>
        public List<ProfileBadge> Badges { get; set; }

        /// <summary>
        /// Breadcrumb navigation for the profile page.
        /// </summary>
        public BreadcrumbModel Breadcrumb { get; set; }

        /// <summary>
        /// Convenience property: true if EntityName is set.
        /// </summary>
        public bool HasEntityName => !string.IsNullOrEmpty(EntityName);

        /// <summary>
        /// Convenience property: true if EyebrowLabel/PageType is set.
        /// </summary>
        public bool HasEyebrow => !string.IsNullOrEmpty(EyebrowLabel ?? PageType);

        /// <summary>
        /// Convenience property: true if LogoUrl is set.
        /// </summary>
        public bool HasLogo => !string.IsNullOrEmpty(LogoUrl);

        /// <summary>
        /// Convenience property: true if MetaItems has any items.
        /// </summary>
        public bool HasMeta => MetaItems?.Any() == true;

        /// <summary>
        /// Convenience property: true if Badges has any items.
        /// </summary>
        public bool HasBadges => Badges?.Any() == true;

        /// <summary>
        /// Convenience property: true if Actions has any items.
        /// </summary>
        public bool HasActions => Actions?.Any() == true;

        /// <summary>
        /// Convenience property: true if Breadcrumb is set.
        /// </summary>
        public bool HasBreadcrumb => Breadcrumb != null;
    }

    public class ProfileMetaItem
    {
        public string Label { get; set; }
        public string Value { get; set; }
        public string FlagCode { get; set; }
    }

    public class ProfileBadge
    {
        public string Text { get; set; }
        public string Variant { get; set; } = "secondary";
        public string Size { get; set; } = "normal";

        public string CssClass => $"badge badge-{Variant} badge-{Size}";
    }
}
