using Entity;

namespace Services
{
    public interface IMerchantService
    {
        int RegisterMerchant(Merchant merchant);

        List<Merchant> GetAllMerchants();

        int PayMerchant(
            int walletId,
            int merchantId,
            decimal amount);
    }
}