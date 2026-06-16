namespace AdapterPatternDemo
{
    public interface IPaymentProcessor
    {
        void Pay(decimal amount);
    }
}