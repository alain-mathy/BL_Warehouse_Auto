using BL_Warehouse_Auto.Shared.DTOs.Dashboard;
using BL_Warehouse_Auto.Shared.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace BL_Warehouse_Auto.Client.Services
{
    public class ClientDashboardService : IDashboardService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ClientDashboardService(HttpClient http)
        {
            _http = http;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            return await _http.GetFromJsonAsync<DashboardSummaryDto>("api/dashboard", _jsonOptions)
                   ?? new DashboardSummaryDto();
        }
    }
}
