using BankSystem;

Bank bank = new Bank();
Branch branch1 = new Branch("Branch Main", "Iran, Tehran", "02189701656");
branch1.Add(bank);
Customer customer1 = new Customer(branch1, "Ehsan", "Arefzadeh", DateTime.Now, "0025244885", "09379701659", "Iran, Tehran");
customer1.Add(bank);
Account account1 = new Account(customer1, branch1, true, Account.AccountType.Box);
account1.Add(bank);
User user1 = new User("ehsan", "1234", account1);
user1.Add(bank);
Customer customer2 = new Customer(branch1, "Ali", "Mohammadi", DateTime.Now, "0025263746", "09169116534", "Iran, Tehran");
customer2.Add(bank);
Account account2 = new Account(customer2, branch1, true, Account.AccountType.Normal);
account2.Add(bank);
Card card1 = new Card(account2, true);
card1.Add(bank);
Transaction transaction1 = new Transaction(1, true, 500, DateTime.Now, account1, account2);
transaction1.Add(bank);

bool appRun = true;
UI.Login(bank);
while (appRun)
{
    Console.WriteLine("1. Create Customer");
    Console.WriteLine("2. Create Account");
    Console.WriteLine("3. Create Card");
    Console.WriteLine("4. Create Transaction");
    Console.WriteLine("5. Accounts");
    Console.WriteLine("6. Customers");
    Console.WriteLine("7. Bill");
    Console.WriteLine("8. Exit");
    switch (Console.ReadLine())
    {
        case "1":
            UI.CreateCustomer(bank);
            break;
        case "2":
            UI.CreateAccount(bank);
            break;
        case "3": break;
        case "4": break;
        case "5": break;
        case "6": break;
        case "7": break;
        case "8": break;
    }
}