using Entity;
using Util;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public class WalletDao : IWalletDao
    {
        // 1. Create Wallet
        public int CreateWallet(Wallet wallet,
                                SqlConnection connection,
                                SqlTransaction transaction)
        {
            string query = @"INSERT INTO Wallet
                (UserId, Balance, Status)
                OUTPUT INSERTED.WalletId
                VALUES (@UserId, @Balance, @Status)";

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue("@UserId", wallet.UserId);
            command.Parameters.AddWithValue("@Balance", wallet.Balance);
            command.Parameters.AddWithValue("@Status", wallet.Status);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 2. Get Wallet By User ID
        public Wallet? GetWalletByUserId(int userId)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM Wallet
                             WHERE UserId = @UserId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserId", userId);

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                Wallet wallet = new Wallet
                {
                    WalletId = Convert.ToInt32(reader["WalletId"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    Balance = Convert.ToDecimal(reader["Balance"]),
                    Status = reader["Status"].ToString()!,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };

                return wallet;
            }

            return null;
        }

        // 3. Get Wallet By Wallet ID
        public Wallet? GetWalletById(int walletId)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM Wallet
                             WHERE WalletId = @WalletId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@WalletId", walletId);

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                Wallet wallet = new Wallet
                {
                    WalletId = Convert.ToInt32(reader["WalletId"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    Balance = Convert.ToDecimal(reader["Balance"]),
                    Status = reader["Status"].ToString()!,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };

                return wallet;
            }

            return null;
        }

        // 4. Update Wallet Balance
        public bool UpdateWalletBalance(
            int walletId,
            decimal amount,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"UPDATE Wallet
                SET Balance = Balance + @Amount
                WHERE WalletId = @WalletId
                AND Status = 'Active'
                AND Balance + @Amount >= 0";

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue("@WalletId", walletId);
            command.Parameters.AddWithValue("@Amount", amount);

            return command.ExecuteNonQuery() > 0;
        }
    }
}