using Microsoft.AspNetCore.Components;

namespace Shared.Components.DataGrid
{
    public class GridColumn<TItem>
    {
        public string Header { get; set; } = "";
        public string SortField { get; set; } = "";
        public RenderFragment<TItem> DisplayTemplate { get; set; } = default!;      
        public Func<TItem, bool, RenderFragment> EditTemplate { get; set; } = default!;
        public bool ShowTotal { get; set; } = false;
        public string? TotalFormat { get; set; } // e.g., "C" for currency
        public string? TotalRowText { get; set; } // e.g., "Total Receipts"
    }
}
