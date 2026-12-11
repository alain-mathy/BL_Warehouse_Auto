using BL_Warehouse_Auto.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Stock
{
    public class RecordStockMovementDto
    {
        [Required(ErrorMessage = "Location is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid location.")]
        public int LocationId { get; set; }

        [Required(ErrorMessage = "Product is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid product.")]
        public int ProductId { get; set; }

        [Required]
        public MovementType Type { get; set; } = MovementType.SupplierReceipt;

        /// <summary>
        /// Positive for SupplierReceipt and CustomerSale; positive or negative for InventoryAdjustment.
        /// </summary>
        [Required(ErrorMessage = "Quantity is required.")]
        public int Quantity { get; set; }

        [MaxLength(100)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Reason { get; set; }
    }
}
