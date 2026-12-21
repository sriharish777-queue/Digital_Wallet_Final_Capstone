using System;
using System.Linq;
using NUnit.Framework;
using Microsoft.Data.SqlClient;
using Moq;
using Entity;
using Dao;
using Services;
using Exceptions;
using Util;

namespace DigitalWallet.Tests
{
    [TestFixture, NonParallelizable]
    public class WalletTests
    {
        private UserDao userDao = null!;
        private WalletDao walletDao = null!;
        private TransactionDao transactionDao = null!;

        private UserService userService = null!;
        private WalletService walletService = null!;
        private LedgerService ledgerService = null!;
        private FraudService fraudService = null!;

        private int sender;
        private int receiver;

        [SetUp]
        public void Setup()
        {
            using var connection = DBConnection.GetConnection();

            Assert.That(connection.Database,
                Is.EqualTo("DigitalWalletDB_Test").IgnoreCase);

            userDao = new UserDao();
            walletDao = new WalletDao();
            transactionDao = new TransactionDao();

            userService = new UserService(userDao, walletDao);

            ledgerService = new LedgerService(new LedgerDao());

            fraudService = new FraudService(
                new FraudDao(), transactionDao);

            walletService = new WalletService(
                walletDao, userDao, transactionDao,
                ledgerService, fraudService);

            sender = CreateWallet();
            receiver = CreateWallet();

            walletService.TopUp(sender, 5000m);
        }

        private int CreateWallet()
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

            int id = userService.RegisterUser(user);

            return walletService.GetWalletByUserId(id).WalletId;
        }

        // TC07 - Positive (BR1)
        [Test, Category("Positive")]
        public void TransferMoney_Successful()
        {
            walletService.TransferMoney(sender, receiver, 1000m);

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(3990m));

            Assert.That(walletService.GetWalletBalance(receiver),
                Is.EqualTo(1000m));
        }

        // TC08 - Negative (BR1)
        [Test, Category("Negative")]
        public void TransferMoney_RollbackOnFailure()
        {
            Mock<IWalletDao> mock = new Mock<IWalletDao>();

            bool debitApplied = false;

            mock.Setup(d => d.GetWalletById(It.IsAny<int>()))
                .Returns((int id) => walletDao.GetWalletById(id));

            mock.Setup(d => d.UpdateWalletBalance(
                    It.IsAny<int>(),
                    It.IsAny<decimal>(),
                    It.IsAny<SqlConnection>(),
                    It.IsAny<SqlTransaction>()))
                .Returns((int id, decimal amount,
                    SqlConnection con, SqlTransaction tran) =>
                {
                    if (id == receiver && amount > 0)
                    {
                        throw new InvalidOperationException(
                            "Credit failed");
                    }

                    bool updated = walletDao.UpdateWalletBalance(
                        id, amount, con, tran);

                    if (id == sender && amount < 0 && updated)
                        debitApplied = true;

                    return updated;
                });

            WalletService service = new WalletService(
                mock.Object, userDao, transactionDao,
                ledgerService, fraudService);

            Assert.Throws<InvalidOperationException>(() =>
                service.TransferMoney(sender, receiver, 1000m));

            Assert.That(debitApplied, Is.True);

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(5000m));

            Assert.That(walletService.GetWalletBalance(receiver),
                Is.EqualTo(0m));
        }

        // TC09 - Positive (BR2)
        [Test, Category("Positive")]
        public void Withdraw_EntireBalance()
        {
            walletService.Withdraw(sender, 5000m);

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(0m));
        }

        // TC10 - Negative (BR2)
        [Test, Category("Negative")]
        public void Withdraw_InsufficientBalance()
        {
            Assert.Throws<InsufficientBalanceException>(() =>
                walletService.Withdraw(sender, 6000m));

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(5000m));
        }

        // TC11 - Positive (BR3)
        [Test, Category("Positive")]
        public void Transfer_WithinKycLimit()
        {
            walletService.TopUp(sender, 10000m);

            walletService.TransferMoney(sender, receiver, 10000m);

            Assert.That(walletService.GetWalletBalance(receiver),
                Is.EqualTo(10000m));

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(4900m));
        }

        // TC12 - Negative (BR3)
        [Test, Category("Negative")]
        public void Transfer_AboveKycLimit()
        {
            walletService.TopUp(sender, 10000m);

            Assert.Throws<KycLimitExceededException>(() =>
                walletService.TransferMoney(
                    sender, receiver, 10001m));

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(15000m));
        }

        // TC13 - Positive
        [Test, Category("Positive")]
        public void TopUp_ValidAmount()
        {
            walletService.TopUp(sender, 1000m);

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(6000m));
        }

        // TC14 - Negative
        [Test, Category("Negative")]
        public void TopUp_InvalidAmount()
        {
            Assert.Throws<InvalidAmountException>(() =>
                walletService.TopUp(sender, -500m));

            Assert.Throws<InvalidAmountException>(() =>
                walletService.TopUp(sender, 0.001m));

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(5000m));
        }

        // TC15 - Positive
        [Test, Category("Positive")]
        public void Withdraw_ValidAmount()
        {
            walletService.Withdraw(sender, 1000m);

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(4000m));
        }

        // TC16 - Negative
        [Test, Category("Negative")]
        public void Withdraw_ZeroAmount()
        {
            Assert.Throws<InvalidAmountException>(() =>
                walletService.Withdraw(sender, 0m));
        }

        // TC17 - Positive
        [Test, Category("Positive")]
        public void Transfer_FeeCalculation()
        {
            int id = walletService.TransferMoney(
                sender, receiver, 12.50m);

            Transaction transaction =
                transactionDao.GetTransactionById(id)!;

            Assert.That(transaction.Fee, Is.EqualTo(0.13m));

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(4987.37m));
        }

        // TC18 - Negative
        [Test, Category("Negative")]
         public void Transfer_SameWallet()
{
    Assert.Throws<DigitalWalletException>(() =>
        walletService.TransferMoney(sender, sender, 100m));
}

        // TC19 - Positive
        [Test, Category("Positive")]
        public void Transfer_ActiveWallet()
        {
            walletService.TransferMoney(sender, receiver, 500m);

            Assert.That(walletService.GetWalletBalance(receiver),
                Is.EqualTo(500m));
        }

        // TC20 - Negative
        [Test, Category("Negative")]
        public void Transfer_InactiveWallet()
        {
            Wallet wallet = walletDao.GetWalletById(sender)!;
            wallet.Status = "Inactive";

            Mock<IWalletDao> mock = new Mock<IWalletDao>();

            mock.Setup(d => d.GetWalletById(sender))
                .Returns(wallet);

            mock.Setup(d => d.GetWalletById(receiver))
                .Returns(walletDao.GetWalletById(receiver));

            WalletService service = new WalletService(
                mock.Object, userDao, transactionDao,
                ledgerService, fraudService);

            Assert.Throws<WalletInactiveException>(() =>
                service.TransferMoney(sender, receiver, 500m));
        }
    }
}