using Entities;
using Moq;
using Repository;
using Service;

namespace UnitTests.Services
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetAllProducts_CallsRepositoryAndReturnsItsProducts()
        {
            List<Product> products = [new() { ProductId = 1, ProductName = "Pen" }];
            Mock<IProductRepository> productRepositoryMock = new();
            productRepositoryMock.Setup(repository => repository.GetAllProducts()).ReturnsAsync(products);
            ProductService productService = new(productRepositoryMock.Object);

            List<Product> result = await productService.GetAllProducts();

            Assert.Same(products, result);
            productRepositoryMock.Verify(repository => repository.GetAllProducts(), Times.Once);
        }
    }
}
