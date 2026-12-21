using Entity;
using Dao;
using Microsoft.Data.SqlClient;

namespace Services
{
    public class FraudService : IFraudService
    {
        private readonly IFraudDao fraudDao;
        private readonly ITransactionDao transactionDao;

        public FraudService(
            IFraudDao fraudDao,
            ITransactionDao transactionDao)
        {
            this.fraudDao = fraudDao;
            this.transactionDao = transactionDao;
        }

        public void EvaluateFraud(
            Transaction transfer,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (transfer.TransactionType != "Transfer" ||
                transfer.Status != "Completed" ||
                !transfer.FromWalletId.HasValue)
            {
                return;
            }

            CheckRapidTransfers(
                transfer, connection, transaction);

            CheckHighValueTransfer(
                transfer, connection, transaction);
        }

        private void CheckRapidTransfers(
            Transaction transfer,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            int walletId = transfer.FromWalletId!.Value;

            DateTime endTime = transfer.TransactionDate;

            DateTime startTime = endTime.AddSeconds(-60);

            List<Transaction> recentTransfers =
                transactionDao.GetRecentTransfers(
                    walletId,
                    startTime,
                    endTime,
                    connection,
                    transaction);

            if (recentTransfers.Count > 5)
            {
                GenerateFraudAlert(
                    transfer.TransactionId,
                    "Rapid Transfer: More than 5 transfers within 60 seconds.",
                    connection,
                    transaction);
            }
        }

        private void CheckHighValueTransfer(
            Transaction transfer,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (transfer.Amount > 50000m)
            {
                GenerateFraudAlert(
                    transfer.TransactionId,
                    "High-Value Transfer: Amount exceeds Rs.50000.",
                    connection,
                    transaction);
            }
        }

        private void GenerateFraudAlert(
            int transactionId,
            string reason,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            FraudAlert alert = new FraudAlert
            {
                TransactionId = transactionId,
                AlertReason = reason,
                AlertStatus = "Open",
                CreatedAt = DateTime.UtcNow
            };

            fraudDao.InsertFraudAlert(
                alert, connection, transaction);
        }

        public List<FraudAlert> GetAllFraudAlerts()
        {
            return fraudDao.GetAllFraudAlerts();
        }
    }
}