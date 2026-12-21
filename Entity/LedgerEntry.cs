namespace Entity
{
    public class LedgerEntry
    {
        private int _ledgerEntryId;
        private int _transactionId;
        private string _accountType;
        private int? _walletId;
        private int? _merchantId;
        private string _entryType;
        private decimal _amount;
        private DateTime _entryDate;

        // Default constructor
        public LedgerEntry()
        {
            _accountType = string.Empty;
            _entryType = string.Empty;
            _amount = 0;
            _entryDate = DateTime.UtcNow;
        }

        // Parameterized constructor
        public LedgerEntry(int ledgerEntryId,
                           int transactionId,
                           string accountType,
                           int? walletId,
                           int? merchantId,
                           string entryType,
                           decimal amount,
                           DateTime entryDate)
        {
            _ledgerEntryId = ledgerEntryId;
            _transactionId = transactionId;
            _accountType = accountType;
            _walletId = walletId;
            _merchantId = merchantId;
            _entryType = entryType;
            _amount = amount;
            _entryDate = entryDate;
        }

        public int LedgerEntryId
        {
            set
            {
                _ledgerEntryId = value;
            }
            get
            {
                return _ledgerEntryId;
            }
        }

        public int TransactionId
        {
            set
            {
                _transactionId = value;
            }
            get
            {
                return _transactionId;
            }
        }

        public string AccountType
        {
            set
            {
                _accountType = value;
            }
            get
            {
                return _accountType;
            }
        }

        public int? WalletId
        {
            set
            {
                _walletId = value;
            }
            get
            {
                return _walletId;
            }
        }

        public int? MerchantId
        {
            set
            {
                _merchantId = value;
            }
            get
            {
                return _merchantId;
            }
        }

        public string EntryType
        {
            set
            {
                _entryType = value;
            }
            get
            {
                return _entryType;
            }
        }

        public decimal Amount
        {
            set
            {
                _amount = value;
            }
            get
            {
                return _amount;
            }
        }

        public DateTime EntryDate
        {
            set
            {
                _entryDate = value;
            }
            get
            {
                return _entryDate;
            }
        }
    }
}