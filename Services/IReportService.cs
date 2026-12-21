using Entity;

namespace Services
{
    public interface IReportService
    {
        List<LedgerEntry> GetWalletStatement(
            int walletId,
            DateTime startDate,
            DateTime endDate);

        List<LedgerEntry> GetMonthlyWalletStatement(
            int walletId,
            int year,
            int month);

        Dictionary<string, decimal> GetDailyMerchantVolume(
            DateTime date);

        decimal GetFraudTransactionPercentage();
    }
}