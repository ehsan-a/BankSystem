using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Services;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BankSystem.Models.Account;

namespace BankSystem.UI
{
    internal class AccountUI
    {
        private AccountService _accountService { get; set; }
        public AccountUI(AccountService accountService)
        {
            _accountService = accountService;
        }
        public void Create(CustomerUI customerUI, CustomerService customerService)
        {
            Console.WriteLine("ACCOUNT/CREATE/ Select Customer By Search ID number:");
            Customer customer = customerUI.Read();
            if (customer == null) return;
            Console.Write($"ACCOUNT/CREATE/ Account type [0 - {Account.AccountType.Normal}] | [1 - {Account.AccountType.Saving}] | [2 - {Account.AccountType.Box}]:");
            string type = Console.ReadLine();
            Account account = _accountService.Create(new AccountInput(customer, AuthService.CurrentUser.Account.Branch, true, type, customerService));
            Console.WriteLine(account.GetFullDetail());
            Console.WriteLine("ACCOUNT/CREATE/ Regiser Status: [Successfull]");
        }
        public Account Read(TransactionService transactionService)
        {
            string accountNumber;
            do
            {
                accountNumber = ValidationService.InputValidation("ACCOUNT/SEARCH/ Account number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
                if (accountNumber == "c") break;
                if (_accountService.Read(accountNumber) == null)
                {
                    Console.WriteLine("ACCOUNT/SEARCH/ No record found!");
                }
            } while (_accountService.Read(accountNumber) == null);
            if (accountNumber == "c") return null;
            Account account = _accountService.Read(accountNumber);
            Console.WriteLine(account.GetFullDetail());
            Console.WriteLine($"Balance: {transactionService.GetBalance(account)}");
            return account;
        }
    }
}
