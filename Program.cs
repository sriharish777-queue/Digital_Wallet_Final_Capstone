using Dao;
using Services;
using Main;

// DAO objects
IUserDao userDao = new UserDao();
IWalletDao walletDao = new WalletDao();
IMerchantDao merchantDao = new MerchantDao();
IBeneficiaryDao beneficiaryDao = new BeneficiaryDao();
ITransactionDao transactionDao = new TransactionDao();
ILedgerDao ledgerDao = new LedgerDao();
IFraudDao fraudDao = new FraudDao();
IReportDao reportDao = new ReportDao();

// Service objects
IUserService userService =
    new UserService(userDao, walletDao);

ILedgerService ledgerService =
    new LedgerService(ledgerDao);

IFraudService fraudService =
    new FraudService(fraudDao, transactionDao);

IWalletService walletService =
    new WalletService(
        walletDao,
        userDao,
        transactionDao,
        ledgerService,
        fraudService);

IMerchantService merchantService =
    new MerchantService(
        merchantDao,
        walletDao,
        transactionDao,
        ledgerService);

IBeneficiaryService beneficiaryService =
    new BeneficiaryService(beneficiaryDao, userDao);

ITransactionService transactionService =
    new TransactionService(
        transactionDao,
        walletDao,
        ledgerService);

IReportService reportService =
    new ReportService(reportDao, ledgerDao, walletDao);

// MainModule object
MainModule mainModule = new MainModule(
    userService,
    walletService,
    merchantService,
    beneficiaryService,
    transactionService,
    ledgerService,
    fraudService,
    reportService);

// Start application
mainModule.Run();