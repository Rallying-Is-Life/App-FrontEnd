namespace App_FrontEnd.Pages.Shared
{
    public class ClubLogoModel
    {
        /// <summary>
        /// URL to the club logo image.
        /// </summary>
        public string LogoUrl { get; set; }

        /// <summary>
        /// Club name.
        /// </summary>
        public string ClubName { get; set; }

        /// <summary>
        /// Row key for linking to club profile.
        /// </summary>
        public string RowKey { get; set; }
    }
}
