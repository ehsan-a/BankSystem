using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class AccountService : IService<Account>
    {
        public Account Create(Bank bank)
        {
            CustomerService customerService = new CustomerService();
            Console.WriteLine("ACCOUNT/CREATE/ Select Customer By Search ID number:");
            Customer customer = customerService.Read(bank);
            if (customer == null) return null;
            Account.AccountType accountType = 0;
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
            Account account = new Account(customer, AuthService.CurrentUser.Account.Branch, true, accountType);
            Console.WriteLine(account.GetFullDetail());
            bank.AddAccount(account);
            Console.WriteLine("ACCOUNT/CREATE/ Regiser Status: [Successfull]");
            return account;
        }
        public Account Read(Bank bank)
        {
            string accountNumber;
            do
            {
                accountNumber = ValidationService.InputValidation("ACCOUNT/SEARCH/ Account number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
                if (accountNumber == "c") break;
                if (bank.GetAccountByAccNumber(accountNumber) == null)
                {
                    Console.WriteLine("ACCOUNT/SEARCH/ No record found!");

                }
            } while (bank.GetAccountByAccNumber(accountNumber) == null);
            if (accountNumber == "c") return null;
            Account account = bank.GetAccountByAccNumber(accountNumber);
            Console.WriteLine(account.GetFullDetail());
            Console.WriteLine($"Balance: {account.GetBalance(bank)}");
            return account;
        }
        public Account Update(Bank bank)
        {
            return null;
        }
        public Account Delete(Bank bank)
        {
            return null;
        }
        public IEnumerable<Account> ReadAll(Bank bank)
        {
            return null;
        }
    }
}