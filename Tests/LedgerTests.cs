using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using NUnit.Framework;
using Moq;
using Entity;
using Dao;
using Services;
using Exceptions;
using Util;

namespace DigitalWallet.Tests
{
    [TestFixture, NonParallelizable]
    public class LedgerTests
    {
        private UserService userService = null!;
        private WalletService walletService = null!;
        private LedgerService ledgerService = null!;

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
            TransactionDao transactionDao = new TransactionDao();

            userService = new UserService(userDao, walletDao);

            ledgerService = new LedgerService(new LedgerDao());

            FraudService fraudService = new FraudService(
                new FraudDao(), transactionDao);

            walletService = new WalletService(
                walletDao, userDao, transactionDao,
                ledgerService, fraudService);

            sender = CreateWallet();
            receiver = CreateWallet();

            walletService.TopUp(sender, 1000m);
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
                KycLevel = "Basic",
                CreatedAt = DateTime.UtcNow
            });

            return walletService.GetWalletByUserId(id).WalletId;
        }

        // TC37 - Positive
        [Test, Category("Positive")]
        public void Ledger_DebitEqualsCredit()
        {
            int id = walletService.TransferMoney(
                sender, receiver, 100m);

            List<LedgerEntry> entries =
                ledgerService.GetLedgerEntries(id);

            decimal debit = entries
                .Where(e => e.EntryType == "Debit")
                .Sum(e => e.Amount);

            decimal credit = entries
                .Where(e => e.EntryType == "Credit")
                .Sum(e => e.Amount);

            Assert.That(debit, Is.EqualTo(101m));
            Assert.That(credit, Is.EqualTo(101m));

            Assert.That(
                ledgerService.IsLedgerBalanced(id),
                Is.True);
        }

        // TC38 - Negative
        [Test, Category("Negative")]
        public void Ledger_Unbalanced()
        {
            Mock<ILedgerDao> mock = new Mock<ILedgerDao>();

            List<LedgerEntry> entries = new List<LedgerEntry>
            {
                new LedgerEntry
                {
                    TransactionId = 1,
                    EntryType = "Debit",
                    Amount = 100m
                },
                new LedgerEntry
                {
                    TransactionId = 1,
                    EntryType = "Credit",
                    Amount = 90m
                }
            };

            mock.Setup(d => d.GetLedgerEntries(1))
                .Returns(entries);

            LedgerService service =
                new LedgerService(mock.Object);

            Assert.That(service.IsLedgerBalanced(1),
                Is.False);
        }

        // TC39 - Positive
        [Test, Category("Positive")]
        public void Ledger_PlatformFeeEntry()
        {
            int id = walletService.TransferMoney(
                sender, receiver, 200m);

            List<LedgerEntry> entries =
                ledgerService.GetLedgerEntries(id);

            Assert.That(entries.Any(e =>
                e.AccountType == "PlatformFee" &&
                e.EntryType == "Credit" &&
                e.Amount == 2m), Is.True);

            Assert.That(entries
                .Where(e => e.WalletId == sender &&
                    e.EntryType == "Debit")
                .Sum(e => e.Amount),
                Is.EqualTo(202m));
        }

        // TC40 - Negative
        [Test, Category("Negative")]
        public void Ledger_NegativeAmount()
        {
            int id = walletService.TopUp(sender, 100m);

            using SqlConnection connection =
                DBConnection.GetConnection();

            if (connection.State != System.Data.ConnectionState.Open)
                connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                Exception? ex = Assert.Catch(() =>
                    ledgerService.AddDebitEntry(
                        id, "Wallet", sender, null,
                        -100m, connection, transaction));

                Assert.That(ex,
                    Is.InstanceOf<ArgumentException>()
                    .Or.InstanceOf<DigitalWalletException>()
                    .Or.InstanceOf<SqlException>());

                if (ex is SqlException sql)
                    Assert.That(sql.Number, Is.EqualTo(547));
            }
            finally
            {
                transaction.Rollback();
            }
        }
    }
}