using Entity;
using Dao;
using Util;
using Exceptions;
using Microsoft.Data.SqlClient;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserDao userDao;
        private readonly IWalletDao walletDao;

        public UserService(IUserDao userDao, IWalletDao walletDao)
        {
            this.userDao = userDao;
            this.walletDao = walletDao;
        }

        public int RegisterUser(User user)
        {
            // Validate user details
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            if (string.IsNullOrWhiteSpace(user.UserName))
            {
                throw new ArgumentException("User name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(user.Email))
            {
                throw new ArgumentException("Email cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(user.PhoneNumber))
            {
                throw new ArgumentException("Phone number cannot be empty.");
            }

            if (user.KycLevel != "Basic" &&
                user.KycLevel != "Standard" &&
                user.KycLevel != "Premium")
            {
                throw new ArgumentException("Invalid KYC level.");
            }

            using SqlConnection connection = DBConnection.GetConnection();

            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // Insert user
                int userId = userDao.InsertUser(
                    user, connection, transaction);

                // Create wallet for the registered user
                Wallet wallet = new Wallet
                {
                    UserId = userId,
                    Balance = 0,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                };

                walletDao.CreateWallet(
                    wallet, connection, transaction);

                // Save both operations
                transaction.Commit();

                return userId;
            }
            catch (SqlException ex) when
                (ex.Number == 2601 || ex.Number == 2627)
            {
                transaction.Rollback();

                throw new DigitalWalletException(
                    "Duplicate email, phone number or wallet record.");
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public User GetUserById(int userId)
        {
            User? user = userDao.GetUserById(userId);

            if (user == null)
            {
                throw new UserNotFoundException(
                    $"User with ID {userId} not found.");
            }

            return user;
        }

        public List<User> GetAllUsers()
        {
            return userDao.GetAllUsers();
        }
    }
}