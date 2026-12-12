using BL_Warehouse_Auto.Shared.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    }
}
