using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID
{
    //  The OrderRepository class is responsible for saving orders to a database or file.
    public class OrderRepository
    {
        public void Save(Order order)
        {
            // Code to save the order to a database or file
            Console.WriteLine($"Order with amount {order.Amount} saved.");
        }
    }
}
