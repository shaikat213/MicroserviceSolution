using System.Net.Http.Json;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;

namespace OrderService.Infrastructure
{
    public class ProductClient : IProductClient
    {
        private readonly HttpClient _httpClient;

        public ProductClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductDto?> GetProductByIdAsync(int productId)
        {
            try
            {
                var p = await _httpClient.GetFromJsonAsync<ProductDto>($"/api/products/{productId}");
                return p;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
