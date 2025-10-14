using BankSystem.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
{
    internal class Customer
    {
        public int Id { get; private set; }
        public Branch Branch { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public DateTime Birthdate { get; private set; }
        public string IdNumber { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Address { get; private set; }
        private static int s_nextId = 0;
        public Customer(Branch branch, string firstName, string lastName, DateTime birthdate, string idNumber, string phoneNumber, string address)
        {
            Branch = branch;
            FirstName = firstName;
            LastName = lastName;
            Birthdate = birthdate;
            IdNumber = idNumber;
            PhoneNumber = phoneNumber;
            Address = address;
            Id = ++s_nextId;
        }
        public string GetDetail()
           => $"";
        public void GetFullDetail()
        {
            const int pad = 30;
            Console.WriteLine($"+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"| {"ID",-28} | {"FIRST NAME",-28} | {"LAST NAME",-28} |");
            Console.ResetColor();
            Console.WriteLine($"+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
            Console.WriteLine($"| {Id,-pad + 2} | {FirstName,-pad + 2} | {LastName,-pad + 2} |");
            Console.WriteLine($"+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"| {"ID NUMBER",-pad + 2} | {"BIRTH DATE",-pad + 2} | {"PHONE NUMBER",-pad + 2} |");
            Console.ResetColor();
            Console.WriteLine($"+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
            Console.WriteLine($"| {IdNumber,-pad + 2} | {Birthdate,-pad + 2} | {PhoneNumber,-pad + 2} |");
            Console.WriteLine($"+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}-{"".PadRight(pad, '-')}+");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"| {"BRANCH",-pad + 2} | {"ADDRESS",-pad - 29} |");
            Console.ResetColor();
            Console.WriteLine($"+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}-{"".PadRight(pad, '-')}+");
            Console.WriteLine($"| {Branch.Title,-pad + 2} | {Address,-pad - 29} |");
            Console.WriteLine($"+{"".PadRight(pad, '-')}+{"".PadRight(pad + 31, '-')}+");
        }
    }
}