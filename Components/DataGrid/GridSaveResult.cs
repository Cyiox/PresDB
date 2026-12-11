// File: Components/DataGrid/GridSaveResult.cs
using Microsoft.AspNetCore.Components.Forms;

namespace Shared.Components.DataGrid
{
    public class GridSaveResult
    {
        public bool Success { get; set; }
  
        public Dictionary<object, List<GridValidationMessage>> GridValidationMessages { get; set; } = new();


    }
}
