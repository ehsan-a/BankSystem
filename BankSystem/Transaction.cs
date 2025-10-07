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
        public Transaction(Bank bank, decimal amount, Account debtor, Account creditor)
        {
            Amount = amount;
            Debtor = debtor;
            Creditor = creditor;
            Id = (bank.Transactions.Count == 0 ? 1 : bank.Transactions.Max(x => x.Id) + 1);
            Date = DateTime.Now;
        }
        public int Id { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime Date { get; private set; }
        public Account Debtor { get; private set; }
        public Account Creditor { get; private set; }
    }
}