using Entity;
using Dao;
using Util;
using Exceptions;
using Microsoft.Data.SqlClient;

namespace Services
{
    public class MerchantService : IMerchantService
    {
        private readonly IMerchantDao merchantDao;
        private readonly IWalletDao walletDao;
        private readonly ITransactionDao transactionDao;
        private readonly ILedgerService ledgerService;

        public MerchantService(
            IMerchantDao merchantDao,
            IWalletDao walletDao,
            ITransactionDao transactionDao,
            ILedgerService ledgerService)
        {
            this.merchantDao = merchantDao;
            this.walletDao = walletDao;
            this.transactionDao = transactionDao;
            this.ledgerService = ledgerService;
        }

        // 1. Register Merchant
        public int RegisterMerchant(Merchant merchant)
        {
            if (merchant == null)
            {
                throw new ArgumentNullException(nameof(merchant));
            }

            if (string.IsNullOrWhiteSpace(merchant.MerchantName))
            {
                throw new ArgumentException(
                    "Merchant name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(merchant.Category))
            {
                throw new ArgumentException(
                    "Merchant category cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(merchant.PhoneNumber))
            {
                throw new ArgumentException(
                    "Phone number cannot be empty.");
            }

            merchant.Status = "Active";

            return merchantDao.InsertMerchant(merchant);
        }

        // 2. Get All Merchants
        public List<Merchant> GetAllMerchants()
        {
            return merchantDao.GetAllMerchants();
        }

        // 3. Pay Merchant
        public int PayMerchant(
            int walletId,
            int merchantId,
            decimal amount)
        {
            // Validate amount
            if (amount <= 0)
            {
                throw new InvalidAmountException(
                    "Amount must be greater than zero.");
            }

            if (decimal.Round(amount, 2) != amount)
            {
                throw new InvalidAmountException(
                    "Amount cannot exceed two decimal places.");
            }

            // Retrieve wallet
            Wallet? wallet = walletDao.GetWalletById(walletId);

            if (wallet == null)
            {
                throw new WalletNotFoundException(
                    $"Wallet {walletId} not found.");
            }

            if (wallet.Status != "Active")
            {
                throw new WalletInactiveException(
                    "Wallet is not active.");
            }

            // Retrieve merchant
            Merchant? merchant =
                merchantDao.GetMerchantById(merchantId);

            if (merchant == null)
            {
                throw new MerchantNotFoundException(
                    $"Merchant {merchantId} not found.");
            }

            if (merchant.Status != "Active")
            {
                throw new DigitalWalletException(
                    "Merchant is not active.");
            }

            // Check wallet balance
            if (wallet.Balance < amount)
            {
                throw new InsufficientBalanceException(
                    "Insufficient wallet balance.");
            }

            // Begin SQL transaction
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // Create financial transaction object
                Transaction payment = new Transaction
                {
                    FromWalletId = walletId,
                    ToWalletId = null,
                    MerchantId = merchantId,
                    TransactionType = "MerchantPayment",
                    Amount = amount,
                    Fee = 0,
                    Status = "Initiated",
                    TransactionDate = DateTime.UtcNow,
                    OriginalTransactionId = null
                };

                // Insert initiated transaction
                int transactionId =
                    transactionDao.InsertTransaction(
                        payment, connection, transaction);

                // Deduct amount from wallet
                bool updated =
                    walletDao.UpdateWalletBalance(
                        walletId,
                        -amount,
                        connection,
                        transaction);

                if (!updated)
                {
                    throw new DigitalWalletException(
                        "Payment failed. Check wallet status or balance.");
                }

                // Wallet debit entry
                ledgerService.AddDebitEntry(
                    transactionId,
                    "Wallet",
                    walletId,
                    null,
                    amount,
                    connection,
                    transaction);

                // Merchant credit entry
                ledgerService.AddCreditEntry(
                    transactionId,
                    "Merchant",
                    null,
                    merchantId,
                    amount,
                    connection,
                    transaction);

                // Mark transaction as Completed
                bool statusUpdated =
                    transactionDao.UpdateTransactionStatus(
                        transactionId,
                        "Initiated",
                        "Completed",
                        connection,
                        transaction);

                if (!statusUpdated)
                {
                    throw new DigitalWalletException(
                        "Transaction status update failed.");
                }

                // Commit all changes
                transaction.Commit();

                return transactionId;
            }
            catch
            {
                if (transaction.Connection != null)
                {
                    transaction.Rollback();
                }

                throw;
            }
        }
    }
}