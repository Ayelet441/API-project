using API_hm_3.Controllers;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;

namespace UnitTests.Controllers
{
    public class ProductsControllerTests
    {
        private const int CategoryId = 1;

        private readonly Mock<IProductService> _productServiceMock = new();
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _controller = new ProductsController(_productServiceMock.Object, TestMapperFactory.Create());
        }

        [Fact]
        public async Task Get_ProductsExist_ReturnsAllProductsMappedToDtos()
        {
            List<Product> products =
            [
                new() { ProductId = 1, ProductName = "Pen", Price = 5m, CategoryId = CategoryId, Qantity = 10, Description = "Blue pen", ImageName = "pen.png" },
                new() { ProductId = 2, ProductName = "Notebook", Price = 12.5m, CategoryId = CategoryId, Qantity = 3, Description = "A4", ImageName = "notebook.png" }
            ];
            _productServiceMock.Setup(service => service.GetAllProducts()).ReturnsAsync(products);

            ActionResult<IEnumerable<ProductDTOResponse>> result = await _controller.Get();

            List<ProductDTOResponse> dtos = Assert.IsAssignableFrom<IEnumerable<ProductDTOResponse>>(result.Value).ToList();
            Assert.Equal(products.Count, dtos.Count);
            Assert.Equal(new ProductDTOResponse(1, "Pen", 5m, CategoryId, 10, "Blue pen", "pen.png"), dtos[0]);
        }

        [Fact]
        public async Task Get_NoProducts_ReturnsEmptyList()
        {
            _productServiceMock.Setup(service => service.GetAllProducts()).ReturnsAsync([]);

            ActionResult<IEnumerable<ProductDTOResponse>> result = await _controller.Get();

            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<ProductDTOResponse>>(result.Value));
        }
    }
}
