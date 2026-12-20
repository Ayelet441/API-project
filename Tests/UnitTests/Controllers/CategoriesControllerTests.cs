using API_hm_3.Controllers;
using DTOs;
using Entities;
using Moq;
using Service;

namespace UnitTests.Controllers
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoryService> _categoryServiceMock = new();
        private readonly CategoriesController _controller;

        public CategoriesControllerTests()
        {
            _controller = new CategoriesController(_categoryServiceMock.Object, TestMapperFactory.Create());
        }

        [Fact]
        public async Task Get_CategoriesExist_ReturnsAllCategoriesMappedToDtos()
        {
            List<Category> categories =
            [
                new() { CategoryId = 1, CategoryName = "Office" },
                new() { CategoryId = 2, CategoryName = "Toys" }
            ];
            _categoryServiceMock.Setup(service => service.GetAllCategories()).ReturnsAsync(categories);

            List<CategoryDTOResponse> result = (await _controller.Get()).ToList();

            Assert.Equal([new CategoryDTOResponse(1, "Office"), new CategoryDTOResponse(2, "Toys")], result);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            _categoryServiceMock.Setup(service => service.GetAllCategories()).ReturnsAsync([]);

            IEnumerable<CategoryDTOResponse> result = await _controller.Get();

            Assert.Empty(result);
        }
    }
}
