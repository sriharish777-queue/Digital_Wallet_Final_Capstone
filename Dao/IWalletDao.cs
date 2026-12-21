using Entity;
using Microsoft.Data.SqlClient;

namespace Dao
{
    public interface IWalletDao
    {
        int CreateWallet(Wallet wallet,
                         SqlConnection connection,
                         SqlTransaction transaction);

        Wallet? GetWalletByUserId(int userId);

        Wallet? GetWalletById(int walletId);

        bool UpdateWalletBalance(int walletId,
                                 decimal amount,
                                 SqlConnection connection,
                                 SqlTransaction transaction);
    }
}