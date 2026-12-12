using BL_Warehouse_Auto.Shared.DTOs.Stock;
using BL_Warehouse_Auto.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Interfaces
{
    public interface IStockService
    {
        Task<List<LocationStockDto>> GetStockLevelsAsync(int? locationId = null, bool lowStockOnly = false);
        Task<List<StockMovementDto>> GetMovementsAsync(int? locationId = null, int? productId = null, MovementType? type = null);
        Task<(bool Succeeded, string? ErrorMessage)> RecordMovementAsync(RecordStockMovementDto dto, int userId);
        Task<(bool Succeeded, string? ErrorMessage)> RecordSupplierReceiptBatchAsync(SupplierReceiptBatchDto dto, int userId);

    }
}
