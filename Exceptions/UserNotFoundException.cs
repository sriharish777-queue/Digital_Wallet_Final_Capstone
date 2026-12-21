namespace Exceptions
{
    public class UserNotFoundException : DigitalWalletException
    {
        public UserNotFoundException(string message)
            : base(message)
        {
        }
    }
}