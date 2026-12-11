using BL_Warehouse_Auto.Data;
using BL_Warehouse_Auto.Entities;
using BL_Warehouse_Auto.Shared.DTOs.Product;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Warehouse_Auto.Services
{
    public class ServerProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ServerProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync(string? searchTerm = null)
        {
            var query = _context.Products.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLowerInvariant();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(term) ||
                    p.Sku.ToLower().Contains(term) ||
                    p.Ean.ToLower().Contains(term));
            }

            return await query
                .OrderBy(p => p.Name)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Sku = p.Sku,
                    Ean = p.Ean,
                    Name = p.Name,
                    PurchasePrice = p.PurchasePrice,
                    SellingPrice = p.SellingPrice,
                    ReorderPoint = p.ReorderPoint
                })
                .ToListAsync();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var p = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (p is null) return null;

            return new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Ean = p.Ean,
                Name = p.Name,
                PurchasePrice = p.PurchasePrice,
                SellingPrice = p.SellingPrice,
                ReorderPoint = p.ReorderPoint
            };
        }

        public async Task<ProductDto?> GetProductByEanAsync(string ean)
        {
            var normalizedEan = ean.Trim();
            var p = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Ean == normalizedEan);

            if (p is null) return null;

            return new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Ean = p.Ean,
                Name = p.Name,
                PurchasePrice = p.PurchasePrice,
                SellingPrice = p.SellingPrice,
                ReorderPoint = p.ReorderPoint
            };
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> CreateProductAsync(ProductDto dto)
        {
            var normalizedSku = dto.Sku.Trim().ToUpperInvariant();
            var normalizedEan = dto.Ean.Trim();

            var duplicateExists = await _context.Products
                .IgnoreQueryFilters()
                .AnyAsync(p => p.Sku.ToUpper() == normalizedSku || p.Ean == normalizedEan);

            if (duplicateExists)
            {
                return (false, "A product with the same SKU or EAN barcode already exists.");
            }

            var entity = new Product
            {
                Sku = normalizedSku,
                Ean = normalizedEan,
                Name = dto.Name.Trim(),
                PurchasePrice = dto.PurchasePrice,
                SellingPrice = dto.SellingPrice,
                ReorderPoint = dto.ReorderPoint
            };

            _context.Products.Add(entity);
            await _context.SaveChangesAsync();

            return (true, null);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> UpdateProductAsync(ProductDto dto)
        {
            var entity = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.Id);
            if (entity is null)
            {
                return (false, "Product not found.");
            }

            var normalizedSku = dto.Sku.Trim().ToUpperInvariant();
            var normalizedEan = dto.Ean.Trim();

            var duplicateExists = await _context.Products
                .IgnoreQueryFilters()
                .AnyAsync(p => p.Id != dto.Id && (p.Sku.ToUpper() == normalizedSku || p.Ean == normalizedEan));

            if (duplicateExists)
            {
                return (false, "Another product already uses this SKU or EAN barcode.");
            }

            entity.Sku = normalizedSku;
            entity.Ean = normalizedEan;
            entity.Name = dto.Name.Trim();
            entity.PurchasePrice = dto.PurchasePrice;
            entity.SellingPrice = dto.SellingPrice;
            entity.ReorderPoint = dto.ReorderPoint;

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> DeleteProductAsync(int id)
        {
            var entity = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (entity is null)
            {
                return (false, "Product not found.");
            }

            var hasStockOnHand = await _context.LocationStocks
                .AnyAsync(ls => ls.ProductId == id && ls.QuantityOnHand > 0);

            if (hasStockOnHand)
            {
                return (false, "Cannot delete a product that still has stock on hand in warehouses or stores.");
            }

            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
            return (true, null);
        }
    }
}
