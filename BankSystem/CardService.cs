using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class CardService : IService<Card>
    {
        public Card Create(Bank bank)
        {
            AccountService accountService = new AccountService();
            Console.WriteLine("CARD/CREATE/ Select Account By Account Number Search:");
            Account account = accountService.Read(bank);
            if (account == null) return null;
            if (bank.GetCardByAccount(account) != null)
            {
                Console.WriteLine("Card Available!");
                return null;
            }
            else
            {
                Card card = new Card(account);
                Console.WriteLine(card.GetFullDetail());
                bank.AddCard(card);
                Console.WriteLine("CARD/CREATE/ Regiser Status: [Successfull]");
                return card;
            }
        }
        public IEnumerable<Card> ReadAll(Bank bank)
        {
            string idNumber;
            do
            {
                idNumber = ValidationService.InputValidation("CARD/SEARCH/ Customer ID number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
                if (idNumber == "c") break;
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
            if (idNumber == "c") return null;
            return bank.GetCardByIdNmber(idNumber);
        }
        public Card Update(Bank bank)
        {
            return null;
        }
        public Card Delete(Bank bank)
        {
            return null;
        }
        public Card Read(Bank bank)
        {
            return null;
        }
    }
}