using System;

namespace AdapterPatternDemo
{
    public class ThirdPartyPaymentGateway
    {
        public void MakePayment(decimal amount)
        {
            Console.WriteLine($"Third-party payment processed: ₹{amount}");
        }
    }
}