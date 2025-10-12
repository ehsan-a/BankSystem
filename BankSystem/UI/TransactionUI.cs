using BankSystem.Services;
using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.UI
{
    internal class TransactionUI
    {
        private TransactionService _transactionService { get; set; }
        public TransactionUI(TransactionService transactionService)
        {
            _transactionService = transactionService;
        }
        public void Create(AccountUI accountUI)
        {
            Console.WriteLine("TRANSACTION/TRANSFER/ Select Source Account Number By Account Number Search: ");
            Account sourceAccountNumber = accountUI.Read(_transactionService);
            if (sourceAccountNumber == null) return;
            Console.WriteLine("TRANSACTION/TRANSFER/ Select Destination Account Number By Account Number Search: ");
            Account destinationAccountNumber = accountUI.Read(_transactionService);
            if (sourceAccountNumber == null) return;
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/TRANSFER/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            Transaction transaction = _transactionService.Create(new TransactionInput(amount, sourceAccountNumber, destinationAccountNumber));
            if (transaction != null)
            {
                Console.WriteLine("TRANSACTION/TRANSFER/ Regiser Status: [Successfull]");
                Console.WriteLine("Source Balance: " + _transactionService.GetBalance(sourceAccountNumber));
                Console.WriteLine("Destination Balance: " + _transactionService.GetBalance(destinationAccountNumber));
            }
            else Console.WriteLine("TRANSACTION / TRANSFER / Regiser Status: [Unsuccessful]");
        }
        public void Withdraw(AccountUI accountUI)
        {
            Console.WriteLine("TRANSACTION/WITHDRAW/ Select Account Number By Account Number Search: ");
            Account account = accountUI.Read(_transactionService);
            if (account == null) return;
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/WITHDRAW/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            Transaction transaction = _transactionService.Create(new TransactionInput(amount, account, AuthService.CurrentUser.Account));
            if (transaction != null)
            {
                Console.WriteLine("TRANSACTION/WITHDRAW/ Regiser Status: [Successfull]");
                Console.WriteLine("Balance: " + _transactionService.GetBalance(account));
            }
            else Console.WriteLine("TRANSACTION / WITHDRAW / Regiser Status: [Unsuccessful]");
        }
        public void Deposit(AccountUI accountUI)
        {
            Console.WriteLine("TRANSACTION/DEPOSIT/ Select Account Number By Account Number Search: ");
            Account account = accountUI.Read(_transactionService);
            if (account == null) return;
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/DEPOSIT/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            Transaction transaction = _transactionService.Create(new TransactionInput(amount, AuthService.CurrentUser.Account, account));
            if (transaction != null)
            {
                Console.WriteLine("TRANSACTION/DEPOSIT/ Regiser Status: [Successfull]");
                Console.WriteLine("Balance: " + _transactionService.GetBalance(account));
            }
            else Console.WriteLine("TRANSACTION / DEPOSIT / Regiser Status: [Unsuccessful]");
        }
    }
}