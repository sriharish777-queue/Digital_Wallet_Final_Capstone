using Entity;
using Util;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public class FraudDao : IFraudDao
    {
        // 1. Insert Fraud Alert
        public int InsertFraudAlert(
            FraudAlert fraudAlert,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"INSERT INTO FraudAlert
                (TransactionId, AlertReason, AlertStatus)
                OUTPUT INSERTED.FraudAlertId
                VALUES
                (@TransactionId, @AlertReason, @AlertStatus)";

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue(
                "@TransactionId", fraudAlert.TransactionId);

            command.Parameters.AddWithValue(
                "@AlertReason", fraudAlert.AlertReason);

            command.Parameters.AddWithValue(
                "@AlertStatus", fraudAlert.AlertStatus);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 2. Get All Fraud Alerts
        public List<FraudAlert> GetAllFraudAlerts()
        {
            List<FraudAlert> fraudAlerts =
                new List<FraudAlert>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM FraudAlert
                             ORDER BY FraudAlertId DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                FraudAlert fraudAlert = new FraudAlert
                {
                    FraudAlertId =
                        Convert.ToInt32(reader["FraudAlertId"]),

                    TransactionId =
                        Convert.ToInt32(reader["TransactionId"]),

                    AlertReason =
                        reader["AlertReason"].ToString()!,

                    AlertStatus =
                        reader["AlertStatus"].ToString()!,

                    CreatedAt =
                        Convert.ToDateTime(reader["CreatedAt"])
                };

                fraudAlerts.Add(fraudAlert);
            }

            return fraudAlerts;
        }
    }
}