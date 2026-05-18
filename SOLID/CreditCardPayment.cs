using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID
{
    // The CreditCardPayment class implements the IPaymentProcessor interface for credit card payments.
    public class CreditCardPayment : IPaymentProcessor
    {
        public void Pay(Order order)
        {
            // Code to process credit card payment
            Console.WriteLine($"Processing credit card payment for order with amount {order.Amount}.");
        }
    }
}
