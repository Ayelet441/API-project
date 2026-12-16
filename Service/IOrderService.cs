using Entities;

namespace Service
{
    public interface IOrderService
    {
        Order AddOrder(Order order);

        Task<Order> GetOrderById(int id);
    }
}