using System.Net;
using System.Net.Http.Json;
using DTOs;
using IntegrationTests.Infrastructure;

namespace IntegrationTests
{
    [Collection(DatabaseCollection.Name)]
    public class OrdersApiTests
    {
        private const string OrdersRoute = "api/orders";
        private const string ProductsRoute = "api/products";
        private const string LoginRoute = "api/users/login";
        private const int Quantity = 2;

        private readonly HttpClient _client;

        public OrdersApiTests(DatabaseFixture fixture)
        {
            _client = fixture.Factory.CreateClient();
        }

        private async Task<OrderDTORequest> CreateOrderRequestAsync()
        {
            HttpResponseMessage loginResponse = await _client.PostAsJsonAsync(LoginRoute, new UserDTOLogin(SeedData.UserEmail, SeedData.UserPassword));
            UserDTOResponseLogin? user = await loginResponse.Content.ReadFromJsonAsync<UserDTOResponseLogin>();
            List<ProductDTOResponse>? products = await _client.GetFromJsonAsync<List<ProductDTOResponse>>(ProductsRoute);
            Assert.NotNull(user);
            Assert.NotNull(products);
            ProductDTOResponse pen = products.First(product => product.productName == SeedData.PenProductName);

            return new OrderDTORequest(user.userId, pen.price * Quantity, DateOnly.FromDateTime(DateTime.Today), [new OrderItemDTO(pen.productId, Quantity)]);
        }

        [Fact]
        public async Task CreateOrder_ValidOrder_ReturnsCreatedWithItems()
        {
            OrderDTORequest request = await CreateOrderRequestAsync();

            HttpResponseMessage response = await _client.PostAsJsonAsync(OrdersRoute, request);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            OrderDTOResponse? order = await response.Content.ReadFromJsonAsync<OrderDTOResponse>();
            Assert.NotNull(order);
            Assert.True(order.OrderId > 0);
            Assert.Equal(request.totalPrice, order.totalPrice);
            Assert.Equal(request.orderItems.Single(), Assert.Single(order.orderItems));
        }

        [Fact]
        public async Task GetOrderById_AfterCreate_ReturnsOrderWithItems()
        {
            OrderDTORequest request = await CreateOrderRequestAsync();
            HttpResponseMessage createResponse = await _client.PostAsJsonAsync(OrdersRoute, request);

            HttpResponseMessage response = await _client.GetAsync(createResponse.Headers.Location);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            OrderDTOResponse? order = await response.Content.ReadFromJsonAsync<OrderDTOResponse>();
            Assert.NotNull(order);
            Assert.Equal(request.UserId, order.UserId);
            Assert.Equal(request.orderItems.Single(), Assert.Single(order.orderItems));
        }

        [Fact]
        public async Task GetOrderById_MissingOrder_ReturnsNotFound()
        {
            HttpResponseMessage response = await _client.GetAsync($"{OrdersRoute}/{SeedData.MissingId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
