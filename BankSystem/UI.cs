using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class UI
    {
        public static User CurrentUser { get; set; }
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
                if (Service.Login(bank, username, password) != null)
                {
                    CurrentUser = Service.Login(bank, username, password);
                    Console.WriteLine($"Wellcome {CurrentUser.Account.Customer.FirstName} {CurrentUser.Account.Customer.LastName}");
                }
                else
                {
                    Console.WriteLine("Login Error!");
                }
            } while (Service.Login(bank, username, password) == null);
        }
        public static void CreateCustomer(Bank bank)
        {
            string firstName;
            string lastName;
            string idNumber;
            string phone;
            string address;
            DateTime birthDate;
            do
            {
                Console.Write("Enter First Name: ");
                firstName = Console.ReadLine();
                if (!Service.NameValidate(firstName))
                    Console.WriteLine("Input Error");
            } while (!Service.NameValidate(firstName));
            do
            {
                Console.Write("Enter Last Name: ");
                lastName = Console.ReadLine();
                if (!Service.NameValidate(lastName))
                    Console.WriteLine("Input Error");
            } while (!Service.NameValidate(lastName));
            Console.Write("Enter BirthDate: ");
            birthDate = Convert.ToDateTime(Console.ReadLine());
            do
            {
                Console.Write("Enter ID Number: ");
                idNumber = Console.ReadLine();
                if (!Service.IdValidate(idNumber))
                    Console.WriteLine("Input Error");
            } while (!Service.IdValidate(idNumber));
            do
            {
                Console.Write("Enter Phone Number: ");
                phone = Console.ReadLine();
                if (!Service.PhoneValidate(phone))
                    Console.WriteLine("Input Error");
            } while (!Service.PhoneValidate(phone));
            Console.Write("Enter Address: ");
            address = Console.ReadLine();
            Service.CreateCustomer(bank, CurrentUser.Account.Branch, firstName, lastName, birthDate, idNumber, phone, address);
            Console.WriteLine("Successful!");
        }
        public static void CreateAccount(Bank bank)
        {
            string idNumber;
            Customer customer = null;
            Account.AccountType accountType = 0;
            do
            {
                do
                {
                    Console.Write("Id Number of Customer: ");
                    idNumber = Console.ReadLine();
                    if (!Service.IdValidate(idNumber))
                        Console.WriteLine("Input Error");
                } while (!Service.IdValidate(idNumber));
                if (Service.GetCustomer(bank, idNumber) != null)
                {
                    customer = Service.GetCustomer(bank, idNumber);
                    customer.GetDetail();
                }
                else
                {
                    Console.WriteLine("No Available!");
                }
            } while (Service.GetCustomer(bank, idNumber) == null);
            Console.WriteLine($"[0]{Account.AccountType.Normal} - [1]{Account.AccountType.Saving} - [2]{Account.AccountType.Box}");
            Console.Write("Enter Type of Account:");
            switch (Console.ReadLine())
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
            Service.CreateAccount(bank, customer, CurrentUser.Account.Branch, true, accountType);
            Console.WriteLine("Successful!");
        }
    }
}