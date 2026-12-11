using BL_Warehouse_Auto.Shared.DTOs.Product;
using BL_Warehouse_Auto.Shared.Interfaces;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace BL_Warehouse_Auto.Client.Services
{
    public class ClientProductService : IProductService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ClientProductService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync(string? searchTerm = null)
        {
            var url = string.IsNullOrWhiteSpace(searchTerm)
                ? "api/products"
                : $"api/products?search={Uri.EscapeDataString(searchTerm)}";

            return await _http.GetFromJsonAsync<List<ProductDto>>(url, _jsonOptions)
                   ?? new List<ProductDto>();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<ProductDto>($"api/products/{id}", _jsonOptions);
        }

        public async Task<ProductDto?> GetProductByEanAsync(string ean)
        {
            var response = await _http.GetAsync($"api/products/by-ean/{Uri.EscapeDataString(ean)}");
            if (response.StatusCode == HttpStatusCode.NotFound) return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductDto>(_jsonOptions);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> CreateProductAsync(ProductDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/products", dto);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to create product." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> UpdateProductAsync(ProductDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/products/{dto.Id}", dto);
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to update product." : error);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> DeleteProductAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/products/{id}");
            if (response.IsSuccessStatusCode) return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Failed to delete product." : error);
        }
    }
}
