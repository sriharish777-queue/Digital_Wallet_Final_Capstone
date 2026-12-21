namespace Exceptions
{
    public class TransactionNotFoundException : DigitalWalletException
    {
        public TransactionNotFoundException(string message)
            : base(message)
        {
        }
    }
}