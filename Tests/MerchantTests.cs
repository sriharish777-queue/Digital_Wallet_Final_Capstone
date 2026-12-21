using System;
using System.Linq;
using NUnit.Framework;
using Entity;
using Dao;
using Services;
using Exceptions;
using Util;

namespace DigitalWallet.Tests
{
    [TestFixture, NonParallelizable]
    public class MerchantTests
    {
        private MerchantService merchantService = null!;
        private WalletService walletService = null!;
        private LedgerService ledgerService = null!;

        private int walletId;

        [SetUp]
        public void Setup()
        {
            using var connection = DBConnection.GetConnection();

            Assert.That(connection.Database,
                Is.EqualTo("DigitalWalletDB_Test").IgnoreCase);

            UserDao userDao = new UserDao();
            WalletDao walletDao = new WalletDao();
            TransactionDao transactionDao = new TransactionDao();

            UserService userService =
                new UserService(userDao, walletDao);

            ledgerService = new LedgerService(new LedgerDao());

            FraudService fraudService = new FraudService(
                new FraudDao(), transactionDao);

            walletService = new WalletService(
                walletDao, userDao, transactionDao,
                ledgerService, fraudService);

            merchantService = new MerchantService(
                new MerchantDao(), walletDao,
                transactionDao, ledgerService);

            string token = Guid.NewGuid().ToString("N")[..12];

            int userId = userService.RegisterUser(new User
            {
                UserName = "Test" + token,
                Email = token + "@gmail.com",
                PhoneNumber = "9" +
                    Random.Shared.Next(100000000, 999999999),
                KycLevel = "Basic",
                CreatedAt = DateTime.UtcNow
            });

            walletId =
                walletService.GetWalletByUserId(userId).WalletId;

            walletService.TopUp(walletId, 1000m);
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

        // TC21 - Positive
        [Test, Category("Positive")]
        public void RegisterMerchant_ValidDetails()
        {
            int id = merchantService.RegisterMerchant(
                CreateMerchant());

            Assert.That(id, Is.GreaterThan(0));

            Assert.That(merchantService.GetAllMerchants()
                .Any(m => m.MerchantId == id), Is.True);
        }

        // TC22 - Negative
        [Test, Category("Negative")]
        public void RegisterMerchant_EmptyName()
        {
            Merchant merchant = CreateMerchant();
            merchant.MerchantName = "";

            Assert.Throws<ArgumentException>(() =>
                merchantService.RegisterMerchant(merchant));
        }

        // TC23 - Positive
        [Test, Category("Positive")]
        public void PayMerchant_ValidPayment()
        {
            int merchantId =
                merchantService.RegisterMerchant(CreateMerchant());

            int transactionId = merchantService.PayMerchant(
                walletId, merchantId, 250m);

            Assert.That(walletService.GetWalletBalance(walletId),
                Is.EqualTo(750m));

            Assert.That(
                ledgerService.IsLedgerBalanced(transactionId),
                Is.True);

            Assert.That(
                ledgerService.GetLedgerEntries(transactionId)
                    .Any(e => e.MerchantId == merchantId &&
                        e.EntryType == "Credit" &&
                        e.Amount == 250m),
                Is.True);
        }

        // TC24 - Negative
        [Test, Category("Negative")]
        public void PayMerchant_InvalidMerchant()
        {
            Assert.Throws<MerchantNotFoundException>(() =>
                merchantService.PayMerchant(
                    walletId, int.MaxValue, 250m));

            Assert.That(walletService.GetWalletBalance(walletId),
                Is.EqualTo(1000m));
        }
    }
}