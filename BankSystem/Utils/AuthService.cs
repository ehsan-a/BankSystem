using BankSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Utils
{
    internal class AuthService
    {
        public static User CurrentUser { get; set; }
        private static User Login(Bank bank, string username, string password)
            => bank.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
        public static void Login(Bank bank)
        {
            string username;
            string password;
            do
            {
                Console.Write("Username: ");
                username = Console.ReadLine();
                Console.Write("Password: ");
                password = Console.ReadLine();
                var user = Login(bank, username, password);
                if (user != null)
                {
                    CurrentUser = user;
                    Console.WriteLine($"Wellcome {CurrentUser.Account.Customer.FirstName} {CurrentUser.Account.Customer.LastName}");
                }
                else
                {
                    Console.WriteLine("The username or password is incorrect!");
                }
            } while (Login(bank, username, password) == null);
        }
    }
}