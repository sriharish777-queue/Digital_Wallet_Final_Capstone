namespace Exceptions
{
    public class InvalidAmountException : DigitalWalletException
    {
        public InvalidAmountException(string message)
            : base(message)
        {
        }
    }
}