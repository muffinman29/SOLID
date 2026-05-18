using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID
{
    // The StripePayment class implements the IPaymentProcessor interface for Stripe payments.
    // This adheres to the Liskov Substitution Principle, as any instance of IPaymentProcessor can be replaced with an instance of StripePayment without affecting the correctness of the program.
    public class StripePayment : IPaymentProcessor
    {
        public void Pay(Order order)
        {
            // Code to process Stripe payment
            Console.WriteLine($"Processing Stripe payment for order with amount {order.Amount}.");
        }
    }
}
