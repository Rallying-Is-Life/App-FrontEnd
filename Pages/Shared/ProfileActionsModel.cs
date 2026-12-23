namespace App_FrontEnd.Pages.Shared
{
    public class ProfileActionsModel
    {
        public List<PageHeaderAction> Actions { get; set; } = new();
        public string ContainerClass { get; set; } = "d-flex gap-2 flex-wrap";
    }
}
