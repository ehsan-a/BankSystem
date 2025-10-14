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
        public void GetBill(TransactionService transactionService)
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
            if (accountNumber == "c") return;
            Account account = _accountService.Read(accountNumber);
            var bill = transactionService.GetBill(account);



            const int pad = 14;
            Console.WriteLine($"+{"".PadRight(6, '-')}+{"".PadRight(pad+10, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"| {"#",-4} | {"DATE",-pad - 8} | {"ID",-pad + 2} | {"DESCRIPTION",-pad + 2} | {"TYPE",-pad + 2} | {"DEPOSIT",-pad + 2} | {"WITHDRAW",-pad + 2} | {"BALANCE",-pad + 2} |");
            Console.ResetColor();
            Console.WriteLine($"+{"".PadRight(6, '-')}+{"".PadRight(pad+10, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
            int counter = 1;
            decimal balance = 0;
            foreach (var item in bill)
            {
                if (item.Debtor == account) balance -= item.Amount; else balance += item.Amount;
                Console.WriteLine($"| {counter,-4} | {item.Date,-pad -8} | {item.Id,-pad + 2} | {"#",-pad + 2} | {"#",-pad + 2} | {(item.Creditor == account ? item.Amount : 0),-pad + 2} | {(item.Debtor == account ? item.Amount : 0),-pad + 2} | {balance,-pad + 2:c} |");
                Console.WriteLine($"+{"".PadRight(6, '-')}+{"".PadRight(pad + 10, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
                counter++;
            }

        }
    }
}
