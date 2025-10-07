using BankSystem;

Bank bank = new Bank();
Branch branch1 = new Branch("Branch Main", "Iran, Tehran", "02189701656");
bank.AddBranch(branch1);
Customer customer1 = new Customer(bank, branch1, "Ehsan", "Arefzadeh", DateTime.Now, "0025244885", "09379701659", "Iran, Tehran");
bank.AddCustomer(customer1);
Account account1 = new Account(bank, customer1, branch1, true, Account.AccountType.Box);
bank.AddAccount(account1);
User user1 = new User("ehsan", "1234", account1);
bank.AddUser(user1);
Customer customer2 = new Customer(bank, branch1, "Ali", "Mohammadi", DateTime.Now, "0025263746", "09169116534", "Iran, Tehran");
bank.AddCustomer(customer2);
Customer customer3 = new Customer(bank, branch1, "Omid", "Hajizadeh", DateTime.Now, "0123456789", "09169116555", "Iran, Tehran");
bank.AddCustomer(customer3);
Account account2 = new Account(bank, customer2, branch1, true, Account.AccountType.Normal);
bank.AddAccount(account2);
Account account3 = new Account(bank, customer3, branch1, true, Account.AccountType.Normal);
bank.AddAccount(account3);
Card card1 = new Card(bank, account2);
bank.AddCard(card1);
Transaction transaction1 = new Transaction(bank, 500, account1, account2);
bank.AddTransaction(transaction1);

UI.Run(bank);