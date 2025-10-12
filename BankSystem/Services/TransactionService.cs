using BankSystem.Models;
using BankSystem.Utils;
using BankSystem.Models.Input;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Services
{
    internal class TransactionService : IService<Transaction, TransactionInput>
    {
        private List<Transaction> _transactions { get; set; } = new();
        public decimal GetBalance(Account account) => _transactions.Sum(x => x.Creditor == account ? x.Amount : x.Debtor == account ? -x.Amount : 0);
        public Transaction Create(TransactionInput input)
        {
            if (input.Debtor != input.Creditor && input.Amount > 0)
            {
                var transaction = new Transaction(input.Amount, input.Debtor, input.Creditor);
                _transactions.Add(transaction);
                return transaction;
            }
            else return null;
        }
        public Transaction Read(string input)
        {
            return null;
        }
        public IEnumerable<Transaction> ReadAll(string input)
        {
            return null;
        }
        public Transaction Delete(Bank bank)
        {
            return null;
        }
        public Transaction Update(Bank bank)
        {
            return null;
        }
    }
}