using BL_Warehouse_Auto.Shared.DTOs.Stock;
using BL_Warehouse_Auto.Shared.DTOs.Transfers;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalActiveProducts { get; set; }
        public int TotalActiveLocations { get; set; }
        public int TotalUnitsOnHand { get; set; }
        public decimal TotalStockValuation { get; set; }

        public int LowStockItemsCount { get; set; }
        public int RequestedTransfersCount { get; set; }
        public int InTransitTransfersCount { get; set; }

        public List<LocationStockDto> LowStockAlerts { get; set; } = new();
        public List<TransferOrderListDto> ActiveTransfers { get; set; } = new();
        public List<StockMovementDto> RecentMovements { get; set; } = new();
    }
}
