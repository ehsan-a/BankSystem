using System;
using System.Collections.Generic;
using System.Linq;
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
        public int Number { get; private set; }
        public string Sheba { get; private set; }
        public bool Status { get; private set; }
        public AccountType Type { get; private set; }
        public DateTime OpeningDate { get; private set; }
        public Account(Customer customer, Branch branch, bool status, AccountType type)
        {
            Customer = customer;
            Branch = branch;
            Status = status;
            Type = type;
        }
        public void Add(Bank bank)
        {
            bank.Accounts.Add(this);
            this.Number = (bank.Accounts.Max(x => x.Number) + 1);
            this.Sheba = "IR808888" + this.Number.ToString().PadLeft(10, '0');
            this.OpeningDate = DateTime.Now;
        }
        public decimal GetBalance(Bank bank) => bank.Transactions.Where(x => x.Creditor == this).Select(x => x.Amount).Sum() - bank.Transactions.Where(x => x.Debtor == this).Select(x => x.Amount).Sum();
    }
}