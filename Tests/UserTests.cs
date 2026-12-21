using System;
using System.Linq;
using NUnit.Framework;
using Microsoft.Data.SqlClient;
using Entity;
using Dao;
using Services;
using Exceptions;
using Util;

namespace DigitalWallet.Tests
{
    [TestFixture, NonParallelizable]
    public class UserTests
    {
        private UserService userService = null!;
        private WalletDao walletDao = null!;

        [SetUp]
        public void Setup()
        {
            // Ensure we are using the test database
            using var connection = DBConnection.GetConnection();

            Assert.That(connection.Database,
                Is.EqualTo("DigitalWalletDB_Test").IgnoreCase);

            walletDao = new WalletDao();
            userService = new UserService(
                new UserDao(), walletDao);
        }

        private User CreateUser()
        {
            string token = Guid.NewGuid().ToString("N")[..12];

            return new User
            {
                UserName = "Test" + token,
                Email = token + "@gmail.com",
                PhoneNumber = "9" +
                    Random.Shared.Next(100000000, 999999999),
                KycLevel = "Basic",
                CreatedAt = DateTime.UtcNow
            };
        }

        // TC01 - Positive
        [Test, Category("Positive")]
        public void RegisterUser_ValidDetails()
        {
            User user = CreateUser();

            int id = userService.RegisterUser(user);

            Assert.That(id, Is.GreaterThan(0));

            Wallet wallet = walletDao.GetWalletByUserId(id)!;

            Assert.That(wallet.UserId, Is.EqualTo(id));
            Assert.That(wallet.Balance, Is.EqualTo(0m));
        }

        // TC02 - Negative
        [Test, Category("Negative")]
        public void RegisterUser_EmptyName()
        {
            User user = CreateUser();
            user.UserName = "";

            Assert.Throws<ArgumentException>(() =>
                userService.RegisterUser(user));
        }

        // TC03 - Positive
        [Test, Category("Positive")]
        public void GetUser_ValidId()
        {
            int id = userService.RegisterUser(CreateUser());

            User user = userService.GetUserById(id);

            Assert.That(user.UserId, Is.EqualTo(id));

            Assert.That(userService.GetAllUsers()
                .Any(u => u.UserId == id), Is.True);
        }

        // TC04 - Negative
        [Test, Category("Negative")]
        public void GetUser_InvalidId()
        {
            Assert.Throws<UserNotFoundException>(() =>
                userService.GetUserById(int.MaxValue));
        }

        // TC05 - Positive
        [Test, Category("Positive")]
        public void RegisterUsers_UniqueEmails()
        {
            int first = userService.RegisterUser(CreateUser());
            int second = userService.RegisterUser(CreateUser());

            Assert.That(first, Is.Not.EqualTo(second));
        }

        // TC06 - Negative
        [Test, Category("Negative")]
        public void RegisterUser_DuplicateEmail()
        {
            User first = CreateUser();

            userService.RegisterUser(first);

            User second = CreateUser();
            second.Email = first.Email;

            Exception? ex = Assert.Catch(() =>
                userService.RegisterUser(second));

            Assert.That(ex,
                Is.InstanceOf<ArgumentException>()
                .Or.InstanceOf<DigitalWalletException>()
                .Or.InstanceOf<SqlException>());

            if (ex is SqlException sql)
                Assert.That(sql.Number, Is.AnyOf(2601, 2627));

            Assert.That(userService.GetAllUsers()
                .Count(u => u.Email == first.Email),
                Is.EqualTo(1));
        }
    }
}