using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class Card
    {
        public Account Account { get; private set; }
        public bool Status { get; private set; }
        public string CardNumber { get; private set; }
        public DateTime ExpDate { get; private set; }
        public int Cvv2 { get; private set; }
        public int FirstPassword { get; private set; }
        public int SecondPassword { get; private set; }
        public Card(Account account, bool status)
        {
            Account = account;
            Status = status;
        }
        public void Add(Bank bank)
        {
            if (bank.Cards.Count == 0)
                this.CardNumber = "6037880000000001";
            else
                this.CardNumber = "603788" + (bank.Cards.Max(x => Convert.ToInt32(x.CardNumber.Substring(6, 10))) + 1).ToString().PadLeft(10, '0');
            Random random = new Random();
            this.Cvv2 = random.Next(100, 999);
            FirstPassword = random.Next(1000, 9999);
            SecondPassword = random.Next(10000, 99999);
            ExpDate = DateTime.Now.AddYears(10);
            bank.Cards.Add(this);
        }
    }
}