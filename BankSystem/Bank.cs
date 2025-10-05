using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class Bank
    {
        public List<Branch> Branches { get; set; }
        public List<Account> Accounts { get; private set; }
        public List<Customer> Customers { get; private set; }
        public List<User> Users { get; private set; }
        public List<Card> Cards { get; private set; }
        public List<Transaction> Transactions { get; private set; }
        public Bank()
        {
            Branches = new List<Branch>();
            Accounts = new List<Account>();
            Customers = new List<Customer>();
            Users = new List<User>();
            Cards = new List<Card>();
            Transactions = new List<Transaction>();
        }
    }
}