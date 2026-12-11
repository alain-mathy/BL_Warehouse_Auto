using BL_Warehouse_Auto.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Location
{
    public class LocationLookupDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public LocationType Type { get; set; }

        public string DisplayName => $"[{Code}] {Name} ({Type})";
    }
}
