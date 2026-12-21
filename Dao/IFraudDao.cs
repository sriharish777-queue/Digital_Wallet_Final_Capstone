using Entity;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public interface IFraudDao
    {
        int InsertFraudAlert(
            FraudAlert fraudAlert,
            SqlConnection connection,
            SqlTransaction transaction);

        List<FraudAlert> GetAllFraudAlerts();
    }
}