using Entity;

namespace Dao
{
    public interface IBeneficiaryDao
    {
        int AddBeneficiary(Beneficiary beneficiary);

        List<Beneficiary> GetBeneficiaries(int userId);

        bool RemoveBeneficiary(int userId, int beneficiaryUserId);
    }
}