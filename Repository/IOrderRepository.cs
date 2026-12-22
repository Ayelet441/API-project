using Entities;
using Microsoft.AspNetCore.Mvc;

namespace Repository
{
    public interface IOrderRepository
    {
        //The assignment asks all functions to use async/await: return Task<Order>
        Order AddOrder(Order order);

        Task<Order> GetOrderById(int id);
        
    }
}