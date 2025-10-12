using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal interface IService<T>
    {
        T Create(Bank bank);
        T Read(Bank bank);
        IEnumerable<T> ReadAll(Bank bank);
        T Update(Bank bank);
        T Delete(Bank bank);
    }
}
