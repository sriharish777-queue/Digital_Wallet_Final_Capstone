using Entity;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public interface ITransactionDao
    {
        int InsertTransaction(
            Transaction transaction,
            SqlConnection connection,
            SqlTransaction sqlTransaction);

        Transaction? GetTransactionById(int transactionId);

        List<Transaction> GetAllTransactions();

        bool UpdateTransactionStatus(
            int transactionId,
            string currentStatus,
            string newStatus,
            SqlConnection connection,
            SqlTransaction sqlTransaction);

        List<Transaction> GetRecentTransfers(
            int fromWalletId,
            DateTime startTime,
            DateTime endTime,
            SqlConnection connection,
            SqlTransaction sqlTransaction);

    }
}