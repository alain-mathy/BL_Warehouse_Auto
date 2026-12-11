using BL_Warehouse_Auto.Shared.DTOs.Location;
using BL_Warehouse_Auto.Shared.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace BL_Warehouse_Auto.Client.Services
{
    public class ClientLocationService : ILocationService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ClientLocationService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<LocationDto>> GetAllLocationsAsync()
        {
            return await _http.GetFromJsonAsync<List<LocationDto>>("api/locations", _jsonOptions)
                   ?? new List<LocationDto>();
        }

        public async Task<LocationDto?> GetLocationByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<LocationDto>($"api/locations/{id}", _jsonOptions);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> CreateLocationAsync(LocationDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/locations", dto);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to create location." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> UpdateLocationAsync(LocationDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/locations/{dto.Id}", dto);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to update location." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> ToggleLocationStatusAsync(int id)
        {
            var response = await _http.PatchAsync($"api/locations/{id}/toggle-status", null);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to update location status." : error);
        }
    }
}
