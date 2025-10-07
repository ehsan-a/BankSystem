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
        public Card(Bank bank, Account account)
        {
            Account = account;
            if (bank.Cards.Count == 0) CardNumber = "6037880000000001";
            else CardNumber = "603788" + (bank.Cards.Max(x => Convert.ToInt32(x.CardNumber.Substring(6, 10))) + 1).ToString().PadLeft(10, '0');
            Random random = new Random();
            Cvv2 = random.Next(100, 999);
            FirstPassword = random.Next(1000, 9999);
            SecondPassword = random.Next(10000, 99999);
            ExpDate = DateTime.Now.AddYears(10);
            Status = true;
        }
        public void GetDetail()
        {
            Console.WriteLine(this.Account.Customer.FirstName + " " + this.Account.Customer.LastName);
            Console.WriteLine(this.CardNumber);
            Console.WriteLine(this.ExpDate);
            Console.WriteLine(this.Cvv2);
            Console.WriteLine(this.FirstPassword);
            Console.WriteLine(this.SecondPassword);
        }
        public string GetFullDetail()
           => $@"{"First Name: " + Account.Customer.FirstName,-30}{"Account Number: " + Account.Number,-40}{"CVV2 : " + this.Cvv2,-30}
{"Last Name: " + Account.Customer.LastName,-30}{"Card Number: " + this.CardNumber,-40}{"First Password: " + this.FirstPassword,-30}
{"EXP Date: " + this.ExpDate.ToString("MM/yyyy"),-30}{"Sheba: " + Account.Sheba,-40}{"Second Password: " + this.FirstPassword,-30}";
    }
}