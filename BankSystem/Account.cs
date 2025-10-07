using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class Account
    {
        public enum AccountType
        {
            Normal,
            Saving,
            Box
        }
        public Customer Customer { get; private set; }
        public Branch Branch { get; private set; }
        public string Number { get; private set; }
        public string Sheba { get; private set; }
        public bool Status { get; private set; }
        public AccountType Type { get; private set; }
        public DateTime OpeningDate { get; private set; }
        public Account(Bank bank, Customer customer, Branch branch, bool status, AccountType type)
        {
            Customer = customer;
            Branch = branch;
            Status = status;
            Type = type;
            if (bank.Accounts.Count == 0) Number = "0".PadLeft(13, '0');
            else Number = (bank.Accounts.Max(x => Convert.ToInt32(x.Number)) + 1).ToString().PadLeft(13, '0');
            Sheba = "IR808888" + Number.ToString().PadLeft(10, '0');
            OpeningDate = DateTime.Now;
        }
        public decimal GetBalance(Bank bank) => bank.Transactions.Where(x => x.Creditor == this).Select(x => x.Amount).Sum() - bank.Transactions.Where(x => x.Debtor == this).Select(x => x.Amount).Sum();
        public string GetDetail()
        => $"{this.Customer.FirstName} {this.Customer.LastName} - {this.Number} - {this.Status} - {this.Type}";
        public string GetFullDetail()
           => $@"{"Customer ID: " + Customer.Id,-30}{"Opening Date: " + OpeningDate,-40}{"Type: " + this.Type,-30}
{"First Name: " + Customer.FirstName,-30}{"Number: " + this.Number,-40}{"Branch: " + this.Branch.Title,-30}
{"Last Name: " + Customer.LastName,-30}{"Sheba: " + this.Sheba,-40}{"Status: " + this.Status,-30}";
    }
}