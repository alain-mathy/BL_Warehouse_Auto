using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Transfers
{
    public class CreateTransferLineDto
    {
        public int ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Ean { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int AvailableAtWarehouse { get; set; }

        [Range(1, 100000, ErrorMessage = "Quantity must be at least 1.")]
        public int RequestedQuantity { get; set; } = 1;
    }
}
