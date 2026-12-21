using Entity;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public interface IUserDao
    {
        int InsertUser(User user,SqlConnection connection,SqlTransaction transaction);

        User? GetUserById(int userId);

        List<User> GetAllUsers();
    }
}