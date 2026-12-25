namespace App_FrontEnd.Pages.Shared
{
    public class DataTableModel
    {
        public List<DataTableColumn> Headers { get; set; }
        public List<DataTableRow> Rows { get; set; }
        public bool Responsive { get; set; } = true;
        public bool Sm { get; set; } = true;
        public bool Striped { get; set; } = true;
        public bool Hover { get; set; } = true;
        public bool Bordered { get; set; } = true;
        public bool Rounded { get; set; } = true;
        public bool DarkHeader { get; set; } = true;
        public App_FrontEnd.Models.PagerModel Pager { get; set; }
        public string EmptyMessage { get; set; } = "No data available.";
        public bool Loading { get; set; } = false;
    }

    public class DataTableColumn
    {
        public string Title { get; set; }
        public string CssClass { get; set; }
        public string Width { get; set; }
        public bool Visible { get; set; } = true;
        /// <summary>
        /// CSS classes for responsive visibility (e.g., "d-tablet-none", "d-mobile-none")
        /// </summary>
        public string ResponsiveCssClass { get; set; }
    }

    public class DataTableCell
    {
        public string Content { get; set; }
        public string CssClass { get; set; }
        public bool IsHeader { get; set; }
        /// <summary>
        /// CSS classes for responsive visibility (e.g., "d-tablet-none", "d-mobile-none")
        /// </summary>
        public string ResponsiveCssClass { get; set; }
    }

    public class DataTableRow
    {
        public string CssClass { get; set; }
        public List<DataTableCell> Cells { get; set; } = new();
    }
}
