using BL_Warehouse_Auto.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Stock
{
    public class LocationStockDto
    {
        public int LocationId { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        public LocationType LocationType { get; set; }

        public int ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Ean { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int ReorderPoint { get; set; }

        public int QuantityOnHand { get; set; }
        public int QuantityReserved { get; set; }
        public int AvailableQuantity => QuantityOnHand - QuantityReserved;
        public bool IsLowStock => AvailableQuantity <= ReorderPoint;
    }
}
