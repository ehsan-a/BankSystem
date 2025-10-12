using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
{
    internal class Transaction
    {
        // public enum TransactionType { Deposit, Withdraw, Transfer }
        public Transaction(decimal amount, Account debtor, Account creditor)
        {
            Amount = amount;
            Debtor = debtor;
            Creditor = creditor;
            Id = s_nextTransactionId++;
            Date = DateTime.Now;
        }
        private static int s_nextTransactionId = 1;
        public DateTime Date { get; private set; }
        public int Id { get; private set; }
        public decimal Amount { get; private set; }

        public Account Debtor { get; private set; }
        public Account Creditor { get; private set; }
        //public TransactionType Type { get; init; }
    }
}