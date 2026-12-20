using Entities;
using Moq;
using Repository;
using Service;

namespace UnitTests.Services
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task GetAllCategories_CallsRepositoryAndReturnsItsCategories()
        {
            List<Category> categories = [new() { CategoryId = 1, CategoryName = "Office" }];
            Mock<ICategoryRepository> categoryRepositoryMock = new();
            categoryRepositoryMock.Setup(repository => repository.GetAllCategories()).ReturnsAsync(categories);
            CategoryService categoryService = new(categoryRepositoryMock.Object);

            List<Category> result = await categoryService.GetAllCategories();

            Assert.Same(categories, result);
            categoryRepositoryMock.Verify(repository => repository.GetAllCategories(), Times.Once);
        }
    }
}
