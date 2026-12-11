namespace BL_Warehouse_Auto.Entities
{
    public class LocationStock
    {
        public int LocationId { get; set; }
        public Location Location { get; set; } = default!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public int QuantityOnHand { get; set; }
        public int QuantityReserved { get; set; }
        public byte[] RowVersion { get; set; } = Array.Empty<byte>(); 
    }
}
