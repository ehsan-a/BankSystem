using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models.Input
{
    internal class TransactionInput
    {
        public decimal Amount { get; set; }
        public Account Debtor { get; set; }
        public Account Creditor { get; set; }
        public TransactionInput(decimal amount, Account debtor, Account creditor)
        {
            Amount = amount;
            Debtor = debtor;
            Creditor = creditor;
        }
    }
}