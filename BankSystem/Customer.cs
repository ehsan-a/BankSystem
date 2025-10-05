using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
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
        public Customer(Branch branch, string firstName, string lastName, DateTime birthdate, string idNumber, string phoneNumber, string address)
        {
            Branch = branch;
            FirstName = firstName;
            LastName = lastName;
            Birthdate = birthdate;
            IdNumber = idNumber;
            PhoneNumber = phoneNumber;
            Address = address;
        }
        public void Add(Bank bank)
        {
            bank.Customers.Add(this);
            this.Id = bank.Customers.Max(x => x.Id) + 1;
        }
        public void GetDetail()
        {
            Console.WriteLine($"Full Name: [{this.FirstName} {this.LastName}] - ID: [{this.IdNumber}] - BirthDate: [{this.Birthdate}]");
        }
    }
}