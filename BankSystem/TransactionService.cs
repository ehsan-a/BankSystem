using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BankSystem
{
    internal class TransactionService : IService<Transaction>
    {
        public Transaction Create(Bank bank)
        {
            AccountService accountService = new AccountService();
            Console.WriteLine("TRANSACTION/TRANSFER/ Select Source Account Number By Account Number Search: ");
            Account sourceAccountNumber = accountService.Read(bank);
            if (sourceAccountNumber == null) return null;
            Account destinationAccountNumber = accountService.Read(bank);
            Console.WriteLine("TRANSACTION/TRANSFER/ Select Destination Account Number By Account Number Search: ");
            if (sourceAccountNumber == null) return null;
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/TRANSFER/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            if (sourceAccountNumber != sourceAccountNumber && amount <= sourceAccountNumber.GetBalance(bank) && amount > 0)
            {
                Transaction transaction = new Transaction(amount, sourceAccountNumber, destinationAccountNumber);
                bank.AddTransaction(transaction);
                Console.WriteLine("TRANSACTION/TRANSFER/ Regiser Status: [Successfull]");
                Console.WriteLine("Source Balance: " + sourceAccountNumber.GetBalance(bank));
                Console.WriteLine("Destination Balance: " + destinationAccountNumber.GetBalance(bank));
                return transaction;
            }
            else
            {
                Console.WriteLine("TRANSACTION / TRANSFER / Regiser Status: [Unsuccessful]");
                return null;
            }
        }
        public Transaction Read(Bank bank)
        {
            return null;
        }
        public IEnumerable<Transaction> ReadAll(Bank bank)
        {
            return null;
        }
        public Transaction Delete(Bank bank)
        {
            return null;
        }
        public Transaction Update(Bank bank)
        {
            return null;
        }
        public void Withdraw(Bank bank)
        {
            AccountService accountService = new AccountService();
            Console.WriteLine("TRANSACTION/WITHDRAW/ Select Account Number By Account Number Search: ");
            Account account = accountService.Read(bank);
            if (account == null) return;
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/WITHDRAW/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            if (account.GetBalance(bank) >= amount)
            {
                Transaction transaction = new Transaction(amount, account, AuthService.CurrentUser.Account);
                bank.AddTransaction(transaction);
                Console.WriteLine("TRANSACTION/WITHDRAW/ Regiser Status: [Successfull]");
                Console.WriteLine("Balance: " + account.GetBalance(bank));
            }
            else Console.WriteLine("Insufficient account balance!");
        }
        public void Deposit(Bank bank)
        {
            AccountService accountService = new AccountService();
            Console.WriteLine("TRANSACTION/DEPOSIT/ Select Account Number By Account Number Search: ");
            Account account = accountService.Read(bank);
            if (account == null) return;
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/DEPOSIT/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            if (amount > 0)
            {
                Transaction transaction = new Transaction(amount, AuthService.CurrentUser.Account, account);
                bank.AddTransaction(transaction);
                Console.WriteLine("TRANSACTION/DEPOSIT/ Regiser Status: [Successfull]");
                Console.WriteLine("Balance: " + account.GetBalance(bank));
            }
            else Console.WriteLine("The amount is not allowed!");
        }
    }
}