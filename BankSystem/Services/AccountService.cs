using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BankSystem.Models.Account;

namespace BankSystem.Services
{
    internal class AccountService : IService<Account, AccountInput>
    {
        private List<Account> _accounts { get; set; } = new();
        public Account Create(AccountInput input)
        {
            Customer customer = input.CustomerService.Read(input.Customer.IdNumber);
            if (customer == null) return null;
            Account.AccountType accountType = 0;
            switch (input.Type)
            {
                case "0":
                    accountType = Account.AccountType.Normal;
                    break;
                case "1":
                    accountType = Account.AccountType.Saving;
                    break;
                case "2":
                    accountType = Account.AccountType.Box;
                    break;
            }
            var account = new Account(input.Customer, input.Branch, input.Status, accountType);
            _accounts.Add(account);
            return account;
        }
        public Account Read(string input) => _accounts.FirstOrDefault(x => x.Number == input);
        public Account Update(Bank bank)
        {
            return null;
        }
        public Account Delete(Bank bank)
        {
            return null;
        }
        public IEnumerable<Account> ReadAll(string input)
        {
            return null;
        }
    }
}