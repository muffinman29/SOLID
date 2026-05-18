using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID
{
    // The IInvoiceGenerator interface defines the contract for invoice generation.
    public interface IInvoiceGenerator
    {
        void GenerateInvoice(Order order);
    }
}
