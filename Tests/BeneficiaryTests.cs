using System;
using System.Linq;
using Microsoft.Data.SqlClient;
using NUnit.Framework;
using Entity;
using Dao;
using Services;
using Exceptions;
using Util;

namespace DigitalWallet.Tests
{
    [TestFixture, NonParallelizable]
    public class BeneficiaryTests
    {
        private UserService userService = null!;
        private BeneficiaryService beneficiaryService = null!;

        private int userId;
        private int beneficiaryId;
        private int secondBeneficiaryId;

        [SetUp]
        public void Setup()
        {
            using var connection = DBConnection.GetConnection();

            Assert.That(connection.Database,
                Is.EqualTo("DigitalWalletDB_Test").IgnoreCase);

            UserDao userDao = new UserDao();

            userService = new UserService(
                userDao, new WalletDao());

            beneficiaryService = new BeneficiaryService(
                new BeneficiaryDao(), userDao);

            userId = CreateUser();
            beneficiaryId = CreateUser();
            secondBeneficiaryId = CreateUser();
        }

        private int CreateUser()
        {
            string token = Guid.NewGuid().ToString("N")[..12];

            User user = new User
            {
                UserName = "Test" + token,
                Email = token + "@gmail.com",
                PhoneNumber = "9" +
                    Random.Shared.Next(100000000, 999999999),
                KycLevel = "Basic",
                CreatedAt = DateTime.UtcNow
            };

            return userService.RegisterUser(user);
        }

        // TC25 - Positive
        [Test, Category("Positive")]
        public void AddBeneficiary_ValidUser()
        {
            beneficiaryService.AddBeneficiary(
                userId, beneficiaryId);

            Assert.That(
                beneficiaryService.GetBeneficiaries(userId)
                    .Any(b => b.BeneficiaryUserId == beneficiaryId),
                Is.True);
        }

        // TC26 - Negative
        [Test, Category("Negative")]
        public void AddBeneficiary_Duplicate()
        {
            beneficiaryService.AddBeneficiary(
                userId, beneficiaryId);

            Exception? ex = Assert.Catch(() =>
                beneficiaryService.AddBeneficiary(
                    userId, beneficiaryId));

            Assert.That(ex,
                Is.InstanceOf<ArgumentException>()
                .Or.InstanceOf<DigitalWalletException>()
                .Or.InstanceOf<InvalidOperationException>()
                .Or.InstanceOf<SqlException>());

            if (ex is SqlException sql)
                Assert.That(sql.Number, Is.AnyOf(2601, 2627));

            Assert.That(
                beneficiaryService.GetBeneficiaries(userId)
                    .Count(b => b.BeneficiaryUserId == beneficiaryId),
                Is.EqualTo(1));
        }

        // TC27 - Positive
        [Test, Category("Positive")]
        public void AddMultipleBeneficiaries_Successful()
        {
            beneficiaryService.AddBeneficiary(
                userId, beneficiaryId);

            beneficiaryService.AddBeneficiary(
                userId, secondBeneficiaryId);

            beneficiaryService.AddBeneficiary(
                beneficiaryId, secondBeneficiaryId);

            Assert.That(
                beneficiaryService.GetBeneficiaries(userId).Count,
                Is.EqualTo(2));

            Assert.That(
                beneficiaryService.GetBeneficiaries(beneficiaryId)
                    .Any(b =>
                        b.BeneficiaryUserId == secondBeneficiaryId),
                Is.True);
        }

        // TC28 - Negative
        [Test, Category("Negative")]
        public void AddBeneficiary_SameUser(){
    Assert.Throws<DigitalWalletException>(() =>
        beneficiaryService.AddBeneficiary(userId, userId));
}

        // TC29 - Positive
        [Test, Category("Positive")]
        public void RemoveBeneficiary_ExistingUser()
        {
            beneficiaryService.AddBeneficiary(
                userId, beneficiaryId);

            beneficiaryService.RemoveBeneficiary(
                userId, beneficiaryId);

            Assert.That(
                beneficiaryService.GetBeneficiaries(userId)
                    .Any(b => b.BeneficiaryUserId == beneficiaryId),
                Is.False);
        }

        // TC30 - Negative
        [Test, Category("Negative")]
        public void AddBeneficiary_InvalidUser()
        {
            Assert.Throws<UserNotFoundException>(() =>
                beneficiaryService.AddBeneficiary(
                    userId, int.MaxValue));
        }
    }
}