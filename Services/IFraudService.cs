using Entity;
using Microsoft.Data.SqlClient;

namespace Services
{
    public interface IFraudService
    {
        void EvaluateFraud(
            Transaction transfer,
            SqlConnection connection,
            SqlTransaction transaction);

        List<FraudAlert> GetAllFraudAlerts();
    }
}