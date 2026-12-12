using BL_Warehouse_Auto.Data;
using BL_Warehouse_Auto.Shared.DTOs.Dashboard;
using BL_Warehouse_Auto.Shared.DTOs.Stock;
using BL_Warehouse_Auto.Shared.DTOs.Transfers;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Warehouse_Auto.Services
{
    public class ServerDashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public ServerDashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var summary = new DashboardSummaryDto
            {
                TotalActiveProducts = await _context.Products.CountAsync(),
                TotalActiveLocations = await _context.Locations.CountAsync(l => l.IsActive),
                RequestedTransfersCount = await _context.TransferOrders.CountAsync(t => t.Status == TransferStatus.Requested),
                InTransitTransfersCount = await _context.TransferOrders.CountAsync(t => t.Status == TransferStatus.InTransit)
            };

            var stocks = await _context.LocationStocks
                .AsNoTracking()
                .Include(ls => ls.Location)
                .Include(ls => ls.Product)
                .Where(ls => ls.Location.IsActive)
                .ToListAsync();

            summary.TotalUnitsOnHand = stocks.Sum(s => s.QuantityOnHand);
            summary.TotalStockValuation = stocks.Sum(s => s.QuantityOnHand * s.Product.PurchasePrice);

            var lowStocks = stocks
                .Where(s => (s.QuantityOnHand - s.QuantityReserved) <= s.Product.ReorderPoint)
                .OrderBy(s => s.QuantityOnHand - s.QuantityReserved)
                .Select(s => new LocationStockDto
                {
                    LocationId = s.LocationId,
                    LocationCode = s.Location.Code,
                    LocationName = s.Location.Name,
                    LocationType = s.Location.Type,
                    ProductId = s.ProductId,
                    Sku = s.Product.Sku,
                    Ean = s.Product.Ean,
                    ProductName = s.Product.Name,
                    ReorderPoint = s.Product.ReorderPoint,
                    QuantityOnHand = s.QuantityOnHand,
                    QuantityReserved = s.QuantityReserved
                })
                .ToList();

            summary.LowStockItemsCount = lowStocks.Count;
            summary.LowStockAlerts = lowStocks.Take(8).ToList();

            summary.ActiveTransfers = await _context.TransferOrders
                .AsNoTracking()
                .Include(t => t.SourceLocation)
                .Include(t => t.DestinationLocation)
                .Include(t => t.RequestedByUser)
                .Include(t => t.Lines)
                .Where(t => t.Status == TransferStatus.Requested || t.Status == TransferStatus.InTransit)
                .OrderByDescending(t => t.CreatedAt)
                .Take(6)
                .Select(t => new TransferOrderListDto
                {
                    Id = t.Id,
                    OrderNumber = t.OrderNumber,
                    SourceLocationDisplay = $"[{t.SourceLocation.Code}] {t.SourceLocation.Name}",
                    DestinationLocationDisplay = $"[{t.DestinationLocation.Code}] {t.DestinationLocation.Name}",
                    Status = t.Status,
                    TotalLines = t.Lines.Count,
                    TotalUnitsRequested = t.Lines.Sum(l => l.RequestedQuantity),
                    CreatedAt = t.CreatedAt,
                    RequestedByUserName = $"{t.RequestedByUser.FirstName} {t.RequestedByUser.LastName}".Trim()
                })
                .ToListAsync();

            summary.RecentMovements = await _context.StockMovements
                .AsNoTracking()
                .Include(sm => sm.Product)
                .Include(sm => sm.SourceLocation)
                .Include(sm => sm.DestinationLocation)
                .Include(sm => sm.User)
                .OrderByDescending(sm => sm.CreatedAt)
                .Take(8)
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
                    UserName = $"{sm.User.FirstName} {sm.User.LastName}".Trim()
                })
                .ToListAsync();

            return summary;
        }
    }
}
