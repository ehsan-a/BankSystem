using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BankSystem.Models.Account;

namespace BankSystem.Models
{
    internal class Bank
    {
        public List<Branch> Branches { get; set; }
        public List<User> Users { get; private set; }
        public Bank()
        {
            Branches = new List<Branch>();
            Users = new List<User>();
        }
        public void AddUser(User user) => Users.Add(user);
        public void AddBranch(Branch branch) => Branches.Add(branch);
    }
}