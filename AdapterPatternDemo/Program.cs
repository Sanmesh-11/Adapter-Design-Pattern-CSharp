using AdapterPatternDemo;

class Program
{
    static void Main()
    {
        ThirdPartyPaymentGateway gateway =
            new ThirdPartyPaymentGateway();

        IPaymentProcessor paymentProcessor =
            new PaymentAdapter(gateway);

        paymentProcessor.Pay(5000);
    }
}