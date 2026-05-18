using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID
{
    // The IRefundProcessor interface defines the contract for refund processing.
    public interface IRefundProcessor
    {
        void Refund(Order order);
    }
}
