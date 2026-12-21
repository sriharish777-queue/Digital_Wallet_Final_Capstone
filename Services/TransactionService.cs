using Entity;
using Dao;
using Util;
using Exceptions;
using Microsoft.Data.SqlClient;

namespace Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionDao transactionDao;
        private readonly IWalletDao walletDao;
        private readonly ILedgerService ledgerService;

        public TransactionService(
            ITransactionDao transactionDao,
            IWalletDao walletDao,
            ILedgerService ledgerService)
        {
            this.transactionDao = transactionDao;
            this.walletDao = walletDao;
            this.ledgerService = ledgerService;
        }

        // 1. Get Transaction By ID
        public Transaction GetTransactionById(int transactionId)
        {
            Transaction? transaction =
                transactionDao.GetTransactionById(transactionId);

            if (transaction == null)
            {
                throw new TransactionNotFoundException(
                    $"Transaction {transactionId} not found.");
            }

            return transaction;
        }

        // 2. Get All Transactions
        public List<Transaction> GetAllTransactions()
        {
            return transactionDao.GetAllTransactions();
        }
        //3.Get Transactions By Wallet ID
        public List<Transaction> GetTransactionsByWalletId(int walletId)
{
    Wallet? wallet = walletDao.GetWalletById(walletId);

    if (wallet == null)
    {
        throw new WalletNotFoundException(
            "Wallet not found");
    }

    return transactionDao.GetAllTransactions()
        .Where(t => t.FromWalletId == walletId ||
                    t.ToWalletId == walletId)
        .ToList();
}

        // 4. Reverse Transaction
        public int ReverseTransaction(int transactionId)
        {
            Transaction original =
                GetTransactionById(transactionId);

            // Validate transaction status
            if (original.Status != "Completed")
            {
                throw new DigitalWalletException(
                    "Only completed transactions can be reversed.");
            }

            // Prevent reversal of a reversal
            if (original.TransactionType == "Reversal")
            {
                throw new DigitalWalletException(
                    "A reversal transaction cannot be reversed.");
            }

            // Retrieve original ledger entries
            List<LedgerEntry> originalEntries =
                ledgerService.GetLedgerEntries(transactionId);

            if (originalEntries.Count == 0)
            {
                throw new DigitalWalletException(
                    "Original ledger entries not found.");
            }

            // Validate ledger balance
            decimal totalDebit = originalEntries
                .Where(e => e.EntryType == "Debit")
                .Sum(e => e.Amount);

            decimal totalCredit = originalEntries
                .Where(e => e.EntryType == "Credit")
                .Sum(e => e.Amount);

            if (totalDebit != totalCredit || totalDebit <= 0)
            {
                throw new DigitalWalletException(
                    "Original ledger is not balanced.");
            }

            // Begin SQL transaction
            using SqlConnection connection =
                DBConnection.GetConnection();

            connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // Mark original transaction as Reversed
                bool originalUpdated =
                    transactionDao.UpdateTransactionStatus(
                        transactionId,
                        "Completed",
                        "Reversed",
                        connection,
                        transaction);

                if (!originalUpdated)
                {
                    throw new DigitalWalletException(
                        "Transaction cannot be reversed.");
                }

                // Create reversal transaction
                Transaction reversal = new Transaction
                {
                    FromWalletId = original.ToWalletId,
                    ToWalletId = original.FromWalletId,
                    MerchantId = original.MerchantId,
                    TransactionType = "Reversal",
                    Amount = original.Amount,
                    Fee = original.Fee,
                    Status = "Initiated",
                    TransactionDate = DateTime.UtcNow,
                    OriginalTransactionId = transactionId
                };

                int reversalId =
                    transactionDao.InsertTransaction(
                        reversal,
                        connection,
                        transaction);

                // Reverse original ledger entries
                foreach (LedgerEntry entry in originalEntries)
                {
                    // Reverse wallet balance
                    if (entry.AccountType == "Wallet")
                    {
                        if (!entry.WalletId.HasValue)
                        {
                            throw new DigitalWalletException(
                                "Wallet ID missing in ledger entry.");
                        }

                        int walletId = entry.WalletId.Value;

                        decimal balanceChange;

                        if (entry.EntryType == "Debit")
                        {
                            balanceChange = entry.Amount;
                        }
                        else
                        {
                            balanceChange = -entry.Amount;
                        }

                        bool updated =
                            walletDao.UpdateWalletBalance(
                                walletId,
                                balanceChange,
                                connection,
                                transaction);

                        if (!updated)
                        {
                            throw new DigitalWalletException(
                                $"Reversal failed for wallet {walletId}. " +
                                "Check wallet status or balance.");
                        }
                    }

                    // Original Debit becomes Credit
                    if (entry.EntryType == "Debit")
                    {
                        ledgerService.AddCreditEntry(
                            reversalId,
                            entry.AccountType,
                            entry.WalletId,
                            entry.MerchantId,
                            entry.Amount,
                            connection,
                            transaction);
                    }

                    // Original Credit becomes Debit
                    else
                    {
                        ledgerService.AddDebitEntry(
                            reversalId,
                            entry.AccountType,
                            entry.WalletId,
                            entry.MerchantId,
                            entry.Amount,
                            connection,
                            transaction);
                    }
                }

                // Complete reversal transaction
                bool reversalUpdated =
                    transactionDao.UpdateTransactionStatus(
                        reversalId,
                        "Initiated",
                        "Completed",
                        connection,
                        transaction);

                if (!reversalUpdated)
                {
                    throw new DigitalWalletException(
                        "Reversal status update failed.");
                }

                transaction.Commit();

                return reversalId;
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