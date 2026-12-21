using Entity;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public interface ILedgerDao
    {
        int InsertLedgerEntry(
            LedgerEntry ledgerEntry,
            SqlConnection connection,
            SqlTransaction transaction);

        List<LedgerEntry> GetLedgerEntries(
            int? transactionId = null);

        List<LedgerEntry> GetWalletStatement(
            int walletId,
            DateTime startDate,
            DateTime endDate);
    }
}