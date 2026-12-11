using BL_Warehouse_Auto.Shared.Enums;

namespace BL_Warehouse_Auto.Entities
{
    public class TransferOrder
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty; // ex: TRF-2026-0001
        public TransferStatus Status { get; set; } = TransferStatus.Requested;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ShippedAt { get; set; }
        public DateTime? ReceivedAt { get; set; }

        public int SourceLocationId { get; set; }
        public Location SourceLocation { get; set; } = default!;

        public int DestinationLocationId { get; set; }
        public Location DestinationLocation { get; set; } = default!;

        public int RequestedByUserId { get; set; }
        public User RequestedByUser { get; set; } = default!;

        public ICollection<TransferOrderLine> Lines { get; set; } = new List<TransferOrderLine>();
    }
}
