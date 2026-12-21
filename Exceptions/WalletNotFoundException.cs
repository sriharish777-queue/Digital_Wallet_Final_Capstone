namespace Exceptions
{
    public class WalletNotFoundException : DigitalWalletException
    {
        public WalletNotFoundException(string message)
            : base(message)
        {
        }
    }
}