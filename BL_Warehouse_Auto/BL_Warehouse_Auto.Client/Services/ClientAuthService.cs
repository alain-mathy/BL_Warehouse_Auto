using BL_Warehouse_Auto.Shared.DTOs.Auth;
using BL_Warehouse_Auto.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Warehouse_Auto.Client.Services
{
    public class ClientAuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public ClientAuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AuthResultDto> LoginAsync(LoginRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();
            return result ?? new AuthResultDto(false, "An unexpected error occurred during login.");
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);

            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();
            return result ?? new AuthResultDto(false, "An unexpected error occurred during registration.");
        }

        public async Task LogoutAsync()
        {
            await _httpClient.PostAsync("api/auth/logout", null);
        }
    }
}
