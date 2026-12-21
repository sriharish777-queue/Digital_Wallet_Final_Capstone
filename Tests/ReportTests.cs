using System;
using System.Linq;
using Microsoft.Data.SqlClient;
using NUnit.Framework;
using Entity;
using Dao;
using Services;
using Util;

namespace DigitalWallet.Tests
{
    [TestFixture, NonParallelizable]
    public class ReportTests
    {
        private UserService userService = null!;
        private WalletService walletService = null!;
        private MerchantService merchantService = null!;
        private ReportService reportService = null!;
        private FraudService fraudService = null!;

        private TransactionDao transactionDao = null!;
        private FraudDao fraudDao = null!;

        private int walletId;
        private int receiver;

        [SetUp]
        public void Setup()
        {
            using var connection = DBConnection.GetConnection();

            Assert.That(connection.Database,
                Is.EqualTo("DigitalWalletDB_Test").IgnoreCase);

            UserDao userDao = new UserDao();
            WalletDao walletDao = new WalletDao();
            LedgerDao ledgerDao = new LedgerDao();

            transactionDao = new TransactionDao();
            fraudDao = new FraudDao();

            userService = new UserService(userDao, walletDao);

            LedgerService ledgerService =
                new LedgerService(ledgerDao);

            fraudService = new FraudService(
                fraudDao, transactionDao);

            walletService = new WalletService(
                walletDao, userDao, transactionDao,
                ledgerService, fraudService);

            merchantService = new MerchantService(
                new MerchantDao(), walletDao,
                transactionDao, ledgerService);

            reportService = new ReportService(
                new ReportDao(), ledgerDao, walletDao);

            walletId = CreateWallet();
            receiver = CreateWallet();

            walletService.TopUp(walletId, 60000m);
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

        private Merchant CreateMerchant()
        {
            return new Merchant
            {
                MerchantName = "Shop" +
                    Guid.NewGuid().ToString("N")[..12],
                Category = "Retail",
                PhoneNumber = "9" +
                    Random.Shared.Next(100000000, 999999999),
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };
        }

        // TC45 - Positive (R1)
        [Test, Category("Positive")]
        public void MonthlyStatement_ValidTransactions()
        {
            int id = walletService.TopUp(walletId, 500m);

            DateTime date = transactionDao
                .GetTransactionById(id)!.TransactionDate;

            var result = reportService.GetMonthlyWalletStatement(
                walletId, date.Year, date.Month);

            Assert.That(result.Any(e =>
                e.TransactionId == id &&
                e.EntryType == "Credit" &&
                e.Amount == 500m), Is.True);

            var daily = reportService.GetWalletStatement(
                walletId, date.Date, date.Date);

            Assert.That(daily.Any(e =>
                e.TransactionId == id), Is.True);
        }

        // TC46 - Negative (R1)
        [Test, Category("Negative")]
        public void MonthlyStatement_NoTransactions()
        {
            DateTime date = DateTime.UtcNow.AddYears(-2);

            var result = reportService.GetMonthlyWalletStatement(
                walletId, date.Year, date.Month);

            Assert.That(result, Is.Empty);
        }

        
        // TC47 - Positive (R2)
[Test, Category("Positive")]
public void DailyMerchantVolume_CorrectAmount()
{
    Merchant merchant = CreateMerchant();

    int merchantId =
        merchantService.RegisterMerchant(merchant);

    int id = merchantService.PayMerchant(
        walletId, merchantId, 100m);

    merchantService.PayMerchant(
        walletId, merchantId, 200m);

    DateTime date = transactionDao
        .GetTransactionById(id)!.TransactionDate;

    var result = reportService.GetDailyMerchantVolume(
        date.Date);

    string key = merchantId + " - " +
        merchant.MerchantName;

    Assert.That(result.ContainsKey(key), Is.True);

    Assert.That(result[key], Is.EqualTo(300m));
}

       
        // TC48 - Negative (R2)
[Test, Category("Negative")]
public void DailyMerchantVolume_NoPayments()
{
    Merchant merchant = CreateMerchant();

    int merchantId =
        merchantService.RegisterMerchant(merchant);

    var result = reportService.GetDailyMerchantVolume(
        DateTime.UtcNow.Date);

    string key = merchantId + " - " +
        merchant.MerchantName;

    Assert.That(result.ContainsKey(key), Is.False);
}

        // TC49 - Positive (R3)
        [Test, Category("Positive")]
        public void FraudPercentage_CorrectCalculation()
        {
            int id = walletService.TransferMoney(
                walletId, receiver, 50001m);

            Assert.That(fraudService.GetAllFraudAlerts()
                .Any(a => a.TransactionId == id), Is.True);

            int total =
                transactionDao.GetAllTransactions().Count;

            int flagged = fraudService.GetAllFraudAlerts()
                .Select(a => a.TransactionId)
                .Distinct()
                .Count();

            decimal expected = total == 0
                ? 0m
                : (decimal)flagged / total * 100m;

            decimal actual =
                reportService.GetFraudTransactionPercentage();

            Assert.That(actual,
                Is.EqualTo(expected).Within(0.01m));
        }

        // TC50 - Negative (R3)
        [Test, Category("Negative")]
        public void FraudPercentage_DuplicateAlertsNotCounted()
        {
            int id = walletService.TransferMoney(
                walletId, receiver, 50001m);

            var existing = fraudService.GetAllFraudAlerts()
                .Where(a => a.TransactionId == id)
                .ToList();

            Assert.That(existing, Is.Not.Empty);

            decimal before =
                reportService.GetFraudTransactionPercentage();

            FraudAlert alert = new FraudAlert
            {
                TransactionId = id,
                AlertReason = "Additional fraud rule",
                AlertStatus = existing[0].AlertStatus,
                CreatedAt = DateTime.UtcNow
            };

            using (SqlConnection connection =
                DBConnection.GetConnection())
            {
                if (connection.State != System.Data.ConnectionState.Open)
                    connection.Open();

                using SqlTransaction transaction =
                    connection.BeginTransaction();

                fraudDao.InsertFraudAlert(
                    alert, connection, transaction);

                transaction.Commit();
            }

            Assert.That(fraudService.GetAllFraudAlerts()
                .Count(a => a.TransactionId == id),
                Is.EqualTo(existing.Count + 1));

            decimal after =
                reportService.GetFraudTransactionPercentage();

            Assert.That(after,
                Is.EqualTo(before).Within(0.01m));
        }
    }
}