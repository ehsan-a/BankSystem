using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using static BankSystem.Account;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankSystem
{
    internal class UI
    {

        public static void Run(Bank bank)
        {
            AccountService accountService = new AccountService();
            CardService cardService = new CardService();
            CustomerService customerService = new CustomerService();
            TransactionService transactionService = new TransactionService();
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
                                customerService.Create(bank);
                                break;
                            case "2":
                                break;
                            case "3":
                                customerService.Read(bank);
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
                                accountService.Create(bank);
                                break;
                            case "2":
                                accountService.Read(bank);
                                break;
                            case "3":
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
                                cardService.Create(bank);
                                break;
                            case "2":
                                break;
                            case "3":
                                cardService.ReadAll(bank);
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
                                transactionService.Withdraw(bank);
                                break;
                            case "2":
                                transactionService.Deposit(bank);
                                break;
                            case "3":
                                transactionService.Create(bank);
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