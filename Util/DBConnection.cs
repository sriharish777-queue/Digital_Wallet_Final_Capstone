using Microsoft.Data.SqlClient;

namespace Util
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =PropertyUtil.GetPropertyString();
            SqlConnection connection =new SqlConnection(connectionString);
            return connection;
        }
    }
}