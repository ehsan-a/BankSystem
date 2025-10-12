using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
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
        private static string s_nextCardNumber = "6037880000000000";
        public Card(Account account)
        {
            Account = account;
            CardNumber = s_nextCardNumber = "603788" + (Convert.ToInt32(s_nextCardNumber.Substring(6, 10)) + 1).ToString().PadLeft(10, '0');
            Random random = new Random();
            Cvv2 = random.Next(100, 999);
            FirstPassword = random.Next(1000, 9999);
            SecondPassword = random.Next(10000, 99999);
            ExpDate = DateTime.Now.AddYears(10);
            Status = true;
        }
        public void GetDetail()
        {
            Console.WriteLine(Account.Customer.FirstName + " " + Account.Customer.LastName);
            Console.WriteLine(CardNumber);
            Console.WriteLine(ExpDate);
            Console.WriteLine(Cvv2);
            Console.WriteLine(FirstPassword);
            Console.WriteLine(SecondPassword);
        }
        public string GetFullDetail()
           => $@"{"First Name: " + Account.Customer.FirstName,-30}{"Account Number: " + Account.Number,-40}{"CVV2 : " + Cvv2,-30}
{"Last Name: " + Account.Customer.LastName,-30}{"Card Number: " + CardNumber,-40}{"First Password: " + FirstPassword,-30}
{"EXP Date: " + ExpDate.ToString("MM/yyyy"),-30}{"Sheba: " + Account.Sheba,-40}{"Second Password: " + SecondPassword,-30}";
    }
}