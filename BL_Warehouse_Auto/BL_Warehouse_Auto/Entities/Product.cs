namespace BL_Warehouse_Auto.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Ean { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int ReorderPoint { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ICollection<LocationStock> Stocks { get; set; } = new List<LocationStock>();
    }
}
