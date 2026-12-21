namespace Entity
{
    public class Merchant
    {
        private int _merchantId;
        private string _merchantName;
        private string _category;
        private string _phoneNumber;
        private string _status;
        private DateTime _createdAt;
        public Merchant()
        {
            _merchantName=string.Empty;
            _category=string.Empty;
            _phoneNumber=string.Empty;
            _status="Active";
            _createdAt=DateTime.UtcNow;
        }
        public Merchant(int merchantId, string merchantName, string category, string phoneNumber, string status, DateTime createdAt)
        {
            _merchantId = merchantId;
            _merchantName = merchantName;
            _category = category;
            _phoneNumber = phoneNumber;
            _status = status;
            _createdAt = createdAt;
        }
        public int MerchantId
        {
            set
            {
                _merchantId=value;
            }
            get
            {
                return _merchantId;
            }
        }
        public string MerchantName
        {
            set
            {
                _merchantName=value;
            }
            get
            {
                return _merchantName;
            }
        }
        public string Category
        {
            set
            {
                _category=value;
            }
            get
            {
                return _category;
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
        public string Status
        {
            set
            {
                _status=value;
            }
            get
            {
                return _status;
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