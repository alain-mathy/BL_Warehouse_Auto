using BL_Warehouse_Auto.Data;
using BL_Warehouse_Auto.Entities;
using BL_Warehouse_Auto.Shared.DTOs.Transfers;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Warehouse_Auto.Services
{
    public class ServerTransferService : ITransferService
    {
        private readonly AppDbContext _context;

        public ServerTransferService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TransferOrderListDto>> GetAllTransfersAsync(TransferStatus? statusFilter = null)
        {
            var query = _context.TransferOrders
                .AsNoTracking()
                .Include(t => t.SourceLocation)
                .Include(t => t.DestinationLocation)
                .Include(t => t.RequestedByUser)
                .Include(t => t.Lines)
                    .ThenInclude(l => l.Product)
                .AsQueryable();

            if (statusFilter.HasValue)
            {
                query = query.Where(t => t.Status == statusFilter.Value);
            }

            return await query
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TransferOrderListDto
                {
                    Id = t.Id,
                    OrderNumber = t.OrderNumber,
                    SourceLocationId = t.SourceLocationId,
                    SourceLocationDisplay = $"[{t.SourceLocation.Code}] {t.SourceLocation.Name}",
                    DestinationLocationId = t.DestinationLocationId,
                    DestinationLocationDisplay = $"[{t.DestinationLocation.Code}] {t.DestinationLocation.Name}",
                    Status = t.Status,
                    TotalLines = t.Lines.Count,
                    TotalUnitsRequested = t.Lines.Sum(l => l.RequestedQuantity),
                    CreatedAt = t.CreatedAt,
                    ShippedAt = t.ShippedAt,
                    ReceivedAt = t.ReceivedAt,
                    RequestedByUserName = $"{t.RequestedByUser.FirstName} {t.RequestedByUser.LastName}".Trim(),
                    Lines = t.Lines.Select(l => new TransferOrderLineDto
                    {
                        Id = l.Id,
                        ProductId = l.ProductId,
                        Sku = l.Product.Sku,
                        Ean = l.Product.Ean,
                        ProductName = l.Product.Name,
                        RequestedQuantity = l.RequestedQuantity,
                        ShippedQuantity = l.ShippedQuantity,
                        ReceivedQuantity = l.ReceivedQuantity
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<TransferOrderListDto?> GetTransferByIdAsync(int id)
        {
            var list = await GetAllTransfersAsync();
            return list.FirstOrDefault(t => t.Id == id);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> CreateTransferAsync(CreateTransferOrderDto dto, int userId)
        {
            if (dto.SourceLocationId == dto.DestinationLocationId)
            {
                return (false, "Source warehouse and destination store must be different.");
            }

            if (dto.Lines is null || dto.Lines.Count == 0)
            {
                return (false, "At least one product line is required.");
            }

            var source = await _context.Locations.FirstOrDefaultAsync(l => l.Id == dto.SourceLocationId && l.IsActive);
            var destination = await _context.Locations.FirstOrDefaultAsync(l => l.Id == dto.DestinationLocationId && l.IsActive);

            if (source is null || source.Type != LocationType.Warehouse)
            {
                return (false, "Source location must be an active central Warehouse.");
            }

            if (destination is null)
            {
                return (false, "Destination location does not exist or is inactive.");
            }

            var consolidatedLines = dto.Lines
                .GroupBy(l => l.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.RequestedQuantity) })
                .ToList();

            if (consolidatedLines.Any(l => l.Quantity <= 0))
            {
                return (false, "Requested quantities must be greater than zero.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var transferOrder = new TransferOrder
                {
                    OrderNumber = $"TRF-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(1000, 9999)}",
                    SourceLocationId = source.Id,
                    DestinationLocationId = destination.Id,
                    Status = TransferStatus.Requested,
                    CreatedAt = DateTime.UtcNow,
                    RequestedByUserId = userId
                };

                foreach (var line in consolidatedLines)
                {
                    var warehouseStock = await _context.LocationStocks
                        .FirstOrDefaultAsync(ls => ls.LocationId == source.Id && ls.ProductId == line.ProductId);

                    var available = warehouseStock is null
                        ? 0
                        : warehouseStock.QuantityOnHand - warehouseStock.QuantityReserved;

                    if (available < line.Quantity)
                    {
                        var prod = await _context.Products.FindAsync(line.ProductId);
                        return (false, $"Insufficient available stock at warehouse for '{prod?.Sku ?? line.ProductId.ToString()}' (Available: {available}, Requested: {line.Quantity}).");
                    }

                    warehouseStock!.QuantityReserved += line.Quantity;

                    transferOrder.Lines.Add(new TransferOrderLine
                    {
                        ProductId = line.ProductId,
                        RequestedQuantity = line.Quantity,
                        ShippedQuantity = 0,
                        ReceivedQuantity = 0
                    });
                }

                _context.TransferOrders.Add(transferOrder);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, null);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return (false, "Stock was updated concurrently by another user. Please try again.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Error creating transfer order: {ex.Message}");
            }
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> ShipTransferAsync(int transferId, int userId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.TransferOrders
                    .Include(t => t.Lines)
                    .FirstOrDefaultAsync(t => t.Id == transferId);

                if (order is null) return (false, "Transfer order not found.");
                if (order.Status != TransferStatus.Requested)
                {
                    return (false, $"Only 'Requested' orders can be shipped (Current status: {order.Status}).");
                }

                foreach (var line in order.Lines)
                {
                    var warehouseStock = await _context.LocationStocks
                        .FirstOrDefaultAsync(ls => ls.LocationId == order.SourceLocationId && ls.ProductId == line.ProductId);

                    if (warehouseStock is null || warehouseStock.QuantityOnHand < line.RequestedQuantity)
                    {
                        return (false, $"Insufficient physical stock at warehouse for Product ID {line.ProductId}.");
                    }

                    line.ShippedQuantity = line.RequestedQuantity;

                    warehouseStock.QuantityReserved = Math.Max(0, warehouseStock.QuantityReserved - line.ShippedQuantity);
                    warehouseStock.QuantityOnHand -= line.ShippedQuantity;

                    _context.StockMovements.Add(new StockMovement
                    {
                        CreatedAt = DateTime.UtcNow,
                        Type = MovementType.StoreTransferOut,
                        ProductId = line.ProductId,
                        SourceLocationId = order.SourceLocationId,
                        DestinationLocationId = order.DestinationLocationId,
                        Quantity = line.ShippedQuantity,
                        ReferenceNumber = order.OrderNumber,
                        Reason = "Warehouse shipment to store",
                        UserId = userId
                    });
                }

                order.Status = TransferStatus.InTransit;
                order.ShippedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, null);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return (false, "Concurrent stock modification detected. Please retry.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Error shipping transfer order: {ex.Message}");
            }
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> ReceiveTransferAsync(int transferId, int userId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.TransferOrders
                    .Include(t => t.Lines)
                    .FirstOrDefaultAsync(t => t.Id == transferId);

                if (order is null) return (false, "Transfer order not found.");
                if (order.Status != TransferStatus.InTransit)
                {
                    return (false, $"Only 'InTransit' orders can be received (Current status: {order.Status}).");
                }

                foreach (var line in order.Lines)
                {
                    line.ReceivedQuantity = line.ShippedQuantity;

                    var storeStock = await _context.LocationStocks
                        .FirstOrDefaultAsync(ls => ls.LocationId == order.DestinationLocationId && ls.ProductId == line.ProductId);
                    if (storeStock is null)
                    {
                        storeStock = new LocationStock
                        {
                            LocationId = order.DestinationLocationId,
                            ProductId = line.ProductId,
                            QuantityOnHand = 0,
                            QuantityReserved = 0
                        };
                        _context.LocationStocks.Add(storeStock);
                    }
                    storeStock.QuantityOnHand += line.ReceivedQuantity;
                    _context.StockMovements.Add(new StockMovement
                    {
                        CreatedAt = DateTime.UtcNow,
                        Type = MovementType.StoreTransferIn,
                        ProductId = line.ProductId,
                        SourceLocationId = order.SourceLocationId,
                        DestinationLocationId = order.DestinationLocationId,
                        Quantity = line.ReceivedQuantity,
                        ReferenceNumber = order.OrderNumber,
                        Reason = "Store transfer reception confirmed",
                        UserId = userId
                    });
                }
                order.Status = TransferStatus.Received;
                order.ReceivedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, null);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return (false, "Concurrent stock modification detected. Please retry.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Error receiving transfer order: {ex.Message}");
            }
        }
        public async Task<(bool Succeeded, string? ErrorMessage)> CancelTransferAsync(int transferId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.TransferOrders
                .Include(t => t.Lines)
                .FirstOrDefaultAsync(t => t.Id == transferId);
                if (order is null) return (false, "Transfer order not found.");
                if (order.Status != TransferStatus.Requested)
                {
                    return (false, "Only 'Requested' orders can be cancelled.");
                }
                foreach (var line in order.Lines)
                {
                    var warehouseStock = await _context.LocationStocks
                    .FirstOrDefaultAsync(ls => ls.LocationId == order.SourceLocationId && ls.ProductId == line.ProductId);
                    if (warehouseStock is not null)
                    {
                        warehouseStock.QuantityReserved = Math.Max(0, warehouseStock.QuantityReserved - line.RequestedQuantity);
                    }
                }
                order.Status = TransferStatus.Cancelled;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, null);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Error cancelling transfer order: {ex.Message}");
            }
        }
    }
}
