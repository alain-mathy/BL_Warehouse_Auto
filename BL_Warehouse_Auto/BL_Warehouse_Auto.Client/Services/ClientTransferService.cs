using BL_Warehouse_Auto.Shared.DTOs.Transfers;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace BL_Warehouse_Auto.Client.Services
{
    public class ClientTransferService : ITransferService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ClientTransferService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<TransferOrderListDto>> GetAllTransfersAsync(TransferStatus? statusFilter = null)
        {
            var url = statusFilter.HasValue
                ? $"api/transfers?status={statusFilter.Value}"
                : "api/transfers";

            return await _http.GetFromJsonAsync<List<TransferOrderListDto>>(url, _jsonOptions)
                   ?? new List<TransferOrderListDto>();
        }

        public async Task<TransferOrderListDto?> GetTransferByIdAsync(int id)
        {
            var all = await GetAllTransfersAsync();
            return all.FirstOrDefault(t => t.Id == id);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> CreateTransferAsync(CreateTransferOrderDto dto, int userId = 0)
        {
            var response = await _http.PostAsJsonAsync("api/transfers", dto);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to create transfer order." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> ShipTransferAsync(int transferId, int userId = 0)
        {
            var response = await _http.PostAsync($"api/transfers/{transferId}/ship", null);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to ship transfer order." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> ReceiveTransferAsync(int transferId, int userId = 0)
        {
            var response = await _http.PostAsync($"api/transfers/{transferId}/receive", null);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to receive transfer order." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> CancelTransferAsync(int transferId)
        {
            var response = await _http.PostAsync($"api/transfers/{transferId}/cancel", null);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to cancel transfer order." : error);
        }
    }
}
