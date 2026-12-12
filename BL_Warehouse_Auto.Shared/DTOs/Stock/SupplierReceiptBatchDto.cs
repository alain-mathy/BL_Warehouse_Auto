using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Stock
{
    public class SupplierReceiptBatchDto
    {
        [Required(ErrorMessage = "Destination warehouse is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a central warehouse.")]
        public int WarehouseLocationId { get; set; }

        [Required(ErrorMessage = "Supplier reference / PO number is required.")]
        [MaxLength(100)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Notes { get; set; }

        [MinLength(1, ErrorMessage = "Add at least one product line to the receipt.")]
        public List<SupplierReceiptLineDto> Lines { get; set; } = new();
    }
}
