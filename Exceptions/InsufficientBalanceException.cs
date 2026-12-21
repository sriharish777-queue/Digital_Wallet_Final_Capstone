namespace Exceptions
{
    public class InsufficientBalanceException : DigitalWalletException
    {
        public InsufficientBalanceException(string message)
            : base(message)
        {
        }
    }
}