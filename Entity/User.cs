namespace Entity
{
    public class User
    {
        private int _userId;
        private string _userName;
        private string _email;
        private string _phoneNumber;
        private string _kycLevel;
        private DateTime _createdAt;
        public User()
        {
            _userName=string.Empty;
            _email=string.Empty;
            _phoneNumber=string.Empty;
            _kycLevel="Basic";
            _createdAt=DateTime.UtcNow;
        }
        public User(int userId, string userName, string email, string phoneNumber, string kycLevel, DateTime createdAt)
        {
            _userId = userId;
            _userName = userName;
            _email = email;
            _phoneNumber = phoneNumber;
            _kycLevel = kycLevel;
            _createdAt = createdAt;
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
        public string UserName
        {
            set
            {
                _userName=value;
            }
            get
            {
                return _userName;
            }
        }
        public string Email
        {
            set
            {
                _email=value;
            }
            get
            {
                return _email;
            }
        }
        public string PhoneNumber
        {
            set
            {
                _phoneNumber=value;
            }
            get
            {
                return _phoneNumber;
            }
        }
        public string KycLevel
        {
            set
            {
                _kycLevel=value;
            }
            get
            {
                return _kycLevel;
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