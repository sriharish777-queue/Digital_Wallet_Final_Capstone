namespace Dao
{
    public interface IReportDao
    {
        Dictionary<string, decimal> GetDailyMerchantVolume(
            DateTime date);

        decimal GetFraudTransactionPercentage();
    }
}