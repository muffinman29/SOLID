namespace SOLID
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var order = new Order { Amount = 100.00m };

            IPaymentProcessor processor = new CreditCardPayment();
            var repository = new OrderRepository();

            var checkout = new CheckoutService(processor, repository);
            checkout.Checkout(order);
        }
    }
}
