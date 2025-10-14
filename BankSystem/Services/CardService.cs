using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Services
{
    internal class CardService : IService<Card, CardInput>
    {
        private List<Card> _cards { get; set; } = new();
        public Card Create(CardInput input)
        {
            if (_cards.FirstOrDefault(x => x.Account == input.Account) != null) return null;
            var card = new Card(input.Account);
            _cards.Add(card);
            return card;
        }
        public IEnumerable<Card> ReadAll(string input) => _cards.Where(x => x.Account.Customer.IdNumber == input);
        public IEnumerable<Card> ReadAll()
        {
            return null;
        }
        public Card Update(Bank bank)
        {
            return null;
        }
        public Card Delete(Bank bank)
        {
            return null;
        }
        public Card Read(string input)
        {
            return null;
        }
    }
}