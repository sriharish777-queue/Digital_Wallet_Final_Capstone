using Entity;
using Dao;
using Exceptions;
using Microsoft.Data.SqlClient;

namespace Services
{
    public class LedgerService : ILedgerService
    {
        private readonly ILedgerDao ledgerDao;

        public LedgerService(ILedgerDao ledgerDao)
        {
            this.ledgerDao = ledgerDao;
        }

        public void AddDebitEntry(
            int transactionId,
            string accountType,
            int? walletId,
            int? merchantId,
            decimal amount,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            AddEntry(
                transactionId,
                accountType,
                walletId,
                merchantId,
                "Debit",
                amount,
                connection,
                transaction);
        }

        public void AddCreditEntry(
            int transactionId,
            string accountType,
            int? walletId,
            int? merchantId,
            decimal amount,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            AddEntry(
                transactionId,
                accountType,
                walletId,
                merchantId,
                "Credit",
                amount,
                connection,
                transaction);
        }

        private void AddEntry(
            int transactionId,
            string accountType,
            int? walletId,
            int? merchantId,
            string entryType,
            decimal amount,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (amount <= 0)
            {
                throw new InvalidAmountException(
                    "Ledger amount must be greater than zero.");
            }

            LedgerEntry entry = new LedgerEntry
            {
                TransactionId = transactionId,
                AccountType = accountType,
                WalletId = walletId,
                MerchantId = merchantId,
                EntryType = entryType,
                Amount = amount,
                EntryDate = DateTime.UtcNow
            };

            ledgerDao.InsertLedgerEntry(
                entry, connection, transaction);
        }

        public List<LedgerEntry> GetLedgerEntries(
            int? transactionId = null)
        {
            return ledgerDao.GetLedgerEntries(transactionId);
        }

        public bool IsLedgerBalanced(
            int? transactionId = null)
        {
            List<LedgerEntry> entries =
                ledgerDao.GetLedgerEntries(transactionId);

            if (entries.Count == 0)
            {
                return false;
            }

            decimal totalDebit = entries
                .Where(e => e.EntryType == "Debit")
                .Sum(e => e.Amount);

            decimal totalCredit = entries
                .Where(e => e.EntryType == "Credit")
                .Sum(e => e.Amount);

            return totalDebit == totalCredit;
        }
    }
}