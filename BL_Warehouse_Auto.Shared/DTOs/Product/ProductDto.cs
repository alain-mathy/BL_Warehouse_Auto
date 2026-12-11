using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "SKU is required.")]
        [MaxLength(50, ErrorMessage = "SKU cannot exceed 50 characters.")]
        public string Sku { get; set; } = string.Empty;

        [Required(ErrorMessage = "EAN barcode is required.")]
        [MaxLength(50, ErrorMessage = "EAN cannot exceed 50 characters.")]
        public string Ean { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product name is required.")]
        [MaxLength(200, ErrorMessage = "Product name cannot exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 999999.99, ErrorMessage = "Purchase price must be greater than 0.")]
        public decimal PurchasePrice { get; set; }

        [Range(0.01, 999999.99, ErrorMessage = "Selling price must be greater than 0.")]
        public decimal SellingPrice { get; set; }

        [Range(0, 100000, ErrorMessage = "Reorder point must be 0 or greater.")]
        public int ReorderPoint { get; set; } = 10;

        public decimal Margin => SellingPrice - PurchasePrice;
        public decimal MarginPercentage => PurchasePrice > 0 ? Math.Round((Margin / PurchasePrice) * 100, 1) : 0;
    }
}
