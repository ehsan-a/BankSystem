using BankSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models.Input
{
    internal class CustomerInput
    {
        public Branch Branch { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Birthdate { get; set; }
        public string IdNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public CustomerInput(Branch branch, string firstName, string lastName, DateTime birthdate, string idNumber, string phoneNumber, string address)
        {
            Branch = branch;
            FirstName = firstName;
            LastName = lastName;
            Birthdate = birthdate;
            IdNumber = idNumber;
            PhoneNumber = phoneNumber;
            Address = address;
        }
    }
}