using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Services;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.UI
{
    internal class CardUI
    {
        private CardService _cardService { get; set; }
        public CardUI(CardService cardService)
        {
            _cardService = cardService;
        }
        public void Create(AccountUI accountUI, TransactionService transactionService)
        {
            AccountService accountService = new AccountService();
            Console.WriteLine("CARD/CREATE/ Select Account By Account Number Search:");
            Account account = accountUI.Read(transactionService);
            if (account == null) return;
            Card card = _cardService.Create(new CardInput(account));
            Console.WriteLine(card.GetFullDetail());
            Console.WriteLine("CARD/CREATE/ Regiser Status: [Successfull]");
        }
        public void Read()
        {
            string idNumber;
            do
            {
                idNumber = ValidationService.InputValidation("CARD/SEARCH/ Customer ID number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
                if (idNumber == "c") break;
                if (_cardService.ReadAll(idNumber).Any())
                {
                    foreach (var item in _cardService.ReadAll(idNumber))
                    {
                        Console.WriteLine(item.GetFullDetail());
                    }
                }
                else
                {
                    Console.WriteLine("CARD/SEARCH/ No record found!");
                }
            } while (_cardService.ReadAll(idNumber) == null);
            if (idNumber == "c") return;
        }
    }
}