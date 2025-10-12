using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Services
{
    internal class CustomerService : IService<Customer, CustomerInput>
    {
        private List<Customer> _customers { get; set; } = new();
        public Customer Create(CustomerInput input)
        {
            var customer = _customers.FirstOrDefault(x => x.IdNumber == input.IdNumber);
            if (customer != null) return customer;
            customer = new Customer(input.Branch, input.FirstName, input.LastName, input.Birthdate, input.IdNumber, input.PhoneNumber, input.Address);
            _customers.Add(customer);
            return customer;
        }
        public Customer Read(string input) => _customers.FirstOrDefault(x => x.IdNumber == input);
        public IEnumerable<Customer> ReadAll(string input)
        {
            return null;
        }
        public Customer Delete(Bank bank)
        {
            return null;
        }
        public Customer Update(Bank bank)
        {
            return null;
        }
    }
}