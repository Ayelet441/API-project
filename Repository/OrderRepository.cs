using Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class OrderRepository : IOrderRepository
    {
        MyStorContext _dbcontext;

        public OrderRepository(MyStorContext myStorContext)
        {
            _dbcontext = myStorContext;
        }

        //The assignment asks all functions to use async/await: return Task<Order> and await SaveChangesAsync()
        public Order AddOrder(Order order)
        {
            _dbcontext.Orders.Add(order);
            //The assignment asks not to use synchronous database calls: use await SaveChangesAsync()
            _dbcontext.SaveChanges();
            return order;
        }

        public async Task<Order> GetOrderById(int id)
        {
            Order order = await _dbcontext.Orders.Include(order => order.OrderItems).FirstOrDefaultAsync(order => order.OrderId == id);
            return order;
        }
    }
}

