using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using Entity;
using Services;

namespace Main
{
    public class MainModule
    {
        private readonly IUserService userService;
        private readonly IWalletService walletService;
        private readonly IMerchantService merchantService;
        private readonly IBeneficiaryService beneficiaryService;
        private readonly ITransactionService transactionService;
        private readonly ILedgerService ledgerService;
        private readonly IFraudService fraudService;
        private readonly IReportService reportService;

        public MainModule(
            IUserService userService,
            IWalletService walletService,
            IMerchantService merchantService,
            IBeneficiaryService beneficiaryService,
            ITransactionService transactionService,
            ILedgerService ledgerService,
            IFraudService fraudService,
            IReportService reportService)
        {
            this.userService = userService;
            this.walletService = walletService;
            this.merchantService = merchantService;
            this.beneficiaryService = beneficiaryService;
            this.transactionService = transactionService;
            this.ledgerService = ledgerService;
            this.fraudService = fraudService;
            this.reportService = reportService;
        }

        // =====================================
        // MAIN MENU
        // =====================================

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n===== DIGITAL WALLET =====");
                Console.WriteLine("1. User Operations");
                Console.WriteLine("2. Wallet Operations");
                Console.WriteLine("3. Merchant Operations");
                Console.WriteLine("4. Beneficiary Operations");
                Console.WriteLine("5. Transaction Operations");
                Console.WriteLine("6. Ledger Operations");
                Console.WriteLine("7. Fraud Operations");
                Console.WriteLine("8. Reports");
                Console.WriteLine("0. Exit");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            UserOperations();
                            break;

                        case 2:
                            WalletOperations();
                            break;

                        case 3:
                            MerchantOperations();
                            break;

                        case 4:
                            BeneficiaryOperations();
                            break;

                        case 5:
                            TransactionOperations();
                            break;

                        case 6:
                            LedgerOperations();
                            break;

                        case 7:
                            FraudOperations();
                            break;

                        case 8:
                            ReportOperations();
                            break;

                        case 0:
                            Console.WriteLine(
                                "Thank you for using Digital Wallet");
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // USER OPERATIONS MENU
        // =====================================

        private void UserOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== USER OPERATIONS =====");
                Console.WriteLine("1. Register User");
                Console.WriteLine("2. View User By ID");
                Console.WriteLine("3. View All Users");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            RegisterUser();
                            break;

                        case 2:
                            ViewUserById();
                            break;

                        case 3:
                            ViewAllUsers();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // WALLET OPERATIONS MENU
        // =====================================

        private void WalletOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== WALLET OPERATIONS =====");
                Console.WriteLine("1. View Wallet By User ID");
                Console.WriteLine("2. View Wallet Balance");
                Console.WriteLine("3. Top Up Wallet");
                Console.WriteLine("4. Withdraw Money");
                Console.WriteLine("5. Transfer Money");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            ViewWalletByUserId();
                            break;

                        case 2:
                            ViewWalletBalance();
                            break;

                        case 3:
                            TopUpWallet();
                            break;

                        case 4:
                            WithdrawMoney();
                            break;

                        case 5:
                            TransferMoney();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // MERCHANT OPERATIONS MENU
        // =====================================

        private void MerchantOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== MERCHANT OPERATIONS =====");
                Console.WriteLine("1. Register Merchant");
                Console.WriteLine("2. View All Merchants");
                Console.WriteLine("3. Pay Merchant");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            RegisterMerchant();
                            break;

                        case 2:
                            ViewAllMerchants();
                            break;

                        case 3:
                            PayMerchant();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // BENEFICIARY OPERATIONS MENU
        // =====================================

        private void BeneficiaryOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== BENEFICIARY OPERATIONS =====");
                Console.WriteLine("1. Add Beneficiary");
                Console.WriteLine("2. View Beneficiaries");
                Console.WriteLine("3. Remove Beneficiary");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            AddBeneficiary();
                            break;

                        case 2:
                            ViewBeneficiaries();
                            break;

                        case 3:
                            RemoveBeneficiary();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // TRANSACTION OPERATIONS MENU
        // =====================================

        private void TransactionOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== TRANSACTION OPERATIONS =====");
                Console.WriteLine("1. View Transaction By ID");
                Console.WriteLine("2. View All Transactions");
                Console.WriteLine("3. Reverse Transaction");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            ViewTransactionById();
                            break;

                        case 2:
                            ViewAllTransactions();
                            break;

                        case 3:
                            ReverseTransaction();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // LEDGER OPERATIONS MENU
        // =====================================

        private void LedgerOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== LEDGER OPERATIONS =====");
                Console.WriteLine("1. View All Ledger Entries");
                Console.WriteLine("2. View Ledger By Transaction");
                Console.WriteLine("3. Check Ledger Reconciliation");
                Console.WriteLine("4. Check Transaction Reconciliation");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            ViewAllLedgerEntries();
                            break;

                        case 2:
                            ViewLedgerByTransaction();
                            break;

                        case 3:
                            CheckLedgerBalance();
                            break;

                        case 4:
                            CheckTransactionLedgerBalance();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // FRAUD OPERATIONS MENU
        // =====================================

        private void FraudOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== FRAUD OPERATIONS =====");
                Console.WriteLine("1. View All Fraud Alerts");
                Console.WriteLine("2. View Flagged Transactions");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            ViewFraudAlerts();
                            break;

                        case 2:
                            ViewFlaggedTransactions();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // REPORT OPERATIONS MENU
        // =====================================

        private void ReportOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== REPORTS =====");
                Console.WriteLine("1. Wallet Statement By Date Range");
                Console.WriteLine("2. Monthly Wallet Statement");
                Console.WriteLine("3. Daily Merchant Payment Volume");
                Console.WriteLine("4. Fraud Transaction Percentage");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            WalletStatement();
                            break;

                        case 2:
                            MonthlyWalletStatement();
                            break;

                        case 3:
                            DailyMerchantVolume();
                            break;

                        case 4:
                            FraudPercentage();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // REGISTER USER
        // =====================================

        private void RegisterUser()
        {
            Console.WriteLine("\n===== REGISTER USER =====");

            Console.Write("Enter User Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Console.WriteLine("\nAvailable KYC Levels:");
            Console.WriteLine("1. Basic");
            Console.WriteLine("2. Standard");
            Console.WriteLine("3. Premium");

            Console.Write("Select KYC Level: ");
            int choice = int.Parse(Console.ReadLine() ?? "");

            string kycLevel;

            switch (choice)
            {
                case 1:
                    kycLevel = "Basic";
                    break;

                case 2:
                    kycLevel = "Standard";
                    break;

                case 3:
                    kycLevel = "Premium";
                    break;

                default:
                    Console.WriteLine("Invalid KYC level");
                    return;
            }

            User user = new User
            {
                UserName = name,
                Email = email,
                PhoneNumber = phone,
                KycLevel = kycLevel
            };

            int userId = userService.RegisterUser(user);

            Console.WriteLine("User registered successfully");
            Console.WriteLine("Generated User ID: " + userId);
            Console.WriteLine("Wallet created successfully");
        }

        // =====================================
        // VIEW USER BY ID
        // =====================================

        private void ViewUserById()
        {
            Console.Write("Enter User ID: ");
            int userId = int.Parse(Console.ReadLine() ?? "");

            User user = userService.GetUserById(userId);

            DisplayUser(user);
        }

        // =====================================
        // VIEW ALL USERS
        // =====================================

        private void ViewAllUsers()
        {
            List<User> users = userService.GetAllUsers();

            Console.WriteLine("\n===== USERS =====");

            if (users.Count == 0)
            {
                Console.WriteLine("No users available");
                return;
            }

            foreach (User user in users)
            {
                DisplayUser(user);
            }

            Console.WriteLine("Total Users: " + users.Count);
        }

        // =====================================
        // VIEW WALLET BY USER ID
        // =====================================

        private void ViewWalletByUserId()
        {
            Console.Write("Enter User ID: ");
            int userId = int.Parse(Console.ReadLine() ?? "");

            Wallet wallet =
                walletService.GetWalletByUserId(userId);

            Console.WriteLine("\n===== WALLET DETAILS =====");

            Console.WriteLine("Wallet ID: " + wallet.WalletId);
            Console.WriteLine("User ID: " + wallet.UserId);
            Console.WriteLine($"Balance: Rs.{wallet.Balance:F2}");
            Console.WriteLine("Status: " + wallet.Status);
            Console.WriteLine($"Created At: {wallet.CreatedAt:u}");
        }

        // =====================================
        // VIEW WALLET BALANCE
        // =====================================

        private void ViewWalletBalance()
        {
            Console.Write("Enter Wallet ID: ");
            int walletId = int.Parse(Console.ReadLine() ?? "");

            decimal balance =
                walletService.GetWalletBalance(walletId);

            Console.WriteLine($"Wallet Balance: Rs.{balance:F2}");
        }

        // =====================================
        // TOP UP WALLET
        // =====================================

        private void TopUpWallet()
        {
            Console.Write("Enter Wallet ID: ");
            int walletId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Top-Up Amount: ");
            decimal amount = decimal.Parse(Console.ReadLine() ?? "");

            int transactionId =
                walletService.TopUp(walletId, amount);

            Console.WriteLine("Top-up successful");
            Console.WriteLine("Transaction ID: " + transactionId);
        }

        // =====================================
        // WITHDRAW MONEY
        // =====================================

        private void WithdrawMoney()
        {
            Console.Write("Enter Wallet ID: ");
            int walletId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Withdrawal Amount: ");
            decimal amount = decimal.Parse(Console.ReadLine() ?? "");

            int transactionId =
                walletService.Withdraw(walletId, amount);

            Console.WriteLine("Withdrawal successful");
            Console.WriteLine("Transaction ID: " + transactionId);
        }

        // =====================================
        // TRANSFER MONEY
        // =====================================

        private void TransferMoney()
        {
            Console.Write("Enter Sender Wallet ID: ");
            int fromWalletId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Receiver Wallet ID: ");
            int toWalletId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Transfer Amount: ");
            decimal amount = decimal.Parse(Console.ReadLine() ?? "");

            int transactionId =
                walletService.TransferMoney(
                    fromWalletId,
                    toWalletId,
                    amount);

            Console.WriteLine("Transfer successful");
            Console.WriteLine("Transaction ID: " + transactionId);
        }

        // =====================================
        // REGISTER MERCHANT
        // =====================================

        private void RegisterMerchant()
        {
            Console.WriteLine("\n===== REGISTER MERCHANT =====");

            Console.Write("Enter Merchant Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Category: ");
            string category = Console.ReadLine() ?? "";

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Merchant merchant = new Merchant
            {
                MerchantName = name,
                Category = category,
                PhoneNumber = phone,
                Status = "Active"
            };

            int merchantId =
                merchantService.RegisterMerchant(merchant);

            Console.WriteLine("Merchant registered successfully");
            Console.WriteLine("Merchant ID: " + merchantId);
        }

        // =====================================
        // VIEW ALL MERCHANTS
        // =====================================

        private void ViewAllMerchants()
        {
            List<Merchant> merchants =
                merchantService.GetAllMerchants();

            Console.WriteLine("\n===== MERCHANTS =====");

            if (merchants.Count == 0)
            {
                Console.WriteLine("No merchants available");
                return;
            }

            foreach (Merchant merchant in merchants)
            {
                Console.WriteLine(
                    $"Merchant ID: {merchant.MerchantId} | " +
                    $"Name: {merchant.MerchantName} | " +
                    $"Category: {merchant.Category} | " +
                    $"Phone: {merchant.PhoneNumber} | " +
                    $"Status: {merchant.Status}");
            }

            Console.WriteLine("Total Merchants: " + merchants.Count);
        }

        // =====================================
        // PAY MERCHANT
        // =====================================

        private void PayMerchant()
        {
            ViewAllMerchants();

            Console.Write("Enter Wallet ID: ");
            int walletId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Merchant ID: ");
            int merchantId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Payment Amount: ");
            decimal amount = decimal.Parse(Console.ReadLine() ?? "");

            int transactionId =
                merchantService.PayMerchant(
                    walletId,
                    merchantId,
                    amount);

            Console.WriteLine("Merchant payment successful");
            Console.WriteLine("Transaction ID: " + transactionId);
        }

        // =====================================
        // ADD BENEFICIARY
        // =====================================

        private void AddBeneficiary()
        {
            ViewAllUsers();

            Console.Write("Enter User ID: ");
            int userId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Beneficiary User ID: ");
            int beneficiaryUserId =
                int.Parse(Console.ReadLine() ?? "");

            int beneficiaryId =
                beneficiaryService.AddBeneficiary(
                    userId,
                    beneficiaryUserId);

            Console.WriteLine("Beneficiary added successfully");
            Console.WriteLine("Beneficiary ID: " + beneficiaryId);
        }

        // =====================================
        // VIEW BENEFICIARIES
        // =====================================

        private void ViewBeneficiaries()
        {
            Console.Write("Enter User ID: ");
            int userId = int.Parse(Console.ReadLine() ?? "");

            List<Beneficiary> beneficiaries =
                beneficiaryService.GetBeneficiaries(userId);

            Console.WriteLine("\n===== BENEFICIARIES =====");

            if (beneficiaries.Count == 0)
            {
                Console.WriteLine("No beneficiaries available");
                return;
            }

            foreach (Beneficiary beneficiary in beneficiaries)
            {
                User user = userService.GetUserById(
                    beneficiary.BeneficiaryUserId);

                Console.WriteLine(
                    $"Beneficiary ID: {beneficiary.BeneficiaryId} | " +
                    $"User ID: {beneficiary.UserId} | " +
                    $"Beneficiary User ID: {beneficiary.BeneficiaryUserId} | " +
                    $"Name: {user.UserName} | " +
                    $"Created At: {beneficiary.CreatedAt:u}");
            }

            Console.WriteLine(
                "Total Beneficiaries: " + beneficiaries.Count);
        }

        // =====================================
        // REMOVE BENEFICIARY
        // =====================================

        private void RemoveBeneficiary()
        {
            Console.Write("Enter User ID: ");
            int userId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Beneficiary User ID: ");
            int beneficiaryUserId =
                int.Parse(Console.ReadLine() ?? "");

            bool removed =
                beneficiaryService.RemoveBeneficiary(
                    userId,
                    beneficiaryUserId);

            if (removed)
            {
                Console.WriteLine(
                    "Beneficiary removed successfully");
            }
            else
            {
                Console.WriteLine("Beneficiary removal failed");
            }
        }

        // =====================================
        // VIEW TRANSACTION BY ID
        // =====================================

        private void ViewTransactionById()
        {
            Console.Write("Enter Transaction ID: ");
            int transactionId =
                int.Parse(Console.ReadLine() ?? "");

            Transaction transaction =
                transactionService.GetTransactionById(
                    transactionId);

            DisplayTransaction(transaction);
        }

        // =====================================
        // VIEW ALL TRANSACTIONS
        // =====================================

        private void ViewAllTransactions()
        {
            List<Transaction> transactions =
                transactionService.GetAllTransactions();

            Console.WriteLine("\n===== TRANSACTIONS =====");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions available");
                return;
            }

            foreach (Transaction transaction in transactions)
            {
                DisplayTransaction(transaction);
            }

            Console.WriteLine(
                "Total Transactions: " + transactions.Count);
        }

        // =====================================
        // REVERSE TRANSACTION
        // =====================================

        private void ReverseTransaction()
        {
            Console.Write("Enter Original Transaction ID: ");
            int transactionId =
                int.Parse(Console.ReadLine() ?? "");

            Transaction original =
                transactionService.GetTransactionById(
                    transactionId);

            DisplayTransaction(original);

            Console.Write("Confirm Reversal (yes/no): ");
            string confirmation = Console.ReadLine() ?? "";

            if (!confirmation.Trim().Equals(
                "yes", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Reversal cancelled");
                return;
            }

            int reversalId =
                transactionService.ReverseTransaction(
                    transactionId);

            Console.WriteLine("Transaction reversed successfully");

            Console.WriteLine(
                "Original Transaction ID: " + transactionId);

            Console.WriteLine(
                "Reversal Transaction ID: " + reversalId);
        }

        // =====================================
        // VIEW ALL LEDGER ENTRIES
        // =====================================

        private void ViewAllLedgerEntries()
        {
            List<LedgerEntry> entries =
                ledgerService.GetLedgerEntries();

            Console.WriteLine("\n===== LEDGER ENTRIES =====");

            DisplayLedgerEntries(entries);
        }

        // =====================================
        // VIEW LEDGER BY TRANSACTION
        // =====================================

        private void ViewLedgerByTransaction()
        {
            Console.Write("Enter Transaction ID: ");
            int transactionId =
                int.Parse(Console.ReadLine() ?? "");

            transactionService.GetTransactionById(transactionId);

            List<LedgerEntry> entries =
                ledgerService.GetLedgerEntries(transactionId);

            DisplayLedgerEntries(entries);
        }

        // =====================================
        // CHECK LEDGER RECONCILIATION
        // =====================================

        private void CheckLedgerBalance()
        {
            bool balanced =
                ledgerService.IsLedgerBalanced();

            Console.WriteLine("\n===== LEDGER RECONCILIATION =====");

            if (balanced)
            {
                Console.WriteLine("Ledger is balanced");
                Console.WriteLine("Total Debit = Total Credit");
            }
            else
            {
                Console.WriteLine(
                    "Ledger is not balanced or no entries exist");
            }
        }

        // =====================================
        // CHECK TRANSACTION RECONCILIATION
        // =====================================

        private void CheckTransactionLedgerBalance()
        {
            Console.Write("Enter Transaction ID: ");
            int transactionId =
                int.Parse(Console.ReadLine() ?? "");

            transactionService.GetTransactionById(transactionId);

            bool balanced =
                ledgerService.IsLedgerBalanced(transactionId);

            if (balanced)
            {
                Console.WriteLine("Transaction ledger is balanced");
            }
            else
            {
                Console.WriteLine(
                    "Transaction ledger is not balanced or is empty");
            }
        }

        // =====================================
        // VIEW ALL FRAUD ALERTS
        // =====================================

        private void ViewFraudAlerts()
        {
            List<FraudAlert> alerts =
                fraudService.GetAllFraudAlerts();

            Console.WriteLine("\n===== FRAUD ALERTS =====");

            if (alerts.Count == 0)
            {
                Console.WriteLine("No fraud alerts available");
                return;
            }

            foreach (FraudAlert alert in alerts)
            {
                Console.WriteLine(
                    $"Alert ID: {alert.FraudAlertId}");

                Console.WriteLine(
                    $"Transaction ID: {alert.TransactionId}");

                Console.WriteLine(
                    $"Reason: {alert.AlertReason}");

                Console.WriteLine(
                    $"Status: {alert.AlertStatus}");

                Console.WriteLine(
                    $"Created At: {alert.CreatedAt:u}");

                Console.WriteLine(
                    "-----------------------------------");
            }

            Console.WriteLine("Total Fraud Alerts: " + alerts.Count);
        }

        // =====================================
        // VIEW FLAGGED TRANSACTIONS
        // =====================================

        private void ViewFlaggedTransactions()
        {
            List<FraudAlert> alerts =
                fraudService.GetAllFraudAlerts();

            List<int> transactionIds = alerts
                .Select(a => a.TransactionId)
                .Distinct()
                .ToList();

            Console.WriteLine("\n===== FLAGGED TRANSACTIONS =====");

            if (transactionIds.Count == 0)
            {
                Console.WriteLine("No flagged transactions available");
                return;
            }

            foreach (int transactionId in transactionIds)
            {
                Transaction transaction =
                    transactionService.GetTransactionById(
                        transactionId);

                DisplayTransaction(transaction);

                foreach (FraudAlert alert in alerts.Where(
                    a => a.TransactionId == transactionId))
                {
                    Console.WriteLine(
                        $"Fraud Reason: {alert.AlertReason}");
                }
            }

            Console.WriteLine(
                "Total Flagged Transactions: " +
                transactionIds.Count);
        }

        // =====================================
        // WALLET STATEMENT BY DATE RANGE
        // =====================================

        private void WalletStatement()
        {
            Console.Write("Enter Wallet ID: ");
            int walletId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Start Date (yyyy-MM-dd): ");

            DateTime startDate = DateTime.ParseExact(
                Console.ReadLine() ?? "",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            Console.Write("Enter End Date (yyyy-MM-dd): ");

            DateTime endDate = DateTime.ParseExact(
                Console.ReadLine() ?? "",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            List<LedgerEntry> entries =
                reportService.GetWalletStatement(
                    walletId,
                    startDate,
                    endDate);

            Console.WriteLine("\n===== WALLET STATEMENT (UTC) =====");

            DisplayLedgerEntries(entries);
        }

        // =====================================
        // MONTHLY WALLET STATEMENT
        // =====================================

        private void MonthlyWalletStatement()
        {
            Console.Write("Enter Wallet ID: ");
            int walletId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Year: ");
            int year = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Month (1-12): ");
            int month = int.Parse(Console.ReadLine() ?? "");

            List<LedgerEntry> entries =
                reportService.GetMonthlyWalletStatement(
                    walletId,
                    year,
                    month);

            Console.WriteLine(
                "\n===== MONTHLY WALLET STATEMENT (UTC) =====");

            DisplayLedgerEntries(entries);
        }

        // =====================================
        // DAILY MERCHANT PAYMENT VOLUME
        // =====================================

        private void DailyMerchantVolume()
        {
            Console.Write("Enter Date (yyyy-MM-dd): ");

            DateTime date = DateTime.ParseExact(
                Console.ReadLine() ?? "",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            Dictionary<string, decimal> volumes =
                reportService.GetDailyMerchantVolume(date);

            Console.WriteLine(
                "\n===== DAILY MERCHANT PAYMENT VOLUME (UTC) =====");

            if (volumes.Count == 0)
            {
                Console.WriteLine("No merchant payments available");
                return;
            }

            foreach (var item in volumes)
            {
                Console.WriteLine(
                    $"{item.Key}: Rs.{item.Value:F2}");
            }

            Console.WriteLine(
                $"Total Volume: Rs.{volumes.Values.Sum():F2}");
        }

        // =====================================
        // FRAUD TRANSACTION PERCENTAGE
        // =====================================

        private void FraudPercentage()
        {
            decimal percentage =
                reportService.GetFraudTransactionPercentage();

            Console.WriteLine(
                "\n===== FRAUD TRANSACTION PERCENTAGE =====");

            Console.WriteLine(
                $"Flagged Transaction Percentage: {percentage:F2}%");
        }

        // =====================================
        // DISPLAY USER
        // =====================================

        private void DisplayUser(User user)
        {
            Console.WriteLine(
                $"User ID: {user.UserId} | " +
                $"Name: {user.UserName} | " +
                $"Email: {user.Email} | " +
                $"Phone: {user.PhoneNumber} | " +
                $"KYC Level: {user.KycLevel}");
        }

        // =====================================
        // DISPLAY TRANSACTION
        // =====================================

        private void DisplayTransaction(Transaction transaction)
        {
            Console.WriteLine(
                $"Transaction ID: {transaction.TransactionId}");

            Console.WriteLine(
                $"From Wallet: " +
                $"{transaction.FromWalletId?.ToString() ?? "N/A"}");

            Console.WriteLine(
                $"To Wallet: " +
                $"{transaction.ToWalletId?.ToString() ?? "N/A"}");

            Console.WriteLine(
                $"Merchant ID: " +
                $"{transaction.MerchantId?.ToString() ?? "N/A"}");

            Console.WriteLine(
                $"Type: {transaction.TransactionType}");

            Console.WriteLine(
                $"Amount: Rs.{transaction.Amount:F2}");

            Console.WriteLine(
                $"Fee: Rs.{transaction.Fee:F2}");

            Console.WriteLine(
                $"Status: {transaction.Status}");

            Console.WriteLine(
                $"Date: {transaction.TransactionDate:u}");

            Console.WriteLine(
                $"Original Transaction ID: " +
                $"{transaction.OriginalTransactionId?.ToString() ?? "N/A"}");

            Console.WriteLine(
                "-----------------------------------");
        }

        // =====================================
        // DISPLAY LEDGER ENTRIES
        // =====================================

        private void DisplayLedgerEntries(
            List<LedgerEntry> entries)
        {
            if (entries.Count == 0)
            {
                Console.WriteLine("No ledger entries available");
                return;
            }

            foreach (LedgerEntry entry in entries)
            {
                Console.WriteLine(
                    $"Ledger Entry ID: {entry.LedgerEntryId}");

                Console.WriteLine(
                    $"Transaction ID: {entry.TransactionId}");

                Console.WriteLine(
                    $"Account Type: {entry.AccountType}");

                Console.WriteLine(
                    $"Wallet ID: " +
                    $"{entry.WalletId?.ToString() ?? "N/A"}");

                Console.WriteLine(
                    $"Merchant ID: " +
                    $"{entry.MerchantId?.ToString() ?? "N/A"}");

                Console.WriteLine(
                    $"Entry Type: {entry.EntryType}");

                Console.WriteLine(
                    $"Amount: Rs.{entry.Amount:F2}");

                Console.WriteLine(
                    $"Entry Date: {entry.EntryDate:u}");

                Console.WriteLine(
                    "-----------------------------------");
            }

            decimal totalDebit = entries
                .Where(e => e.EntryType == "Debit")
                .Sum(e => e.Amount);

            decimal totalCredit = entries
                .Where(e => e.EntryType == "Credit")
                .Sum(e => e.Amount);

            Console.WriteLine("Total Entries: " + entries.Count);

            Console.WriteLine(
                $"Total Debit: Rs.{totalDebit:F2}");

            Console.WriteLine(
                $"Total Credit: Rs.{totalCredit:F2}");
        }
    }
}