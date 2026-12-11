using BL_Warehouse_Auto.Shared.Enums;

namespace BL_Warehouse_Auto.Entities
{
    public class StockMovement
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public MovementType Type { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public int? SourceLocationId { get; set; }
        public Location? SourceLocation { get; set; }

        public int? DestinationLocationId { get; set; }
        public Location? DestinationLocation { get; set; }

        public int Quantity { get; set; } // always positive, the direction is determined by the Type property
        public string ReferenceNumber { get; set; } = string.Empty;
        public string? Reason { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = default!;
    }
}
