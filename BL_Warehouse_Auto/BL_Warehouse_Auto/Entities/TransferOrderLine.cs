namespace BL_Warehouse_Auto.Entities
{
    public class TransferOrderLine
    {
        public int Id { get; set; }
        public int TransferOrderId { get; set; }
        public TransferOrder TransferOrder { get; set; } = default!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public int RequestedQuantity { get; set; }
        public int ShippedQuantity { get; set; }
        public int ReceivedQuantity { get; set; }
    }
}
