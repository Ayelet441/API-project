using System.Net;
using System.Net.Http.Json;
using DTOs;
using IntegrationTests.Infrastructure;

namespace IntegrationTests
{
    [Collection(DatabaseCollection.Name)]
    public class ProductsApiTests
    {
        private const string ProductsRoute = "api/products";

        private readonly HttpClient _client;

        public ProductsApiTests(DatabaseFixture fixture)
        {
            _client = fixture.Factory.CreateClient();
        }

        [Fact]
        public async Task GetProducts_ReturnsOkWithSeededProducts()
        {
            HttpResponseMessage response = await _client.GetAsync(ProductsRoute);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            List<ProductDTOResponse>? products = await response.Content.ReadFromJsonAsync<List<ProductDTOResponse>>();
            Assert.NotNull(products);
            ProductDTOResponse pen = Assert.Single(products, product => product.productName == SeedData.PenProductName);
            Assert.Equal(SeedData.PenPrice, pen.price);
            Assert.Contains(products, product => product.productName == SeedData.BallProductName);
        }
    }
}
