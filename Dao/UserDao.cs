using Entity;
using Util;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public class UserDao : IUserDao
    {
        // 1. Insert User
        public int InsertUser(User user,
                              SqlConnection connection,
                              SqlTransaction transaction)
        {
            string query = @"INSERT INTO Users
                (UserName, Email, PhoneNumber, KycLevel)
                OUTPUT INSERTED.UserId
                VALUES
                (@UserName, @Email, @PhoneNumber, @KycLevel)";

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue("@UserName", user.UserName);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
            command.Parameters.AddWithValue("@KycLevel", user.KycLevel);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 2. Get User By ID
        public User? GetUserById(int userId)
        {
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = @"SELECT * FROM Users
                             WHERE UserId = @UserId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserId", userId);

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                User user = new User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    PhoneNumber = reader["PhoneNumber"].ToString()!,
                    KycLevel = reader["KycLevel"].ToString()!,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };

                return user;
            }

            return null;
        }

        // 3. Get All Users
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            string query = "SELECT * FROM Users ORDER BY UserId";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                User user = new User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    PhoneNumber = reader["PhoneNumber"].ToString()!,
                    KycLevel = reader["KycLevel"].ToString()!,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };

                users.Add(user);
            }

            return users;
        }
    }
}