using Entity;

namespace Dao
{
    public interface IMerchantDao
    {
        int InsertMerchant(Merchant merchant);

        Merchant? GetMerchantById(int merchantId);

        List<Merchant> GetAllMerchants();
    }
}