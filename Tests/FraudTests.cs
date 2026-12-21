using System;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using Entity;
using Dao;
using Services;
using Util;

namespace DigitalWallet.Tests
{
    [TestFixture, NonParallelizable]
    public class FraudTests
    {
        private UserService userService = null!;
        private WalletService walletService = null!;
        private FraudService fraudService = null!;
        private TransactionDao transactionDao = null!;

        private int sender;
        private int receiver;

        [SetUp]
        public void Setup()
        {
            using var connection = DBConnection.GetConnection();

            Assert.That(connection.Database,
                Is.EqualTo("DigitalWalletDB_Test").IgnoreCase);

            UserDao userDao = new UserDao();
            WalletDao walletDao = new WalletDao();
            transactionDao = new TransactionDao();

            userService = new UserService(userDao, walletDao);

            LedgerService ledgerService =
                new LedgerService(new LedgerDao());

            fraudService = new FraudService(
                new FraudDao(), transactionDao);

            walletService = new WalletService(
                walletDao, userDao, transactionDao,
                ledgerService, fraudService);

            sender = CreateWallet();
            receiver = CreateWallet();

            walletService.TopUp(sender, 60000m);
        }

        private int CreateWallet()
        {
            string token = Guid.NewGuid().ToString("N")[..12];

            int id = userService.RegisterUser(new User
            {
                UserName = "Test" + token,
                Email = token + "@gmail.com",
                PhoneNumber = "9" +
                    Random.Shared.Next(100000000, 999999999),
                KycLevel = "Premium",
                CreatedAt = DateTime.UtcNow
            });

            return walletService.GetWalletByUserId(id).WalletId;
        }

        // TC41 - Positive
        [Test, Category("Positive")]
        public void FiveTransfers_NoFraudAlert()
        {
            List<int> ids = new List<int>();

            for (int i = 0; i < 5; i++)
            {
                ids.Add(walletService.TransferMoney(
                    sender, receiver, 100m));
            }

            var alerts = fraudService.GetAllFraudAlerts();

            Assert.That(alerts.Any(
                a => ids.Contains(a.TransactionId)), Is.False);
        }

        // TC42 - Negative
        [Test, Category("Negative")]
        public void SixTransfers_FraudAlertGenerated()
        {
            List<int> ids = new List<int>();

            for (int i = 0; i < 6; i++)
            {
                ids.Add(walletService.TransferMoney(
                    sender, receiver, 100m));
            }

            int firstId = ids[0];
            int lastId = ids[5];

            DateTime first = transactionDao
                .GetTransactionById(firstId)!.TransactionDate;

            DateTime last = transactionDao
                .GetTransactionById(lastId)!.TransactionDate;

            Assert.That((last - first).TotalSeconds,
                Is.LessThanOrEqualTo(60));

            Assert.That(fraudService.GetAllFraudAlerts()
                .Any(a => a.TransactionId == lastId),
                Is.True);
        }

        // TC43 - Positive
        [Test, Category("Positive")]
        public void Transfer50000_NoFraudAlert()
        {
            int id = walletService.TransferMoney(
                sender, receiver, 50000m);

            Assert.That(fraudService.GetAllFraudAlerts()
                .Any(a => a.TransactionId == id),
                Is.False);
        }

        // TC44 - Negative
        [Test, Category("Negative")]
        public void TransferAbove50000_FraudAlertGenerated()
        {
            int id = walletService.TransferMoney(
                sender, receiver, 50001m);

            Assert.That(fraudService.GetAllFraudAlerts()
                .Any(a => a.TransactionId == id),
                Is.True);

            Assert.That(walletService.GetWalletBalance(receiver),
                Is.EqualTo(50001m));
        }
    }
}