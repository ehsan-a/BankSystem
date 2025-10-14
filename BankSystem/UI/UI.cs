using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Services;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using static BankSystem.Models.Account;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankSystem.UI
{
    internal class UI
    {
        public static void Run(Bank bank)
        {
            AccountService accountService = new AccountService();
            CardService cardService = new CardService();
            CustomerService customerService = new CustomerService();
            TransactionService transactionService = new TransactionService();
            AccountUI accountUI = new AccountUI(accountService);
            CustomerUI customerUI = new CustomerUI(customerService);
            TransactionUI transactionUI = new TransactionUI(transactionService);
            CardUI cardUI = new CardUI(cardService);

            Branch branch1 = new Branch("Branch Main", "Iran, Tehran", "02189701656");
            bank.AddBranch(branch1);
            CustomerInput customerInput1 = new CustomerInput(branch1, "Ehsan", "Arefzadeh", DateTime.Now, "0025244885", "09379701659", "Iran, Tehran");
            Customer customer1 = customerService.Create(customerInput1);
            AccountInput accountInput1 = new AccountInput(customer1, branch1, true, "2", customerService);
            Account account1 = accountService.Create(accountInput1);
            User user1 = new User("ehsan", "1234", account1);
            bank.Users.Add(user1);
            CustomerInput customerInput2 = new CustomerInput(branch1, "Ali", "Mohammadi", DateTime.Now, "0025263746", "09169116534", "Iran, Tehran");
            Customer customer2 = customerService.Create(customerInput2);
            CustomerInput customerInput3 = new CustomerInput(branch1, "Omid", "Hajizadeh", DateTime.Now, "0123456789", "09169116555", "Iran, Tehran");
            Customer customer3 = customerService.Create(customerInput3);
            AccountInput accountInput2 = new AccountInput(customer2, branch1, true, "0", customerService);
            Account account2 = accountService.Create(accountInput2);
            AccountInput accountInput3 = new AccountInput(customer3, branch1, true, "0", customerService);
            Account account3 = accountService.Create(accountInput3);
            CardInput cardInput1 = new CardInput(account2);
            Card card1 = cardService.Create(cardInput1);
            TransactionInput transactionInput1 = new TransactionInput(1000, account1, account2);
            Transaction transaction1 = transactionService.Create(transactionInput1);
            bool appRun = true;
            AuthService.Login(bank);
            while (appRun)
            {
                Console.Write("MAIN/MANAGEMENT/ [1 - Customer] | [2 - Account] | [3 - Card] | [4 - Transaction] - [5 - EXIT] => ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("MANAGEMENT/CUSTOMER/ [1 - Create] | [2 - Update] | [3 - Search] | [4 - BACK] => ");
                        switch (Console.ReadLine())
                        {
                            case "1":
                                customerUI.Create();
                                break;
                            case "2":
                                break;
                            case "3":
                                Console.Write("CUSTOMER/SEARCH/ [1 - By ID Number] | [2 - *All] | [3 - BACK] => ");
                                switch (Console.ReadLine())
                                {
                                    case "1":
                                        customerUI.Read();
                                        break;
                                    case "2":
                                        customerUI.ReadAll(transactionService, accountService);
                                        break;
                                    case "3":
                                        break;
                                    default:
                                        Console.WriteLine("CUSTOMER/SEARCH/ Out Of Range!");
                                        break;
                                }
                                break;
                            case "4":
                                break;
                            default:
                                Console.WriteLine("MANAGEMENT/CUSTOMER/ Out Of Range!");
                                break;
                        }
                        break;
                    case "2":
                        Console.Write("MANAGEMENT/ACCOUNT/ [1 - Create] | [2 - Search] - [3 - Bill] | [4 - BACK] => ");
                        switch (Console.ReadLine())
                        {
                            case "1":
                                accountUI.Create(customerUI, customerService);
                                break;
                            case "2":
                                accountUI.Read(transactionService);
                                break;
                            case "3":
                                accountUI.GetBill(transactionService);
                                break;
                            case "4":
                                break;
                            default:
                                Console.WriteLine("MANAGEMENT/ACCOUNT/ Out Of Range!");
                                break;
                        }
                        break;
                    case "3":
                        Console.Write("MANAGEMENT/CARD/ [1 - Create] | [2 - Update] | [3 - Search] | [4 - BACK] => ");
                        switch (Console.ReadLine())
                        {
                            case "1":
                                cardUI.Create(accountUI, transactionService);
                                break;
                            case "2":
                                break;
                            case "3":
                                cardUI.Read();
                                break;
                            case "4":
                                break;
                            default:
                                Console.WriteLine("MANAGEMENT/CARD/ Out Of Range!");
                                break;
                        }
                        break;
                    case "4":
                        Console.Write("MANAGEMENT/TRANSACTION/ [1 - Withdraw] | [2 - Deposit] | [3 - Transfer] | [4 - EXIT] => ");
                        switch (Console.ReadLine())
                        {
                            case "1":
                                transactionUI.Withdraw(accountUI);
                                break;
                            case "2":
                                transactionUI.Deposit(accountUI);
                                break;
                            case "3":
                                transactionUI.Create(accountUI);
                                break;
                            case "4":
                                break;
                            default:
                                Console.WriteLine("MANAGEMENT/TRANSACTION/ Out Of Range!");
                                break;
                        }
                        break;
                    case "5":
                        appRun = false;
                        break;
                    default:
                        Console.WriteLine("MAIN/MANAGEMENT/ Out Of Range!");
                        break;
                }
            }
        }
    }
}