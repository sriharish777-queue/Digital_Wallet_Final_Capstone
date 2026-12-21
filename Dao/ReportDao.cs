using Util;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public class ReportDao : IReportDao
    {
        // 1. Get Daily Merchant Volume
        public Dictionary<string, decimal> GetDailyMerchantVolume(
            DateTime date)
        {
            Dictionary<string, decimal> report =
                new Dictionary<string, decimal>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT M.MerchantId,
                                    M.MerchantName,
                                    SUM(T.Amount) AS TotalVolume
                             FROM Merchant M
                             INNER JOIN Transactions T
                             ON M.MerchantId = T.MerchantId
                             WHERE T.TransactionType = 'MerchantPayment'
                             AND T.Status = 'Completed'
                             AND T.TransactionDate >= @StartDate
                             AND T.TransactionDate < @EndDate
                             GROUP BY M.MerchantId, M.MerchantName
                             ORDER BY TotalVolume DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@StartDate",
                System.Data.SqlDbType.DateTime2).Value = date.Date;

            command.Parameters.Add(
                "@EndDate",
                System.Data.SqlDbType.DateTime2).Value =
                date.Date.AddDays(1);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int merchantId =
                    Convert.ToInt32(reader["MerchantId"]);

                string merchantName =
                    reader["MerchantName"].ToString()!;

                decimal totalVolume =
                    Convert.ToDecimal(reader["TotalVolume"]);

                report.Add(
                    merchantId + " - " + merchantName,
                    totalVolume);
            }

            return report;
        }

        // 2. Get Fraud Transaction Percentage
        public decimal GetFraudTransactionPercentage()
{
    using SqlConnection connection =
        DBConnection.GetConnection();

    connection.Open();

    string query = @"SELECT COALESCE(
        (SELECT COUNT(*) FROM VW_FraudTransactionSummary)
        * 100.0
        /
        NULLIF(
            (SELECT COUNT(*) FROM Transactions), 0
        ), 0)";

    using SqlCommand command =
        new SqlCommand(query, connection);

    return Convert.ToDecimal(command.ExecuteScalar());
}
    }
}