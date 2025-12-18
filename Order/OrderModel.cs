using System;
using System.Collections.Generic;

namespace POS
{
    internal class OrderModel
    {
        public int OrderID { get; set; }
        public List<OrderItemModel> OrderList { get; } = new List<OrderItemModel>();
        public string CustomerName { get; set; }
        public string PhoneNo { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public DateTime OrderDate { get; set; }

        public OrderModel(string customerName, string phoneNo, int age, string address)
        {
            CustomerName = customerName;
            PhoneNo = phoneNo;
            Age = age;
            Address = address;
            OrderDate = DateTime.Now;
        }

        public OrderModel(int orderId, string customerName, string phoneNo, int age, string address)
        {
            OrderID = orderId;
            CustomerName = customerName;
            PhoneNo = phoneNo;
            Age = age;
            Address = address;
            OrderDate = DateTime.Now;
        }

        public void AddItems(OrderItemModel item)
        {
            OrderList.Add(item);
        }

        public string GetCustomerName() => CustomerName;

        public string GetPhoneNo() => PhoneNo;

        public int GetAge() => Age;

        public string GetAddress() => Address;

        public DateTime GetOrderDate() => OrderDate;

        public void SetCustomerName(string name) => CustomerName = name;

        public void SetPhoneNo(string phoneNo) => PhoneNo = phoneNo;

        public void SetAge(int age) => Age = age;

        public void SetAddress(string address) => Address = address;

        public void SetOrderDate(DateTime date) => OrderDate = date;

        public double GetTotalAmount()
        {
            double total = 0;
            foreach (OrderItemModel item in OrderList)
            {
                total += item.GetSubtotal();
            }
            return total;
        }

        public void SetTotalAmount(double total)
        {
            // total is calculated dynamically from OrderList.
        }
    }
}
