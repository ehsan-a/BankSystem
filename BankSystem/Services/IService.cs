using BankSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Services
{
    internal interface IService<TOutput, TInput>
    {
        TOutput Create(TInput input);
        TOutput Read(string input);
        IEnumerable<TOutput> ReadAll(string input);
        TOutput Update(Bank bank);
        TOutput Delete(Bank bank);
    }
}