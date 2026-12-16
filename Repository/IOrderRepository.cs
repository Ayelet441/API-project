using Entities;
using Microsoft.AspNetCore.Mvc;

namespace Repository
{
    public interface IOrderRepository
    {
        Order AddOrder(Order order);

        Task<Order> GetOrderById(int id);
        
    }
}