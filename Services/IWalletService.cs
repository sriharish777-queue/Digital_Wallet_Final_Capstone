using Entity;

namespace Services
{
    public interface IWalletService
    {
        Wallet GetWalletByUserId(int userId);

        decimal GetWalletBalance(int walletId);

        int TopUp(int walletId, decimal amount);

        int Withdraw(int walletId, decimal amount);

        int TransferMoney(
            int fromWalletId,
            int toWalletId,
            decimal amount);
    }
}