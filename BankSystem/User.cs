using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class User
    {
        public User(string username, string password, Account account)
        {
            Username = username;
            Password = password;
            Account = account;
        }
        public string Username { get; private set; }
        public string Password { get; private set; }
        public Account Account { get; private set; }
        public void Add(Bank bank)
        {
            bank.Users.Add(this);
        }
    }
}