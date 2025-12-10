using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using RentalSystem.WPF.Models;

namespace RentalSystem.WPF.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiService(string baseUrl)
        {
            if (string.IsNullOrEmpty(baseUrl))
                throw new ArgumentException("Base URL is required");

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl.TrimEnd('/')),
                Timeout = TimeSpan.FromSeconds(30)
            };

            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public void SetToken(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public void ClearToken()
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
                }
                catch (Exception ex)
                {
                    throw new HttpRequestException($"Ошибка десериализации: {ex.Message}");
                }
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"API Error ({response.StatusCode}): {errorContent}");
        }

        // ===== АВТОРИЗАЦИЯ =====
        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginDto, _jsonOptions);
            return await HandleResponse<LoginResponseDto>(response);
        }

        public async Task<ApiResponse<object>> RegisterAsync(RegisterDto registerDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", registerDto, _jsonOptions);
            return await HandleResponse<ApiResponse<object>>(response);
        }

        public async Task<UserProfileDto> GetProfileAsync()
        {
            var response = await _httpClient.GetAsync("api/auth/profile");
            return await HandleResponse<UserProfileDto>(response);
        }

        public async Task<ApiResponse<object>> ChangePasswordAsync(ChangePasswordDto changePasswordDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/change-password", changePasswordDto, _jsonOptions);
            return await HandleResponse<ApiResponse<object>>(response);
        }

        // ===== КАТЕГОРИИ =====
        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            var response = await _httpClient.GetAsync("api/category");
            return await HandleResponse<List<CategoryDto>>(response);
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/category/{id}");
            return await HandleResponse<CategoryDto>(response);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto categoryDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/category", categoryDto, _jsonOptions);
            return await HandleResponse<CategoryDto>(response);
        }

        public async Task UpdateCategoryAsync(int id, CategoryDto categoryDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/category/{id}", categoryDto, _jsonOptions);
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/category/{id}");
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }

        // ===== КЛИЕНТЫ =====
        public async Task<List<ClientDto>> GetClientsAsync()
        {
            var response = await _httpClient.GetAsync("api/client");
            return await HandleResponse<List<ClientDto>>(response);
        }

        public async Task<ClientDto> GetClientByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/client/{id}");
            return await HandleResponse<ClientDto>(response);
        }

        public async Task<ClientDto> CreateClientAsync(CreateClientDto clientDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/client", clientDto, _jsonOptions);
            return await HandleResponse<ClientDto>(response);
        }

        public async Task UpdateClientAsync(int id, ClientDto clientDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/client/{id}", clientDto, _jsonOptions);
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }

        public async Task DeleteClientAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/client/{id}");
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }

        public async Task<List<ClientDto>> SearchClientsAsync(string query)
        {
            var response = await _httpClient.GetAsync($"api/client/search?query={Uri.EscapeDataString(query)}");
            return await HandleResponse<List<ClientDto>>(response);
        }

        // ===== ИНВЕНТАРЬ =====
        public async Task<List<InventoryItemDto>> GetInventoryItemsAsync()
        {
            var response = await _httpClient.GetAsync("api/inventory");
            return await HandleResponse<List<InventoryItemDto>>(response);
        }

        public async Task<List<InventoryItemDto>> GetAvailableInventoryItemsAsync()
        {
            var response = await _httpClient.GetAsync("api/inventory/available");
            return await HandleResponse<List<InventoryItemDto>>(response);
        }

        public async Task<InventoryItemDto> GetInventoryItemByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/inventory/{id}");
            return await HandleResponse<InventoryItemDto>(response);
        }

        public async Task<InventoryItemDto> CreateInventoryItemAsync(CreateInventoryItemDto itemDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/inventory", itemDto, _jsonOptions);
            return await HandleResponse<InventoryItemDto>(response);
        }

        public async Task UpdateInventoryItemAsync(int id, UpdateInventoryItemDto itemDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/inventory/{id}", itemDto, _jsonOptions);
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }

        public async Task DeleteInventoryItemAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/inventory/{id}");
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }

        public async Task UpdateInventoryQuantityAsync(int id, int quantityChange)
        {
            var updateDto = new UpdateQuantityDto { QuantityChange = quantityChange };
            var response = await _httpClient.PostAsJsonAsync($"api/inventory/{id}/update-quantity", updateDto, _jsonOptions);
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }

        // ===== ПРОКАТЫ =====
        public async Task<List<RentalDto>> GetRentalsAsync()
        {
            var response = await _httpClient.GetAsync("api/rental");
            return await HandleResponse<List<RentalDto>>(response);
        }

        public async Task<List<RentalDto>> GetActiveRentalsAsync()
        {
            var response = await _httpClient.GetAsync("api/rental/active");
            return await HandleResponse<List<RentalDto>>(response);
        }

        public async Task<RentalDto> GetRentalByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/rental/{id}");
            return await HandleResponse<RentalDto>(response);
        }

        public async Task<RentalDto> CreateRentalAsync(CreateRentalDto rentalDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/rental", rentalDto, _jsonOptions);
            return await HandleResponse<RentalDto>(response);
        }

        public async Task ReturnRentalAsync(int id, ReturnRentalDto returnDto)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/rental/{id}/return", returnDto, _jsonOptions);
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }

        public async Task<List<RentalDto>> GetRentalsByClientAsync(int clientId)
        {
            var response = await _httpClient.GetAsync($"api/rental/client/{clientId}");
            return await HandleResponse<List<RentalDto>>(response);
        }

        public async Task DeleteRentalAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/rental/{id}");
            if (!response.IsSuccessStatusCode)
                await HandleResponse<object>(response);
        }
    }
}