namespace Exceptions
{
    public class WalletInactiveException : DigitalWalletException
    {
        public WalletInactiveException(string message)
            : base(message)
        {
        }
    }
}