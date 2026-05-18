using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID
{
    // The IPaymentProcessor interface defines the contract for payment processing.
    // This adheres to the Interface Segregation Principle, as it only contains methods related to payment processing, and does not force implementing classes to depend on methods they do not use.
    public interface IPaymentProcessor
    {
        void Pay(Order order);
    }
}
