namespace AdapterPatternDemo
{
    public class PaymentAdapter : IPaymentProcessor
    {
        private readonly ThirdPartyPaymentGateway _gateway;

        public PaymentAdapter(ThirdPartyPaymentGateway gateway)
        {
            _gateway = gateway;
        }

        public void Pay(decimal amount)
        {
            _gateway.MakePayment(amount);
        }
    }
}