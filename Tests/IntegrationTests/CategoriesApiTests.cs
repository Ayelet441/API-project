using System.Net;
using System.Net.Http.Json;
using DTOs;
using IntegrationTests.Infrastructure;

namespace IntegrationTests
{
    [Collection(DatabaseCollection.Name)]
    public class CategoriesApiTests
    {
        private const string CategoriesRoute = "api/categories";

        private readonly HttpClient _client;

        public CategoriesApiTests(DatabaseFixture fixture)
        {
            _client = fixture.Factory.CreateClient();
        }

        [Fact]
        public async Task GetCategories_ReturnsOkWithSeededCategories()
        {
            HttpResponseMessage response = await _client.GetAsync(CategoriesRoute);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            List<CategoryDTOResponse>? categories = await response.Content.ReadFromJsonAsync<List<CategoryDTOResponse>>();
            Assert.NotNull(categories);
            Assert.Contains(categories, category => category.categoryName == SeedData.OfficeCategoryName);
            Assert.Contains(categories, category => category.categoryName == SeedData.ToysCategoryName);
        }
    }
}
