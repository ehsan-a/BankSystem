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
        public Customer(Bank bank, Branch branch, string firstName, string lastName, DateTime birthdate, string idNumber, string phoneNumber, string address)
        {
            Branch = branch;
            FirstName = firstName;
            LastName = lastName;
            Birthdate = birthdate;
            IdNumber = idNumber;
            PhoneNumber = phoneNumber;
            Address = address;
            Id = (bank.Customers.Count == 0 ? 1 : bank.Customers.Max(x => x.Id) + 1);
        }

        public string GetDetail()
           => $" ID: [{this.IdNumber}] - Full Name: [{this.FirstName} {this.LastName}] - BirthDate: [{this.Birthdate}]";
        public string GetFullDetail()
           => $@"{"ID: " + this.Id,-30}{"ID Number: " + this.IdNumber,-30}{"Phone Number: " + this.PhoneNumber,-30}
{"First Name: " + this.FirstName,-30}{"Birth Date: " + this.Birthdate.ToString("dd/MM/yyyy"),-30}{"Branch: " + this.Branch.Title,-30}
{"Last Name: " + this.LastName,-30}{"Address: " + this.Address}";
    }
}