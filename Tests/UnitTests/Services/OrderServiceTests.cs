using Entities;
using Moq;
using Repository;
using Service;

namespace UnitTests.Services
{
    public class OrderServiceTests
    {
        private const int OrderId = 9;

        private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
        private readonly OrderService _orderService;
        private readonly Order _order = new() { OrderId = OrderId };

        public OrderServiceTests()
        {
            _orderService = new OrderService(_orderRepositoryMock.Object);
        }

        [Fact]
        public void AddOrder_CallsRepositoryAndReturnsItsOrder()
        {
            _orderRepositoryMock.Setup(repository => repository.AddOrder(_order)).Returns(_order);

            Order result = _orderService.AddOrder(_order);

            Assert.Same(_order, result);
            _orderRepositoryMock.Verify(repository => repository.AddOrder(_order), Times.Once);
        }

        [Fact]
        public async Task GetOrderById_CallsRepositoryAndReturnsItsOrder()
        {
            _orderRepositoryMock.Setup(repository => repository.GetOrderById(OrderId)).ReturnsAsync(_order);

            Order result = await _orderService.GetOrderById(OrderId);

            Assert.Same(_order, result);
            _orderRepositoryMock.Verify(repository => repository.GetOrderById(OrderId), Times.Once);
        }
    }
}
