using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class TransactionService
    {
        public static void Withdraw(Bank bank)
        {
            Account account = null;
            string accountNumber;
            do
            {
                accountNumber = ValidationService.InputValidation("TRANSACTION/WITHDRAW/ Account Number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
                if (accountNumber == "c") return;
                if (bank.GetAccountByAccNumber(accountNumber) != null)
                {
                    account = bank.GetAccountByAccNumber(accountNumber);
                    Console.WriteLine(account.GetFullDetail());
                    Console.WriteLine("Balance: " + account.GetBalance(bank));
                }
                else
                {
                    Console.WriteLine("TRANSACTION/WITHDRAW/ No record found!");
                }
            } while (bank.GetAccountByAccNumber(accountNumber) == null);
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/WITHDRAW/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            if (account.GetBalance(bank) >= amount)
            {
                Transaction transaction = new Transaction(amount, account, AuthService.CurrentUser.Account);
                bank.AddTransaction(transaction);
                Console.WriteLine("TRANSACTION/WITHDRAW/ Regiser Status: [Successfull]");
                Console.WriteLine(account.GetBalance(bank));
            }
            else Console.WriteLine("Insufficient account balance!");
        }
        public static void Deposit(Bank bank)
        {
            Account account = null;
            string accountNumber;
            do
            {
                accountNumber = ValidationService.InputValidation("TRANSACTION/DEPOSIT/ Account Number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
                if (accountNumber == "c") return;
                if (bank.GetAccountByAccNumber(accountNumber) != null)
                {
                    account = bank.GetAccountByAccNumber(accountNumber);
                    Console.WriteLine(account.GetFullDetail());
                    Console.WriteLine("Balance: " + account.GetBalance(bank));
                }
                else
                {
                    Console.WriteLine("TRANSACTION/DEPOSIT/ No record found!");
                }
            } while (bank.GetAccountByAccNumber(accountNumber) == null);
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/DEPOSIT/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            Transaction transaction = new Transaction(amount, AuthService.CurrentUser.Account, account);
            bank.AddTransaction(transaction);
            Console.WriteLine("TRANSACTION/DEPOSIT/ Regiser Status: [Successfull]");
            Console.WriteLine(account.GetBalance(bank));
        }
        public static void Transfer(Bank bank)
        {
            Account sourceAccountNumber = null;
            Account destinationAccountNumber = null;
            string accountNumber;
            do
            {
                accountNumber = ValidationService.InputValidation("TRANSACTION/TRANSFER/ Source Account Number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
                if (accountNumber == "c") return;
                if (bank.GetAccountByAccNumber(accountNumber) != null)
                {
                    sourceAccountNumber = bank.GetAccountByAccNumber(accountNumber);
                    Console.WriteLine(sourceAccountNumber.GetFullDetail());
                    Console.WriteLine("Balance: " + sourceAccountNumber.GetBalance(bank));
                }
                else
                {
                    Console.WriteLine("TRANSACTION/DEPOSIT/ No record found!");
                }
            } while (bank.GetAccountByAccNumber(accountNumber) == null);
            accountNumber = ValidationService.InputValidation("TRANSACTION/TRANSFER/ Destination Account Number: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
            do
            {
                if (bank.GetAccountByAccNumber(accountNumber) != null)
                {
                    destinationAccountNumber = bank.GetAccountByAccNumber(accountNumber);
                    Console.WriteLine(destinationAccountNumber.GetFullDetail());
                    Console.WriteLine("Balance: " + destinationAccountNumber.GetBalance(bank));
                }
                else
                {
                    Console.WriteLine("TRANSACTION/TRANSFER/ No record found!");
                }
            } while (bank.GetAccountByAccNumber(accountNumber) == null);
            decimal amount = decimal.Parse(ValidationService.InputValidation("TRANSACTION/TRANSFER/ Amount: ", "Error : input is incorrect!", ValidationService.ValidationType.Amount));
            Transaction transaction = new Transaction(amount, sourceAccountNumber, destinationAccountNumber);
            bank.AddTransaction(transaction);
            Console.WriteLine("TRANSACTION/TRANSFER/ Regiser Status: [Successfull]");
            Console.WriteLine(sourceAccountNumber.GetBalance(bank));
            Console.WriteLine(destinationAccountNumber.GetBalance(bank));
        }
    }
}