using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID
{
    // The PayPalPayment class implements the IPaymentProcessor interface for PayPal payments.
    public class PayPalPayment : IPaymentProcessor
    {
        public void Pay(Order order)
        {
            // Code to process PayPal payment
            Console.WriteLine($"Processing PayPal payment for order with amount {order.Amount}.");
        }
    }
}
