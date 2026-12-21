using Entity;
using Microsoft.Data.SqlClient;

namespace Services
{
    public interface ILedgerService
    {
        void AddDebitEntry(
            int transactionId,
            string accountType,
            int? walletId,
            int? merchantId,
            decimal amount,
            SqlConnection connection,
            SqlTransaction transaction);

        void AddCreditEntry(
            int transactionId,
            string accountType,
            int? walletId,
            int? merchantId,
            decimal amount,
            SqlConnection connection,
            SqlTransaction transaction);

        List<LedgerEntry> GetLedgerEntries(
            int? transactionId = null);

        bool IsLedgerBalanced(
            int? transactionId = null);
    }
}