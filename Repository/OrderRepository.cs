using Entities;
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

        public Order AddOrder(Order order)
        {
            _dbcontext.Orders.Add(order);
            //The assignment asks database calls to be async: use await _dbcontext.SaveChangesAsync() in an async method
            _dbcontext.SaveChanges();
            return order;
        }
    }
}
