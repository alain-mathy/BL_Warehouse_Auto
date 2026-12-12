using BL_Warehouse_Auto.Data;
using BL_Warehouse_Auto.Entities;
using BL_Warehouse_Auto.Shared.DTOs.Stock;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Warehouse_Auto.Services
{
    public class ServerStockService : IStockService
    {
        private readonly AppDbContext _context;

        public ServerStockService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<LocationStockDto>> GetStockLevelsAsync(int? locationId = null, bool lowStockOnly = false)
        {
            var query = _context.LocationStocks
                .AsNoTracking()
                .Include(ls => ls.Location)
                .Include(ls => ls.Product)
                .Where(ls => ls.Location.IsActive);

            if (locationId.HasValue && locationId.Value > 0)
            {
                query = query.Where(ls => ls.LocationId == locationId.Value);
            }

            if (lowStockOnly)
            {
                query = query.Where(ls => (ls.QuantityOnHand - ls.QuantityReserved) <= ls.Product.ReorderPoint);
            }

            return await query
                .OrderBy(ls => ls.Location.Type)
                .ThenBy(ls => ls.Location.Name)
                .ThenBy(ls => ls.Product.Name)
                .Select(ls => new LocationStockDto
                {
                    LocationId = ls.LocationId,
                    LocationCode = ls.Location.Code,
                    LocationName = ls.Location.Name,
                    LocationType = ls.Location.Type,
                    ProductId = ls.ProductId,
                    Sku = ls.Product.Sku,
                    Ean = ls.Product.Ean,
                    ProductName = ls.Product.Name,
                    ReorderPoint = ls.Product.ReorderPoint,
                    QuantityOnHand = ls.QuantityOnHand,
                    QuantityReserved = ls.QuantityReserved
                })
                .ToListAsync();
        }

        public async Task<List<StockMovementDto>> GetMovementsAsync(int? locationId = null, int? productId = null, MovementType? type = null)
        {
            var query = _context.StockMovements
                .AsNoTracking()
                .Include(sm => sm.Product)
                .Include(sm => sm.SourceLocation)
                .Include(sm => sm.DestinationLocation)
                .Include(sm => sm.User)
                .AsQueryable();

            if (locationId.HasValue && locationId.Value > 0)
            {
                query = query.Where(sm => sm.SourceLocationId == locationId.Value || sm.DestinationLocationId == locationId.Value);
            }

            if (productId.HasValue && productId.Value > 0)
            {
                query = query.Where(sm => sm.ProductId == productId.Value);
            }

            if (type.HasValue)
            {
                query = query.Where(sm => sm.Type == type.Value);
            }

            return await query
                .OrderByDescending(sm => sm.CreatedAt)
                .Take(250)
                .Select(sm => new StockMovementDto
                {
                    Id = sm.Id,
                    CreatedAt = sm.CreatedAt,
                    Type = sm.Type,
                    ProductSku = sm.Product.Sku,
                    ProductName = sm.Product.Name,
                    SourceLocationDisplay = sm.SourceLocation != null ? $"[{sm.SourceLocation.Code}] {sm.SourceLocation.Name}" : null,
                    DestinationLocationDisplay = sm.DestinationLocation != null ? $"[{sm.DestinationLocation.Code}] {sm.DestinationLocation.Name}" : null,
                    Quantity = sm.Quantity,
                    ReferenceNumber = sm.ReferenceNumber,
                    Reason = sm.Reason,
                    UserName = $"{sm.User.FirstName} {sm.User.LastName}".Trim()
                })
                .ToListAsync();
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> RecordMovementAsync(RecordStockMovementDto dto, int userId)
        {
            if (dto.Quantity == 0)
            {
                return (false, "Quantity cannot be zero.");
            }

            var location = await _context.Locations.FirstOrDefaultAsync(l => l.Id == dto.LocationId && l.IsActive);
            if (location is null)
            {
                return (false, "Selected location does not exist or is inactive.");
            }

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId);
            if (product is null)
            {
                return (false, "Selected product does not exist.");
            }

            int signedDelta;
            int? sourceLocationId = null;
            int? destinationLocationId = null;

            switch (dto.Type)
            {
                case MovementType.SupplierReceipt:
                    if (location.Type != LocationType.Warehouse)
                    {
                        return (false, "Supplier receipts can only be recorded at a central Warehouse.");
                    }
                    if (dto.Quantity <= 0)
                    {
                        return (false, "Receipt quantity must be greater than zero.");
                    }
                    signedDelta = dto.Quantity;
                    destinationLocationId = location.Id;
                    break;

                case MovementType.CustomerSale:
                    if (dto.Quantity <= 0)
                    {
                        return (false, "Sale quantity must be greater than zero.");
                    }
                    signedDelta = -dto.Quantity;
                    sourceLocationId = location.Id;
                    break;

                case MovementType.InventoryAdjustment:
                    signedDelta = dto.Quantity;
                    if (signedDelta > 0)
                    {
                        destinationLocationId = location.Id;
                    }
                    else
                    {
                        sourceLocationId = location.Id;
                    }
                    break;

                default:
                    return (false, "Use the Transfer Orders module for inter-location transfers.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var stock = await _context.LocationStocks
                    .FirstOrDefaultAsync(ls => ls.LocationId == dto.LocationId && ls.ProductId == dto.ProductId);

                if (stock is null)
                {
                    if (signedDelta < 0)
                    {
                        return (false, "Insufficient available stock at this location.");
                    }

                    stock = new LocationStock
                    {
                        LocationId = dto.LocationId,
                        ProductId = dto.ProductId,
                        QuantityOnHand = 0,
                        QuantityReserved = 0
                    };
                    _context.LocationStocks.Add(stock);
                }

                var availableStock = stock.QuantityOnHand - stock.QuantityReserved;
                if (signedDelta < 0 && availableStock + signedDelta < 0)
                {
                    return (false, $"Insufficient available stock (Available: {availableStock}, Requested deduction: {Math.Abs(signedDelta)}).");
                }

                stock.QuantityOnHand += signedDelta;

                var movement = new StockMovement
                {
                    CreatedAt = DateTime.UtcNow,
                    Type = dto.Type,
                    ProductId = dto.ProductId,
                    SourceLocationId = sourceLocationId,
                    DestinationLocationId = destinationLocationId,
                    Quantity = Math.Abs(dto.Quantity), // Always positive per entity rule
                    ReferenceNumber = string.IsNullOrWhiteSpace(dto.ReferenceNumber)
                        ? $"MOV-{DateTime.UtcNow:yyyyMMddHHmmss}"
                        : dto.ReferenceNumber.Trim(),
                    Reason = dto.Reason?.Trim(),
                    UserId = userId
                };

                _context.StockMovements.Add(movement);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, null);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return (false, "Stock was modified concurrently by another user. Please refresh and try again.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Database error while recording movement: {ex.Message}");
            }
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> RecordSupplierReceiptBatchAsync(SupplierReceiptBatchDto dto, int userId)
        {
            if (dto.Lines is null || dto.Lines.Count == 0)
            {
                return (false, "At least one product line is required.");
            }

            var warehouse = await _context.Locations
                .FirstOrDefaultAsync(l => l.Id == dto.WarehouseLocationId && l.IsActive);

            if (warehouse is null || warehouse.Type != LocationType.Warehouse)
            {
                return (false, "Supplier receipts can only be recorded at an active central Warehouse.");
            }

            // Group duplicate product lines if the same SKU was added twice
            var consolidatedLines = dto.Lines
                .GroupBy(l => l.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity)
                })
                .ToList();

            if (consolidatedLines.Any(l => l.TotalQuantity <= 0))
            {
                return (false, "All line quantities must be greater than zero.");
            }

            var productIds = consolidatedLines.Select(l => l.ProductId).ToList();
            var validProductIds = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .Select(p => p.Id)
                .ToListAsync();

            if (validProductIds.Count != productIds.Count)
            {
                return (false, "One or more selected products do not exist.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var refNumber = string.IsNullOrWhiteSpace(dto.ReferenceNumber)
                    ? $"RCP-{DateTime.UtcNow:yyyyMMdd-HHmmss}"
                    : dto.ReferenceNumber.Trim();

                foreach (var line in consolidatedLines)
                {
                    var stock = await _context.LocationStocks
                        .FirstOrDefaultAsync(ls => ls.LocationId == warehouse.Id && ls.ProductId == line.ProductId);

                    if (stock is null)
                    {
                        stock = new LocationStock
                        {
                            LocationId = warehouse.Id,
                            ProductId = line.ProductId,
                            QuantityOnHand = 0,
                            QuantityReserved = 0
                        };
                        _context.LocationStocks.Add(stock);
                    }

                    stock.QuantityOnHand += line.TotalQuantity;

                    var movement = new StockMovement
                    {
                        CreatedAt = DateTime.UtcNow,
                        Type = MovementType.SupplierReceipt,
                        ProductId = line.ProductId,
                        SourceLocationId = null,
                        DestinationLocationId = warehouse.Id,
                        Quantity = line.TotalQuantity,
                        ReferenceNumber = refNumber,
                        Reason = dto.Notes?.Trim(),
                        UserId = userId
                    };

                    _context.StockMovements.Add(movement);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, null);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return (false, "Stock was modified concurrently by another user. Please try again.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Database error while recording supplier receipt: {ex.Message}");
            }
        }

    }
}
