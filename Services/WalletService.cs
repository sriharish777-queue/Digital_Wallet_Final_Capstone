using Entity;
using Dao;
using Util;
using Exceptions;
using Microsoft.Data.SqlClient;

namespace Services
{
    public class WalletService : IWalletService
    {
        private readonly IWalletDao walletDao;
        private readonly IUserDao userDao;
        private readonly ITransactionDao transactionDao;
        private readonly ILedgerService ledgerService;
        private readonly IFraudService fraudService;

        public WalletService(
            IWalletDao walletDao,
            IUserDao userDao,
            ITransactionDao transactionDao,
            ILedgerService ledgerService,
            IFraudService fraudService)
        {
            this.walletDao = walletDao;
            this.userDao = userDao;
            this.transactionDao = transactionDao;
            this.ledgerService = ledgerService;
            this.fraudService = fraudService;
        }

        // 1. Get Wallet By User ID
        public Wallet GetWalletByUserId(int userId)
        {
            Wallet? wallet =
                walletDao.GetWalletByUserId(userId);

            if (wallet == null)
            {
                throw new WalletNotFoundException(
                    $"Wallet not found for user {userId}.");
            }

            return wallet;
        }

        // 2. Get Wallet Balance
        public decimal GetWalletBalance(int walletId)
        {
            Wallet wallet = GetWallet(walletId);

            return wallet.Balance;
        }

        // 3. Top Up
        public int TopUp(int walletId, decimal amount)
        {
            ValidateAmount(amount);

            Wallet wallet = GetWallet(walletId);

            ValidateWalletStatus(wallet);

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                bool updated = walletDao.UpdateWalletBalance(
                    walletId, amount, connection, transaction);

                if (!updated)
                {
                    throw new DigitalWalletException(
                        "Wallet top-up failed.");
                }

                Transaction topUp = new Transaction
                {
                    FromWalletId = null,
                    ToWalletId = walletId,
                    MerchantId = null,
                    TransactionType = "TopUp",
                    Amount = amount,
                    Fee = 0,
                    Status = "Initiated",
                    TransactionDate = DateTime.UtcNow,
                    OriginalTransactionId = null
                };

                int transactionId =
                    transactionDao.InsertTransaction(
                        topUp, connection, transaction);

                ledgerService.AddDebitEntry(
                    transactionId,
                    "ExternalFunding",
                    null,
                    null,
                    amount,
                    connection,
                    transaction);

                ledgerService.AddCreditEntry(
                    transactionId,
                    "Wallet",
                    walletId,
                    null,
                    amount,
                    connection,
                    transaction);

                MarkTransactionCompleted(
                    transactionId, connection, transaction);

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

        // 4. Withdraw
        public int Withdraw(int walletId, decimal amount)
        {
            ValidateAmount(amount);

            Wallet wallet = GetWallet(walletId);

            ValidateWalletStatus(wallet);

            if (wallet.Balance < amount)
            {
                throw new InsufficientBalanceException(
                    "Insufficient wallet balance.");
            }

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                bool updated = walletDao.UpdateWalletBalance(
                    walletId, -amount, connection, transaction);

                if (!updated)
                {
                    throw new DigitalWalletException(
                        "Withdrawal failed. Check wallet status or balance.");
                }

                Transaction withdrawal = new Transaction
                {
                    FromWalletId = walletId,
                    ToWalletId = null,
                    MerchantId = null,
                    TransactionType = "Withdraw",
                    Amount = amount,
                    Fee = 0,
                    Status = "Initiated",
                    TransactionDate = DateTime.UtcNow,
                    OriginalTransactionId = null
                };

                int transactionId =
                    transactionDao.InsertTransaction(
                        withdrawal, connection, transaction);

                ledgerService.AddDebitEntry(
                    transactionId,
                    "Wallet",
                    walletId,
                    null,
                    amount,
                    connection,
                    transaction);

                ledgerService.AddCreditEntry(
                    transactionId,
                    "ExternalFunding",
                    null,
                    null,
                    amount,
                    connection,
                    transaction);

                MarkTransactionCompleted(
                    transactionId, connection, transaction);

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

        // 5. Wallet-to-Wallet Transfer
        public int TransferMoney(
            int fromWalletId,
            int toWalletId,
            decimal amount)
        {
            ValidateAmount(amount);

            if (fromWalletId == toWalletId)
            {
                throw new DigitalWalletException(
                    "Cannot transfer money to the same wallet.");
            }

            Wallet sender = GetWallet(fromWalletId);

            Wallet receiver = GetWallet(toWalletId);

            ValidateWalletStatus(sender);

            ValidateWalletStatus(receiver);

            // Retrieve sender details for KYC validation
            User? senderUser =
                userDao.GetUserById(sender.UserId);

            if (senderUser == null)
            {
                throw new UserNotFoundException(
                    "Sender user not found.");
            }

            // Check KYC transfer limit
            decimal kycLimit =
                GetKycLimit(senderUser.KycLevel);

            if (amount > kycLimit)
            {
                throw new KycLimitExceededException(
                    $"Transfer exceeds KYC limit of Rs.{kycLimit}.");
            }

            // Calculate 1% transfer fee
            decimal fee = Math.Round(
                amount * 0.01m,
                2,
                MidpointRounding.AwayFromZero);

            decimal totalDebit = amount + fee;

            // Check sender balance
            if (sender.Balance < totalDebit)
            {
                throw new InsufficientBalanceException(
                    "Insufficient balance including transfer fee.");
            }

            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // Deduct sender balance
                bool senderUpdated =
                    walletDao.UpdateWalletBalance(
                        fromWalletId,
                        -totalDebit,
                        connection,
                        transaction);

                if (!senderUpdated)
                {
                    throw new DigitalWalletException(
                        "Sender debit failed. Check wallet status or balance.");
                }

                // Increase receiver balance
                bool receiverUpdated =
                    walletDao.UpdateWalletBalance(
                        toWalletId,
                        amount,
                        connection,
                        transaction);

                if (!receiverUpdated)
                {
                    throw new DigitalWalletException(
                        "Receiver credit failed.");
                }

                // Create transaction object
                Transaction transfer = new Transaction
                {
                    FromWalletId = fromWalletId,
                    ToWalletId = toWalletId,
                    MerchantId = null,
                    TransactionType = "Transfer",
                    Amount = amount,
                    Fee = fee,
                    Status = "Initiated",
                    TransactionDate = DateTime.UtcNow,
                    OriginalTransactionId = null
                };

                // Insert transaction
                int transactionId =
                    transactionDao.InsertTransaction(
                        transfer, connection, transaction);

                transfer.TransactionId = transactionId;

                // Sender debit ledger entry
                ledgerService.AddDebitEntry(
                    transactionId,
                    "Wallet",
                    fromWalletId,
                    null,
                    totalDebit,
                    connection,
                    transaction);

                // Receiver credit ledger entry
                ledgerService.AddCreditEntry(
                    transactionId,
                    "Wallet",
                    toWalletId,
                    null,
                    amount,
                    connection,
                    transaction);

                // Platform fee ledger entry
                if (fee > 0)
                {
                    ledgerService.AddCreditEntry(
                        transactionId,
                        "PlatformFee",
                        null,
                        null,
                        fee,
                        connection,
                        transaction);
                }

                // Update database transaction status
                MarkTransactionCompleted(
                    transactionId, connection, transaction);

                // Update entity object status
                transfer.Status = "Completed";

                // Evaluate fraud rules
                fraudService.EvaluateFraud(
                    transfer, connection, transaction);

                // Save all database changes
                transaction.Commit();

                return transactionId;
            }
            catch (Exception ex)
{
    if (transaction.Connection != null)
    {
        transaction.Rollback();

        try
        {
            SaveFailedTransfer(
                fromWalletId,
                toWalletId,
                amount,
                fee);
        }
        catch (Exception loggingError)
        {
            ex.Data["FailureLoggingError"] =
                loggingError.Message;
        }
    }

    throw;
}
        }
        private void SaveFailedTransfer(
    int fromWalletId,
    int toWalletId,
    decimal amount,
    decimal fee)
{
    using SqlConnection connection =
        DBConnection.GetConnection();

    connection.Open();

    using SqlTransaction transaction =
        connection.BeginTransaction();

    Transaction failedTransfer = new Transaction
    {
        FromWalletId = fromWalletId,
        ToWalletId = toWalletId,
        MerchantId = null,
        TransactionType = "Transfer",
        Amount = amount,
        Fee = fee,
        Status = "Failed",
        TransactionDate = DateTime.UtcNow,
        OriginalTransactionId = null
    };

    transactionDao.InsertTransaction(
        failedTransfer, connection, transaction);

    transaction.Commit();
}

        // Private Helper Method 1
        private Wallet GetWallet(int walletId)
        {
            Wallet? wallet =
                walletDao.GetWalletById(walletId);

            if (wallet == null)
            {
                throw new WalletNotFoundException(
                    $"Wallet {walletId} not found.");
            }

            return wallet;
        }

        // Private Helper Method 2
        private void ValidateAmount(decimal amount)
        {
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
        }

        // Private Helper Method 3
        private void ValidateWalletStatus(Wallet wallet)
        {
            if (wallet.Status != "Active")
            {
                throw new WalletInactiveException(
                    $"Wallet {wallet.WalletId} is not active.");
            }
        }

        // Private Helper Method 4
        private decimal GetKycLimit(string kycLevel)
        {
            return kycLevel switch
            {
                "Basic" => 10000m,
                "Standard" => 50000m,
                "Premium" => 100000m,

                _ => throw new DigitalWalletException(
                    "Invalid KYC level.")
            };
        }

        // Private Helper Method 5
        private void MarkTransactionCompleted(
            int transactionId,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            bool updated =
                transactionDao.UpdateTransactionStatus(
                    transactionId,
                    "Initiated",
                    "Completed",
                    connection,
                    transaction);

            if (!updated)
            {
                throw new DigitalWalletException(
                    "Transaction status update failed.");
            }
        }
    }
}