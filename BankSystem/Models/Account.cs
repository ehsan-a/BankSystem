using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
{
    internal class Account
    {
        public enum AccountType { Normal, Saving, Box }
        public Customer Customer { get; private set; }
        public Branch Branch { get; private set; }
        public string Number { get; private set; }
        public string Sheba { get; private set; }
        public bool Status { get; private set; }
        public AccountType Type { get; private set; }
        public DateTime OpeningDate { get; private set; }
        private static string s_nextAccountNumber { get; set; } = "0".PadLeft(13, '0');
        public Account(Customer customer, Branch branch, bool status, AccountType type)
        {
            Customer = customer;
            Branch = branch;
            Status = status;
            Type = type;
            Number = s_nextAccountNumber = (Convert.ToInt32(s_nextAccountNumber) + 1).ToString().PadLeft(13, '0');
            Sheba = "IR808888" + Number.ToString().PadLeft(10, '0');
            OpeningDate = DateTime.Now;
        }
        public string GetDetail()
        => $"{Customer.FirstName} {Customer.LastName} - {Number} - {Status} - {Type}";
        public string GetFullDetail()
           => $@"{"Customer ID: " + Customer.Id,-30}{"Opening Date: " + OpeningDate,-40}{"Type: " + Type,-30}
{"First Name: " + Customer.FirstName,-30}{"Number: " + Number,-40}{"Branch: " + Branch.Title,-30}
{"Last Name: " + Customer.LastName,-30}{"Sheba: " + Sheba,-40}{"Status: " + Status,-30}";
    }
}