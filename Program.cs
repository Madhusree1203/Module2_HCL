using System;
using System.Collections.Generic;
using System.Linq;

namespace Module2_ECommerceSalesAnalytics
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            Console.WriteLine("E-Commerce Sales Analytics Engine");
           

            Console.WriteLine("Total Orders: " + orders.Count());

            var deliveredOrders = orders.Where(o => o.IsDelivered).ToList();

            Console.WriteLine("\nDELIVERED ORDERS");
            foreach (var order in deliveredOrders)
            {
                Console.WriteLine(order.OrderId + " - " + order.CustomerName +
                    " - Rs." + order.TotalAmount);
            }

            Console.WriteLine("Total Delivered: " + deliveredOrders.Count);

           
            var notDeliveredOrders = orders.Where(o => !o.IsDelivered).ToList();

            Console.WriteLine("\nNOT DELIVERED ORDERS");
            foreach (var order in notDeliveredOrders)
            {
                Console.WriteLine(order.OrderId + " - " + order.CustomerName +
                    " - Rs." + order.TotalAmount);
            }

            Console.WriteLine("Total Not Delivered: " + notDeliveredOrders.Count);

           
            Console.WriteLine("Analytics Completed!");

            Console.ReadLine();
        }
    }
}