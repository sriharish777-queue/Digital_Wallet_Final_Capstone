namespace Exceptions
{
    public class MerchantNotFoundException : DigitalWalletException
    {
        public MerchantNotFoundException(string message)
            : base(message)
        {
        }
    }
}