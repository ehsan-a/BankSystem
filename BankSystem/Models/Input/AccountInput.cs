using BankSystem.Models;
using BankSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BankSystem.Models.Account;

namespace BankSystem.Models.Input
{
    internal class AccountInput
    {
        public Customer Customer { get; set; }
        public Branch Branch { get; set; }
        public bool Status { get; set; }
        public string Type { get; set; }
        public CustomerService CustomerService { get; set; }
        public AccountInput(Customer customer, Branch branch, bool status, string type, CustomerService customerService)
        {
            Customer = customer;
            Branch = branch;
            Status = status;
            Type = type;
            CustomerService = customerService;
        }
    }
}