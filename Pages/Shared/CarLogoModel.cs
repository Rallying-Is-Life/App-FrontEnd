namespace App_FrontEnd.Pages.Shared
{
    public class CarLogoModel
    {
        /// <summary>
        /// Car manufacturer (e.g., "Ford", "Alfa Romeo").
        /// </summary>
        public string Make { get; set; }

        /// <summary>
        /// Car model (e.g., "Fiesta Rally3", "Puma Rally1").
        /// </summary>
        public string Model { get; set; }

        /// <summary>
        /// Row key for linking to car profile.
        /// </summary>
        public string RowKey { get; set; }
    }
}
