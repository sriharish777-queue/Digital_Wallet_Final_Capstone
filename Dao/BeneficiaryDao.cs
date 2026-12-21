using Entity;
using Util;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public class BeneficiaryDao : IBeneficiaryDao
    {
        // 1. Add Beneficiary
        public int AddBeneficiary(Beneficiary beneficiary)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"INSERT INTO Beneficiary
                (UserId, BeneficiaryUserId)
                OUTPUT INSERTED.BeneficiaryId
                VALUES (@UserId, @BeneficiaryUserId)";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", beneficiary.UserId);

            command.Parameters.AddWithValue(
                "@BeneficiaryUserId", beneficiary.BeneficiaryUserId);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 2. Get Beneficiaries
        public List<Beneficiary> GetBeneficiaries(int userId)
        {
            List<Beneficiary> beneficiaries =
                new List<Beneficiary>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM Beneficiary
                             WHERE UserId = @UserId
                             ORDER BY BeneficiaryId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserId", userId);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Beneficiary beneficiary = new Beneficiary
                {
                    BeneficiaryId = Convert.ToInt32(reader["BeneficiaryId"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    BeneficiaryUserId = Convert.ToInt32(reader["BeneficiaryUserId"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };

                beneficiaries.Add(beneficiary);
            }

            return beneficiaries;
        }

        // 3. Remove Beneficiary
        public bool RemoveBeneficiary(int userId,
                                      int beneficiaryUserId)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"DELETE FROM Beneficiary
                WHERE UserId = @UserId
                AND BeneficiaryUserId = @BeneficiaryUserId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            command.Parameters.AddWithValue(
                "@BeneficiaryUserId", beneficiaryUserId);

            return command.ExecuteNonQuery() > 0;
        }
    }
}