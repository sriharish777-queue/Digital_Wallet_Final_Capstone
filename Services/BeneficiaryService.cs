using Entity;
using Dao;
using Exceptions;
using Microsoft.Data.SqlClient;

namespace Services
{
    public class BeneficiaryService : IBeneficiaryService
    {
        private readonly IBeneficiaryDao beneficiaryDao;
        private readonly IUserDao userDao;

        public BeneficiaryService(
            IBeneficiaryDao beneficiaryDao,
            IUserDao userDao)
        {
            this.beneficiaryDao = beneficiaryDao;
            this.userDao = userDao;
        }

        // 1. Add Beneficiary
        public int AddBeneficiary(
            int userId, int beneficiaryUserId)
        {
            ValidateUser(userId);

            ValidateUser(beneficiaryUserId);

            if (userId == beneficiaryUserId)
            {
                throw new DigitalWalletException(
                    "You cannot add yourself as a beneficiary.");
            }

            List<Beneficiary> beneficiaries =
                beneficiaryDao.GetBeneficiaries(userId);

            bool alreadyExists = beneficiaries.Any(
                b => b.BeneficiaryUserId == beneficiaryUserId);

            if (alreadyExists)
            {
                throw new DigitalWalletException(
                    "Beneficiary already exists.");
            }

            Beneficiary beneficiary = new Beneficiary
            {
                UserId = userId,
                BeneficiaryUserId = beneficiaryUserId,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                return beneficiaryDao.AddBeneficiary(beneficiary);
            }
            catch (SqlException ex)
                when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new DigitalWalletException(
                    "Beneficiary already exists.");
            }
        }

        // 2. Get Beneficiaries
        public List<Beneficiary> GetBeneficiaries(int userId)
        {
            ValidateUser(userId);

            return beneficiaryDao.GetBeneficiaries(userId);
        }

        // 3. Remove Beneficiary
        public bool RemoveBeneficiary(
            int userId, int beneficiaryUserId)
        {
            ValidateUser(userId);

            ValidateUser(beneficiaryUserId);

            bool removed = beneficiaryDao.RemoveBeneficiary(
                userId, beneficiaryUserId);

            if (!removed)
            {
                throw new DigitalWalletException(
                    "Beneficiary not found.");
            }

            return true;
        }

        // Private Helper Method
        private void ValidateUser(int userId)
        {
            User? user = userDao.GetUserById(userId);

            if (user == null)
            {
                throw new UserNotFoundException(
                    $"User {userId} not found.");
            }
        }
    }
}