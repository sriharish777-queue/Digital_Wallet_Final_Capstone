using Entity;

namespace Services
{
    public interface IUserService
    {
        int RegisterUser(User user);

        User GetUserById(int userId);

        List<User> GetAllUsers();
    }
}