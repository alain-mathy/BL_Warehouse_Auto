using BL_Warehouse_Auto.Shared.DTOs.Stock;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace BL_Warehouse_Auto.Client.Services
{
    public class ClientStockService : IStockService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ClientStockService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<LocationStockDto>> GetStockLevelsAsync(int? locationId = null, bool lowStockOnly = false)
        {
            var queryParams = new List<string> { $"lowStockOnly={lowStockOnly}" };
            if (locationId.HasValue && locationId.Value > 0)
            {
                queryParams.Add($"locationId={locationId.Value}");
            }

            var url = $"api/stocks?{string.Join("&", queryParams)}";
            return await _http.GetFromJsonAsync<List<LocationStockDto>>(url, _jsonOptions)
                   ?? new List<LocationStockDto>();
        }

        public async Task<List<StockMovementDto>> GetMovementsAsync(int? locationId = null, int? productId = null, MovementType? type = null)
        {
            var queryParams = new List<string>();
            if (locationId.HasValue && locationId.Value > 0) queryParams.Add($"locationId={locationId.Value}");
            if (productId.HasValue && productId.Value > 0) queryParams.Add($"productId={productId.Value}");
            if (type.HasValue) queryParams.Add($"type={type.Value}");

            var url = queryParams.Count > 0
                ? $"api/stocks/movements?{string.Join("&", queryParams)}"
                : "api/stocks/movements";

            return await _http.GetFromJsonAsync<List<StockMovementDto>>(url, _jsonOptions)
                   ?? new List<StockMovementDto>();
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> RecordMovementAsync(RecordStockMovementDto dto, int userId = 0)
        {
            var response = await _http.PostAsJsonAsync("api/stocks/movements", dto);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to record stock movement." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> RecordSupplierReceiptBatchAsync(SupplierReceiptBatchDto dto, int userId = 0)
        {
            var response = await _http.PostAsJsonAsync("api/stocks/supplier-receipts", dto);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to record supplier receipt." : error);
        }

    }
}
