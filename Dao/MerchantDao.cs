using Entity;
using Util;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public class MerchantDao : IMerchantDao
    {
        // 1. Insert Merchant
        public int InsertMerchant(Merchant merchant)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"INSERT INTO Merchant
                (MerchantName, Category, PhoneNumber, Status)
                OUTPUT INSERTED.MerchantId
                VALUES
                (@MerchantName, @Category, @PhoneNumber, @Status)";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@MerchantName", merchant.MerchantName);
            command.Parameters.AddWithValue("@Category", merchant.Category);
            command.Parameters.AddWithValue("@PhoneNumber", merchant.PhoneNumber);
            command.Parameters.AddWithValue("@Status", merchant.Status);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 2. Get Merchant By ID
        public Merchant? GetMerchantById(int merchantId)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM Merchant
                             WHERE MerchantId = @MerchantId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@MerchantId", merchantId);

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                Merchant merchant = new Merchant
                {
                    MerchantId = Convert.ToInt32(reader["MerchantId"]),
                    MerchantName = reader["MerchantName"].ToString()!,
                    Category = reader["Category"].ToString()!,
                    PhoneNumber = reader["PhoneNumber"].ToString()!,
                    Status = reader["Status"].ToString()!,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };

                return merchant;
            }

            return null;
        }

        // 3. Get All Merchants
        public List<Merchant> GetAllMerchants()
        {
            List<Merchant> merchants = new List<Merchant>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = "SELECT * FROM Merchant ORDER BY MerchantId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Merchant merchant = new Merchant
                {
                    MerchantId = Convert.ToInt32(reader["MerchantId"]),
                    MerchantName = reader["MerchantName"].ToString()!,
                    Category = reader["Category"].ToString()!,
                    PhoneNumber = reader["PhoneNumber"].ToString()!,
                    Status = reader["Status"].ToString()!,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };

                merchants.Add(merchant);
            }

            return merchants;
        }
    }
}