using BL_Warehouse_Auto.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Transfers
{
    public class TransferOrderListDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int SourceLocationId { get; set; }
        public string SourceLocationDisplay { get; set; } = string.Empty;
        public int DestinationLocationId { get; set; }
        public string DestinationLocationDisplay { get; set; } = string.Empty;
        public TransferStatus Status { get; set; }
        public int TotalLines { get; set; }
        public int TotalUnitsRequested { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? ReceivedAt { get; set; }
        public string RequestedByUserName { get; set; } = string.Empty;
        public List<TransferOrderLineDto> Lines { get; set; } = new();
    }
}
