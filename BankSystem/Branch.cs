using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class Branch
    {
        public User Manager { get; private set; }
        public string Title { get; private set; }
        public string Address { get; private set; }
        public string Phone { get; private set; }
        public Branch(string title, string address, string phone, User manager = null)
        {
            Manager = manager;
            Title = title;
            Address = address;
            Phone = phone;
        }
        public void Add(Bank bank)
        {
            bank.Branches.Add(this);
        }
    }
}