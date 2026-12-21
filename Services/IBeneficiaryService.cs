using Entity;

namespace Services
{
    public interface IBeneficiaryService
    {
        int AddBeneficiary(int userId, int beneficiaryUserId);

        List<Beneficiary> GetBeneficiaries(int userId);

        bool RemoveBeneficiary(int userId, int beneficiaryUserId);
    }
}