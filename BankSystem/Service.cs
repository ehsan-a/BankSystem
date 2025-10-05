using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BankSystem.Account;

namespace BankSystem
{
    internal class Service
    {
        public static User Login(Bank bank, string username, string password)
            => bank.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
        public static bool NameValidate(string name)
            => (name.FirstOrDefault(x => char.IsDigit(x) || x == ' ') == 0);
        public static bool IdValidate(string idNumber)
            => (idNumber.FirstOrDefault(x => !char.IsDigit(x)) == 0 && idNumber.Length == 10);
        public static bool PhoneValidate(string Phone)
            => (Phone.FirstOrDefault(x => !char.IsDigit(x)) == 0 && Phone.Length == 11);
        public static void CreateCustomer(Bank bank, Branch branch, string firstName, string lastName, DateTime birthdate, string idNumber, string phoneNumber, string address)
            => new Customer(branch, firstName, lastName, birthdate, idNumber, phoneNumber, address).Add(bank);
        public static Customer GetCustomer(Bank bank, string idNumber)
            => bank.Customers.FirstOrDefault(x => x.IdNumber == idNumber);
        public static void CreateAccount(Bank bank, Customer customer, Branch branch, bool status, AccountType type)
            => new Account(customer, branch, status, type).Add(bank);
    }
}