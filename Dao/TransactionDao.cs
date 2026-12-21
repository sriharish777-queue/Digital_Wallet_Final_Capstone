using Entity;
using Util;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public class TransactionDao : ITransactionDao
    {
        // 1. Insert Transaction
        public int InsertTransaction(
            Transaction transaction,
            SqlConnection connection,
            SqlTransaction sqlTransaction)
        {
            string query = @"INSERT INTO Transactions
                (FromWalletId, ToWalletId, MerchantId,
                 TransactionType, Amount, Fee, Status,
                 TransactionDate, OriginalTransactionId)
                OUTPUT INSERTED.TransactionId
                VALUES
                (@FromWalletId, @ToWalletId, @MerchantId,
                 @TransactionType, @Amount, @Fee, @Status,
                 @TransactionDate, @OriginalTransactionId)";

            using SqlCommand command =
                new SqlCommand(query, connection, sqlTransaction);

            command.Parameters.AddWithValue(
                "@FromWalletId",
                (object?)transaction.FromWalletId ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@ToWalletId",
                (object?)transaction.ToWalletId ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@MerchantId",
                (object?)transaction.MerchantId ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@TransactionType", transaction.TransactionType);

            command.Parameters.AddWithValue(
                "@Amount", transaction.Amount);

            command.Parameters.AddWithValue(
                "@Fee", transaction.Fee);

            command.Parameters.AddWithValue(
                "@Status", transaction.Status);

            command.Parameters.Add(
                "@TransactionDate",
                System.Data.SqlDbType.DateTime2).Value =
                transaction.TransactionDate;

            command.Parameters.AddWithValue(
                "@OriginalTransactionId",
                (object?)transaction.OriginalTransactionId ?? DBNull.Value);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 2. Get Transaction By ID
        public Transaction? GetTransactionById(int transactionId)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM Transactions
                             WHERE TransactionId = @TransactionId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@TransactionId", transactionId);

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return ReadTransaction(reader);
            }

            return null;
        }

        // 3. Get All Transactions
        public List<Transaction> GetAllTransactions()
        {
            List<Transaction> transactions =
                new List<Transaction>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM Transactions
                             ORDER BY TransactionId DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                transactions.Add(ReadTransaction(reader));
            }

            return transactions;
        }

        // 4. Update Transaction Status
        public bool UpdateTransactionStatus(
            int transactionId,
            string currentStatus,
            string newStatus,
            SqlConnection connection,
            SqlTransaction sqlTransaction)
        {
            string query = @"UPDATE Transactions
                SET Status = @NewStatus
                WHERE TransactionId = @TransactionId
                AND Status = @CurrentStatus";

            using SqlCommand command =
                new SqlCommand(query, connection, sqlTransaction);

            command.Parameters.AddWithValue(
                "@TransactionId", transactionId);

            command.Parameters.AddWithValue(
                "@CurrentStatus", currentStatus);

            command.Parameters.AddWithValue(
                "@NewStatus", newStatus);

            return command.ExecuteNonQuery() > 0;
        }

        // 5. Get Recent Transfers
        public List<Transaction> GetRecentTransfers(
            int fromWalletId,
            DateTime startTime,
            DateTime endTime,
            SqlConnection connection,
            SqlTransaction sqlTransaction)
        {
            List<Transaction> transactions =
                new List<Transaction>();

            string query = @"SELECT * FROM Transactions
                WHERE FromWalletId = @FromWalletId
                AND TransactionType = 'Transfer'
                AND Status = 'Completed'
                AND TransactionDate >= @StartTime
                AND TransactionDate <= @EndTime
                ORDER BY TransactionDate, TransactionId";

            using SqlCommand command =
                new SqlCommand(query, connection, sqlTransaction);

            command.Parameters.AddWithValue(
                "@FromWalletId", fromWalletId);

            command.Parameters.Add(
                "@StartTime",
                System.Data.SqlDbType.DateTime2).Value = startTime;

            command.Parameters.Add(
                "@EndTime",
                System.Data.SqlDbType.DateTime2).Value = endTime;

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                transactions.Add(ReadTransaction(reader));
            }

            return transactions;
        }

        // Helper Method
        private Transaction ReadTransaction(SqlDataReader reader)
        {
            return new Transaction
            {
                TransactionId =
                    Convert.ToInt32(reader["TransactionId"]),

                FromWalletId =
                    reader["FromWalletId"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["FromWalletId"]),

                ToWalletId =
                    reader["ToWalletId"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["ToWalletId"]),

                MerchantId =
                    reader["MerchantId"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["MerchantId"]),

                TransactionType =
                    reader["TransactionType"].ToString()!,

                Amount =
                    Convert.ToDecimal(reader["Amount"]),

                Fee =
                    Convert.ToDecimal(reader["Fee"]),

                Status =
                    reader["Status"].ToString()!,

                TransactionDate =
                    Convert.ToDateTime(reader["TransactionDate"]),

                OriginalTransactionId =
                    reader["OriginalTransactionId"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["OriginalTransactionId"])
            };
        }
    }
}