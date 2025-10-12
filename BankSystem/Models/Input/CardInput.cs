using BankSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models.Input
{
    internal class CardInput
    {
        public Account Account { get; set; }
        public CardInput(Account account)
        {
            Account = account;
        }
    }
}