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
                accountNumber = ValidationService.InputValidation("CARD/CREATE/ Account Number: ", "Error : input is incorrect!", ValidationService.ValidationType.AccountNumber);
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
            Card card = new Card(bank, account);
            Console.WriteLine(card.GetFullDetail());
            bank.AddCard(card);
            Console.WriteLine("CARD/CREATE/ Regiser Status: [Successfull]");
        }
        public static void GetCard(Bank bank)
        {
            string idNumber;
            Card card = null;
            do
            {
                idNumber = ValidationService.InputValidation("CARD/SEARCH/ Customer ID number: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
                if (bank.GetCardByIdNmber(idNumber) != null)
                {
                    card = bank.GetCardByIdNmber(idNumber);
                    Console.WriteLine(card.GetFullDetail());
                }
                else
                {
                    Console.WriteLine("CARD/SEARCH/ No record found!");
                }
            } while (bank.GetCardByIdNmber(idNumber) == null);
        }
    }
}
