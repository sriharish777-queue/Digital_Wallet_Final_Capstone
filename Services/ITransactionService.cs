using Entity;

namespace Services
{
    public interface ITransactionService
    {
        Transaction GetTransactionById(int transactionId);

        List<Transaction> GetAllTransactions();

        int ReverseTransaction(int transactionId);

        List<Transaction> GetTransactionsByWalletId(int walletId);
    }
}