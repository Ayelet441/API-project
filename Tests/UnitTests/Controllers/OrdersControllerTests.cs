using API_hm_3.Controllers;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;

namespace UnitTests.Controllers
{
    public class OrdersControllerTests
    {
        private const int NewOrderId = 15;
        private const int MissingOrderId = 999;
        private const int UserId = 3;
        private const int ProductId = 4;
        private const int Quantity = 2;
        private const decimal TotalPrice = 40m;
        private static readonly DateOnly OrderDate = new(2026, 12, 20);

        private readonly Mock<IOrderService> _orderServiceMock = new();
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _controller = new OrdersController(_orderServiceMock.Object, TestMapperFactory.Create());
        }

        [Fact]
        public void Post_ValidOrder_ReturnsCreatedWithOrderAndItems()
        {
            OrderDTORequest request = new(UserId, TotalPrice, OrderDate, [new OrderItemDTO(ProductId, Quantity)]);
            _orderServiceMock.Setup(service => service.AddOrder(It.IsAny<Order>()))
                .Returns((Order order) => { order.OrderId = NewOrderId; return order; });

            IActionResult result = _controller.Post(request);

            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(OrdersController.Get), createdResult.ActionName);
            OrderDTOResponse order = Assert.IsType<OrderDTOResponse>(createdResult.Value);
            Assert.Equal(NewOrderId, order.OrderId);
            Assert.Equal(TotalPrice, order.totalPrice);
            Assert.Equal(new OrderItemDTO(ProductId, Quantity), Assert.Single(order.orderItems));
        }

        [Fact]
        public async Task Get_OrderExists_ReturnsOkWithMappedOrderAndItems()
        {
            Order order = new()
            {
                OrderId = NewOrderId,
                UserId = UserId,
                TotalPrice = TotalPrice,
                Date = OrderDate,
                OrderItems = [new OrderItem { ProductId = ProductId, Quantity = Quantity }]
            };
            _orderServiceMock.Setup(service => service.GetOrderById(NewOrderId)).ReturnsAsync(order);

            var result = await _controller.Get(NewOrderId);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            OrderDTOResponse orderResponse = Assert.IsType<OrderDTOResponse>(okResult.Value);
            Assert.Equal(NewOrderId, orderResponse.OrderId);
            Assert.Equal(UserId, orderResponse.UserId);
            Assert.Equal(TotalPrice, orderResponse.totalPrice);
            Assert.Equal(new OrderItemDTO(ProductId, Quantity), Assert.Single(orderResponse.orderItems));
        }

        [Fact]
        public async Task Get_OrderDoesNotExist_ReturnsNotFound()
        {
            _orderServiceMock.Setup(service => service.GetOrderById(MissingOrderId)).ReturnsAsync((Order)null!);

            var result = await _controller.Get(MissingOrderId);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
