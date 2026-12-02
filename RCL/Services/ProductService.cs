using RCL.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;


   public class ProductService
    {
        private readonly HttpClient _httpClient;

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<RCL.Models.Product>> GetProductsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<RCL.Models.Product>>("api/products");
        }

        public async Task<RCL.Models.Product> GetProductByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<RCL.Models.Product>($"api/products/{id}");
        }

        public async Task<List<Product>> GetFeaturedProductsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Product>>("api/products/featured");
        }
}


