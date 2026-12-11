using BL_Warehouse_Auto.Shared.DTOs.Location;
using BL_Warehouse_Auto.Shared.DTOs.Users;
using BL_Warehouse_Auto.Shared.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace BL_Warehouse_Auto.Client.Services
{
    public class ClientUserService : IUserService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ClientUserService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<UserListDto>> GetAllUsersAsync()
        {
            return await _http.GetFromJsonAsync<List<UserListDto>>("api/users", _jsonOptions)
                   ?? new List<UserListDto>();
        }

        public async Task<UpdateUserDto?> GetUserForEditAsync(int id)
        {
            return await _http.GetFromJsonAsync<UpdateUserDto>($"api/users/{id}", _jsonOptions);
        }

        public async Task<List<LocationLookupDto>> GetActiveLocationsLookupAsync()
        {
            return await _http.GetFromJsonAsync<List<LocationLookupDto>>("api/users/locations-lookup", _jsonOptions)
                   ?? new List<LocationLookupDto>();
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> UpdateUserAsync(UpdateUserDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/users/{dto.Id}", dto);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to update user." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> DeleteUserAsync(int id, int currentAdminUserId = 0)
        {
            var response = await _http.DeleteAsync($"api/users/{id}");
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to delete user." : error);
        }
    }
}
