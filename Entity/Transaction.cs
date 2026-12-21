namespace Entity
{
    public class Transaction
    {
        private int _transactionId;
        private int? _fromWalletId;
        private int? _toWalletId;
        private int? _merchantId;
        private string _transactionType;
        private decimal _amount;
        private decimal _fee;
        private string _status;
        private DateTime _transactionDate;
        private int? _originalTransactionId;

        public Transaction()
        {
            _transactionType=string.Empty;
            _amount=0.0m;
            _fee=0.0m;
            _status="Pending";
            _transactionDate=DateTime.UtcNow;
        }
        public Transaction(int transactionId, int? fromWalletId, int? toWalletId, int? merchantId, string transactionType, decimal amount, decimal fee, string status, DateTime transactionDate, int? originalTransactionId)
        {
            _transactionId = transactionId;
            _fromWalletId = fromWalletId;
            _toWalletId = toWalletId;
            _merchantId = merchantId;
            _transactionType = transactionType;
            _amount = amount;
            _fee = fee;
            _status = status;
            _transactionDate = transactionDate;
            _originalTransactionId = originalTransactionId;
        }
        public int TransactionId
        {
            set
            {
                _transactionId=value;
            }
            get
            {
                return _transactionId;
            }
        }
        public int? FromWalletId
        {
            set
            {
                _fromWalletId=value;
            }
            get
            {
                return _fromWalletId;
            }
        }
        public int? ToWalletId
        {
            set
            {
                _toWalletId=value;
            }
            get
            {
                return _toWalletId;
            }
        }
        public int? MerchantId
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
        public string TransactionType
        {
            set
            {
                _transactionType=value;
            }
            get
            {
                return _transactionType;
            }
        }
        public decimal Amount
        {
            set
            {
                _amount=value;
            }
            get
            {
                return _amount;
            }
        }
        public decimal Fee
        {
            set
            {
                _fee=value;
            }
            get
            {
                return _fee;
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
        public DateTime TransactionDate
        {
            set
            {
                _transactionDate=value;
            }
            get
            {
                return _transactionDate;
            }
        }
        public int? OriginalTransactionId
        {
            set
            {
                _originalTransactionId=value;
            }
            get
            {
                return _originalTransactionId;
            }
        }
    }
}