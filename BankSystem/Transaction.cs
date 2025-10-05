using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class Transaction
    {
        public Transaction(int id, bool type, decimal amount, DateTime date, Account debtor, Account creditor)
        {
            Id = id;
            Type = type;
            Amount = amount;
            Date = date;
            Debtor = debtor;
            Creditor = creditor;
        }
        public int Id { get; private set; }
        public bool Type { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime Date { get; private set; }
        public Account Debtor { get; private set; } //بدهکار
        public Account Creditor { get; private set; } //بستانکار
        public void Add(Bank bank)
        {
            bank.Transactions.Add(this);
        }
    }
}