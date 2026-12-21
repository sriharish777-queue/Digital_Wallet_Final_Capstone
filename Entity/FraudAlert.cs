namespace Entity
{
    public class FraudAlert
    {
        private int _fraudAlertId;
        private int _transactionId;
        private string _alertReason;
        private string _alertStatus;
        private DateTime _createdAt;
        public FraudAlert()
        {
            _alertReason=string.Empty;
            _alertStatus="Pending";
            _createdAt=DateTime.UtcNow;
        }
        public FraudAlert(int fraudAlertId, int transactionId, string alertReason, string alertStatus, DateTime createdAt)
        {
            _fraudAlertId = fraudAlertId;
            _transactionId = transactionId;
            _alertReason = alertReason;
            _alertStatus = alertStatus;
            _createdAt = createdAt;
        }
        public int FraudAlertId
        {
            set
            {
                _fraudAlertId=value;
            }
            get
            {
                return _fraudAlertId;
            }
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
        public string AlertReason
        {
            set
            {
                _alertReason=value;
            }
            get
            {
                return _alertReason;
            }
        }
        public string AlertStatus
        {
            set
            {
                _alertStatus=value;
            }
            get
            {
                return _alertStatus;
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