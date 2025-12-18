using System;
using System.Collections.Generic;

namespace POS
{
    internal class OrderService
    {
        private readonly OrderRepoDB dbRepo = new OrderRepoDB();

        public List<OrderModel> GetAllOrders()
        {
            return dbRepo.GetAll();
        }

        public void CreateNewOrder(OrderModel order)
        {
            dbRepo.Create(order);
        }
    }
}
