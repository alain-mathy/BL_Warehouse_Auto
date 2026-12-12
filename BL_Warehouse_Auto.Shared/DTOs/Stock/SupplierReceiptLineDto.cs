using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Stock
{
    public class SupplierReceiptLineDto
    {
        public int ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Ean { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPurchasePrice { get; set; }

        [Range(1, 100000, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } = 1;

        public decimal LineTotal => UnitPurchasePrice * Quantity;
    }
}
