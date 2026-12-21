namespace Entity
{
    public class Beneficiary
    {
        private int _beneficiaryId;
        private int _userId;
        private int _beneficiaryUserId;
        private DateTime _createdAt;
        public Beneficiary()
        {
            _createdAt=DateTime.UtcNow;
        }
        public Beneficiary(int beneficiaryId, int userId, int beneficiaryUserId, DateTime createdAt)
        {
            _beneficiaryId = beneficiaryId;
            _userId = userId;
            _beneficiaryUserId = beneficiaryUserId;
            _createdAt = createdAt;
        }
        public int BeneficiaryId
        {
            set
            {
                _beneficiaryId=value;
            }
            get
            {
                return _beneficiaryId;
            }
        }
        public int UserId
        {
            set
            {
                _userId=value;
            }
            get
            {
                return _userId;
            }
        }
        public int BeneficiaryUserId
        {
            set
            {
                _beneficiaryUserId=value;
            }
            get
            {
                return _beneficiaryUserId;
            }
        }
        public DateTime CreatedAt
        {
            set
            {
                _createdAt=value;
            }
            get
            {
                return _createdAt;
            }
        }
    }
}