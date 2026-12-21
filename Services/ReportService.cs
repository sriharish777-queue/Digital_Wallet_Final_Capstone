using Entity;
using Dao;
using Exceptions;

namespace Services
{
    public class ReportService : IReportService
    {
        private readonly IReportDao reportDao;
        private readonly ILedgerDao ledgerDao;
        private readonly IWalletDao walletDao;

        public ReportService(
            IReportDao reportDao,
            ILedgerDao ledgerDao,
            IWalletDao walletDao)
        {
            this.reportDao = reportDao;
            this.ledgerDao = ledgerDao;
            this.walletDao = walletDao;
        }

        // 1. Wallet Statement By Date Range
        public List<LedgerEntry> GetWalletStatement(
            int walletId,
            DateTime startDate,
            DateTime endDate)
        {
            ValidateWallet(walletId);

            if (startDate.Date > endDate.Date)
            {
                throw new ArgumentException(
                    "Start date cannot be greater than end date.");
            }

            return ledgerDao.GetWalletStatement(
                walletId,
                startDate.Date,
                endDate.Date.AddDays(1));
        }

        // 2. Monthly Wallet Statement
        public List<LedgerEntry> GetMonthlyWalletStatement(
            int walletId,
            int year,
            int month)
        {
            ValidateWallet(walletId);

            if (month < 1 || month > 12)
            {
                throw new ArgumentException(
                    "Month must be between 1 and 12.");
            }

            if (year < 1 || year > 9998)
            {
                throw new ArgumentException(
                    "Invalid year.");
            }

            DateTime startDate =
                new DateTime(year, month, 1);

            DateTime endDate =
                startDate.AddMonths(1);

            return ledgerDao.GetWalletStatement(
                walletId,
                startDate,
                endDate);
        }

        // 3. Daily Merchant Payment Volume
        public Dictionary<string, decimal>
            GetDailyMerchantVolume(DateTime date)
        {
            return reportDao.GetDailyMerchantVolume(
                date.Date);
        }

        // 4. Fraud Transaction Percentage
        public decimal GetFraudTransactionPercentage()
        {
            return reportDao.GetFraudTransactionPercentage();
        }

        // Private Helper Method
        private void ValidateWallet(int walletId)
        {
            Wallet? wallet =
                walletDao.GetWalletById(walletId);

            if (wallet == null)
            {
                throw new WalletNotFoundException(
                    $"Wallet {walletId} not found.");
            }
        }
    }
}