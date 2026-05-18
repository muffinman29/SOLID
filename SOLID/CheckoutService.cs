using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID
{
    // The CheckoutService class manages the checkout process.
    // CheckoutService doesn't care which payment method is used, it just uses the IPaymentProcessor interface to process the payment.
    public class CheckoutService
    {
        private readonly IPaymentProcessor _paymentProcessor;
        private readonly OrderRepository _repository;
        public CheckoutService(IPaymentProcessor paymentProcessor, OrderRepository repository)
        {
            _paymentProcessor = paymentProcessor;
            _repository = repository;
        }
        public void Checkout(Order order)
        {
            // Process payment
            _paymentProcessor.Pay(order);
            _repository.Save(order);
        }
    }
}
