using System;
using System.Linq;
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
    public class TransactionTests
    {
        private UserDao userDao = null!;
        private WalletDao walletDao = null!;
        private TransactionDao transactionDao = null!;

        private UserService userService = null!;
        private WalletService walletService = null!;
        private TransactionService transactionService = null!;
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

            transactionService = new TransactionService(
                transactionDao, walletDao, ledgerService);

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

        // TC31 - Positive
        [Test, Category("Positive")]
        public void SuccessfulTransfer_CompletedStatus()
        {
            int id = walletService.TransferMoney(
                sender, receiver, 200m);

            Transaction transaction =
                transactionService.GetTransactionById(id);

            Assert.That(transaction.Status,
                Is.EqualTo("Completed"));

            Assert.That(transaction.Amount, Is.EqualTo(200m));
            Assert.That(transaction.Fee, Is.EqualTo(2m));

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(798m));

            Assert.That(transactionService.GetAllTransactions()
                .Any(t => t.TransactionId == id), Is.True);
        }

        // TC32 - Negative
        [Test, Category("Negative")]
        public void FailedTransfer_FailedStatus()
        {
            Mock<IWalletDao> mock = new Mock<IWalletDao>();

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

                    return walletDao.UpdateWalletBalance(
                        id, amount, con, tran);
                });

            WalletService service = new WalletService(
                mock.Object, userDao, transactionDao,
                ledgerService, fraudService);

            Assert.Throws<InvalidOperationException>(() =>
                service.TransferMoney(sender, receiver, 300m));

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(1000m));

            Assert.That(walletService.GetWalletBalance(receiver),
                Is.EqualTo(0m));

            Assert.That(
                transactionService.GetTransactionsByWalletId(sender)
                    .Any(t => t.Status == "Failed" &&
                        t.ToWalletId == receiver &&
                        t.Amount == 300m),
                Is.True);
        }

        // TC33 - Positive
        [Test, Category("Positive")]
        public void ReverseTransaction_Successful()
        {
            int id = walletService.TransferMoney(
                sender, receiver, 200m);

            transactionService.ReverseTransaction(id);

            Assert.That(
                transactionService.GetTransactionById(id).Status,
                Is.EqualTo("Reversed"));

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(1000m));

            Assert.That(walletService.GetWalletBalance(receiver),
                Is.EqualTo(0m));

            Transaction reversal =
                transactionService.GetTransactionsByWalletId(sender)
                    .Single(t => t.OriginalTransactionId == id);

            Assert.That(
                ledgerService.IsLedgerBalanced(reversal.TransactionId),
                Is.True);
        }

        // TC34 - Negative
        [Test, Category("Negative")]
        public void ReverseTransaction_AlreadyReversed()
        {
            int id = walletService.TransferMoney(
                sender, receiver, 200m);

            transactionService.ReverseTransaction(id);

            Exception? ex = Assert.Catch(() =>
                transactionService.ReverseTransaction(id));

            Assert.That(ex,
                Is.InstanceOf<InvalidOperationException>()
                .Or.InstanceOf<ArgumentException>()
                .Or.InstanceOf<DigitalWalletException>());

            Assert.That(walletService.GetWalletBalance(sender),
                Is.EqualTo(1000m));

            Assert.That(
                transactionService.GetTransactionsByWalletId(sender)
                    .Count(t => t.OriginalTransactionId == id),
                Is.EqualTo(1));
        }

        // TC35 - Positive
        [Test, Category("Positive")]
        public void GetTransactions_ValidWalletId()
        {
            int third = CreateWallet();

            int outgoing = walletService.TransferMoney(
                sender, receiver, 100m);

            int incoming = walletService.TransferMoney(
                receiver, sender, 50m);

            int unrelated = walletService.TransferMoney(
                receiver, third, 10m);

            var result = transactionService
                .GetTransactionsByWalletId(sender);

            Assert.That(result.Any(
                t => t.TransactionId == outgoing), Is.True);

            Assert.That(result.Any(
                t => t.TransactionId == incoming), Is.True);

            Assert.That(result.Any(
                t => t.TransactionId == unrelated), Is.False);
        }

        // TC36 - Negative
        [Test, Category("Negative")]
        public void GetTransactions_InvalidId()
        {
            Assert.Throws<WalletNotFoundException>(() =>
                transactionService.GetTransactionsByWalletId(
                    int.MaxValue));

            Assert.Throws<TransactionNotFoundException>(() =>
                transactionService.GetTransactionById(int.MaxValue));
        }
    }
}