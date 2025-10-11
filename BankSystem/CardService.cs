using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class CardService
    {
        public static void CreateCard(Bank bank)
        {
            Account account = null;
            string accountNumber;
            do
            {
                accountNumber = ValidationService.InputValidation("CARD/CREATE/ Account Number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
                if (accountNumber == "c") return;
                if (bank.GetAccountByAccNumber(accountNumber) != null)
                {
                    account = bank.GetAccountByAccNumber(accountNumber);
                    Console.WriteLine(account.GetFullDetail());
                }
                else
                {
                    Console.WriteLine("CARD/CREATE/ No record found!");
                }
            } while (bank.GetAccountByAccNumber(accountNumber) == null);
            if (bank.GetCardByAccount(account) != null)
            {
                Console.WriteLine("Card Available!");
                return;
            }
            else
            {
                Card card = new Card(account);
                Console.WriteLine(card.GetFullDetail());
                bank.AddCard(card);
                Console.WriteLine("CARD/CREATE/ Regiser Status: [Successfull]");
            }
        }
        public static void GetCard(Bank bank)
        {
            string idNumber;
            do
            {
                idNumber = ValidationService.InputValidation("CARD/SEARCH/ Customer ID number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
                if (idNumber == "c") return;
                if (bank.GetCardByIdNmber(idNumber) != null)
                {
                    foreach (var item in bank.GetCardByIdNmber(idNumber))
                    {
                        Console.WriteLine(item.GetFullDetail());
                    }
                }
                else
                {
                    Console.WriteLine("CARD/SEARCH/ No record found!");
                }
            } while (bank.GetCardByIdNmber(idNumber) == null);
        }
    }
}