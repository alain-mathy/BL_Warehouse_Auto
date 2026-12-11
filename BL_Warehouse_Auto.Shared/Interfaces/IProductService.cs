using BL_Warehouse_Auto.Shared.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllProductsAsync(string? searchTerm = null);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto?> GetProductByEanAsync(string ean);
        Task<(bool Succeeded, string? ErrorMessage)> CreateProductAsync(ProductDto dto);
        Task<(bool Succeeded, string? ErrorMessage)> UpdateProductAsync(ProductDto dto);
        Task<(bool Succeeded, string? ErrorMessage)> DeleteProductAsync(int id);
    }
}
