using BL_Warehouse_Auto.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Stock
{
    public class StockMovementDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public MovementType Type { get; set; }

        public string ProductSku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;

        public string? SourceLocationDisplay { get; set; }
        public string? DestinationLocationDisplay { get; set; }

        public int Quantity { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
        public string? Reason { get; set; }
        public string UserName { get; set; } = string.Empty;

        public bool IsInbound => Type is MovementType.SupplierReceipt or MovementType.StoreTransferIn;
        public bool IsOutbound => Type is MovementType.StoreTransferOut or MovementType.CustomerSale;
    }
}
