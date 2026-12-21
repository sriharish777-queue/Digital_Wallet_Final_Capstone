namespace Entity{
    public class Wallet
    {
        private int _walletid;
        private int _userId;
        private decimal _balance;
        private string _status;
        private DateTime _createdAt;
        public Wallet()
        {
            _balance=0.0m;
            _status="Active";
            _createdAt=DateTime.UtcNow;
        }
        public Wallet(int walletid, int userId, decimal balance, string status, DateTime createdAt)
        {
            _walletid = walletid;
            _userId = userId;
            _balance = balance;
            _status = status;
            _createdAt = createdAt;
        }
        public int WalletId
        {
            set
            {
                _walletid=value;
            }
            get
            {
                return _walletid;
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
        public decimal Balance
        {
            set
            {
                _balance=value;
            }
            get
            {
                return _balance;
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