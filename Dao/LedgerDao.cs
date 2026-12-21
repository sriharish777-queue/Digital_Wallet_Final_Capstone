using Entity;
using Util;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public class LedgerDao : ILedgerDao
    {
        // 1. Insert Ledger Entry
        public int InsertLedgerEntry(
            LedgerEntry ledgerEntry,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"INSERT INTO LedgerEntry
                (TransactionId, AccountType, WalletId,
                 MerchantId, EntryType, Amount)
                OUTPUT INSERTED.LedgerEntryId
                VALUES
                (@TransactionId, @AccountType, @WalletId,
                 @MerchantId, @EntryType, @Amount)";

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue(
                "@TransactionId", ledgerEntry.TransactionId);

            command.Parameters.AddWithValue(
                "@AccountType", ledgerEntry.AccountType);

            command.Parameters.AddWithValue(
                "@WalletId",
                (object?)ledgerEntry.WalletId ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@MerchantId",
                (object?)ledgerEntry.MerchantId ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@EntryType", ledgerEntry.EntryType);

            command.Parameters.AddWithValue(
                "@Amount", ledgerEntry.Amount);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 2. Get Ledger Entries
        public List<LedgerEntry> GetLedgerEntries(
            int? transactionId = null)
        {
            List<LedgerEntry> entries = new List<LedgerEntry>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = "SELECT * FROM LedgerEntry";

            if (transactionId.HasValue)
            {
                query += " WHERE TransactionId = @TransactionId";
            }

            query += " ORDER BY LedgerEntryId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            if (transactionId.HasValue)
            {
                command.Parameters.AddWithValue(
                    "@TransactionId", transactionId.Value);
            }

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                entries.Add(ReadLedgerEntry(reader));
            }

            return entries;
        }

        // 3. Get Wallet Statement
        public List<LedgerEntry> GetWalletStatement(
            int walletId,
            DateTime startDate,
            DateTime endDate)
        {
            List<LedgerEntry> entries = new List<LedgerEntry>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM LedgerEntry
                WHERE WalletId = @WalletId
                AND EntryDate >= @StartDate
                AND EntryDate < @EndDate
                ORDER BY EntryDate, LedgerEntryId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@WalletId", walletId);

            command.Parameters.Add(
                "@StartDate",
                System.Data.SqlDbType.DateTime2).Value = startDate;

            command.Parameters.Add(
                "@EndDate",
                System.Data.SqlDbType.DateTime2).Value = endDate;

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                entries.Add(ReadLedgerEntry(reader));
            }

            return entries;
        }

        // Helper Method
        private LedgerEntry ReadLedgerEntry(SqlDataReader reader)
        {
            return new LedgerEntry
            {
                LedgerEntryId =
                    Convert.ToInt32(reader["LedgerEntryId"]),

                TransactionId =
                    Convert.ToInt32(reader["TransactionId"]),

                AccountType =
                    reader["AccountType"].ToString()!,

                WalletId =
                    reader["WalletId"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["WalletId"]),

                MerchantId =
                    reader["MerchantId"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["MerchantId"]),

                EntryType =
                    reader["EntryType"].ToString()!,

                Amount =
                    Convert.ToDecimal(reader["Amount"]),

                EntryDate =
                    Convert.ToDateTime(reader["EntryDate"])
            };
        }
    }
}