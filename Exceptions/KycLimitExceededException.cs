namespace Exceptions
{
    public class KycLimitExceededException : DigitalWalletException
    {
        public KycLimitExceededException(string message)
            : base(message)
        {
        }
    }
}