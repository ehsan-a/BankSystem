using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class AccountService
    {
        public static void CreateAccount(Bank bank)
        {
            string idNumber;
            Customer customer = null;
            Account.AccountType accountType = 0;
            do
            {
                idNumber = ValidationService.InputValidation("ACCOUNT/CREATE/ Customer ID number: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
                if (bank.GetCustomerByIdNumber(idNumber) != null)
                {
                    customer = bank.GetCustomerByIdNumber(idNumber);
                    Console.WriteLine(customer.GetFullDetail());
                }
                else
                {
                    Console.WriteLine("ACCOUNT/CREATE/ No record found!");
                }
            } while (bank.GetCustomerByIdNumber(idNumber) == null);
            Console.Write($"ACCOUNT/CREATE/ Account type [0 - {Account.AccountType.Normal}] | [1 - {Account.AccountType.Saving}] | [2 - {Account.AccountType.Box}]:");
            switch (Console.ReadLine())
            {
                case "0":
                    accountType = Account.AccountType.Normal;
                    break;
                case "1":
                    accountType = Account.AccountType.Saving;
                    break;
                case "2":
                    accountType = Account.AccountType.Box;
                    break;
            }
            Account account = new Account(bank, customer, AuthService.CurrentUser.Account.Branch, true, accountType);
            Console.WriteLine(account.GetFullDetail());
            bank.AddAccount(account);
            Console.WriteLine("ACCOUNT/CREATE/ Regiser Status: [Successfull]");
        }
        public static void GetAccount(Bank bank)
        {
            string accountNumber;
            Account account = null;
            do
            {
                accountNumber = ValidationService.InputValidation("ACCOUNT/SEARCH/ Account number: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
                if (bank.GetAccountByAccNumber(accountNumber) != null)
                {
                    account = bank.GetAccountByAccNumber(accountNumber);
                    Console.WriteLine(account.GetFullDetail());
                }
                else
                {
                    Console.WriteLine("ACCOUNT/SEARCH/ No record found!");
                }
            } while (bank.GetAccountByAccNumber(accountNumber) == null);
        }
    }
}