using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BankSystem.Account;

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
        public void AddCustomer(Customer customer) => Customers.Add(customer);
        public void AddAccount(Account account) => Accounts.Add(account);
        public void AddCard(Card card) => Cards.Add(card);
        public void AddUser(User user) => Users.Add(user);
        public void AddBranch(Branch branch) => Branches.Add(branch);
        public void AddTransaction(Transaction transaction) => Transactions.Add(transaction);
        public Customer GetCustomerByIdNumber(string idNumber) => Customers.FirstOrDefault(x => x.IdNumber == idNumber);
        public Account GetAccountByAccNumber(string AccNumber) => Accounts.FirstOrDefault(x => x.Number == AccNumber);
        public Card GetCardByAccount(Account account) => Cards.FirstOrDefault(x => x.Account == account);
        public IEnumerable<Card> GetCardByIdNmber(string idNumber) => Cards.Where(x => x.Account.Customer.IdNumber == idNumber);
    }
}