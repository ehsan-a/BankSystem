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
                Console.Write("SYSTEM/LOGIN/ Username: ");
                username = Console.ReadLine();
                Console.Write("SYSTEM/LOGIN/ Password: ");
                password = Console.ReadLine();
                var user = Login(bank, username, password);
                if (user != null)
                {
                    CurrentUser = user;
                    Console.WriteLine($"\nBank System Version [1] - User [{CurrentUser.Account.Customer.FirstName} {CurrentUser.Account.Customer.LastName}] - Branch [{CurrentUser.Account.Branch.Title}]\n");
                }
                else
                {
                    Console.WriteLine("The username or password is incorrect!");
                }
            } while (Login(bank, username, password) == null);
        }
    }
}