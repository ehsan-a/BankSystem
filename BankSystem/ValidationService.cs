using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class ValidationService
    {
        public enum ValidationType
        {
            Name,
            IdNUmber,
            PhoneNumber,
            AccountNumber,
            Date,
            Address,
            Amount
        }
        private static bool InptValidation(ValidationType validationType, string input)
        {
            bool result = false;
            switch (validationType)
            {
                case ValidationType.Name:
                    //result = (input.FirstOrDefault(x => char.IsDigit(x) || x == ' ') == 0);
                    result = input.All(x => char.IsLetter(x) && x != ' ');
                    break;
                case ValidationType.IdNUmber:
                    result = input.All(x => char.IsDigit(x)) && input.Length == 10;
                    break;
                case ValidationType.PhoneNumber:
                    result = input.All(x => char.IsDigit(x)) && input.Length == 11;
                    break;
                case ValidationType.AccountNumber:
                    result = input.All(x => char.IsDigit(x)) && input.Length == 13;
                    break;
                case ValidationType.Date:
                    result = DateTime.TryParse(input, out DateTime date);
                    break;
                case ValidationType.Address:
                    result = (input.Length < 5 ? false : true);
                    break;
                case ValidationType.Amount:
                    if (decimal.TryParse(input, out decimal amount)) result = (amount > 0);
                    break;
            }
            return result;
        }
        public static string InputValidation(string title, string error, ValidationType validationType)
        {
            string input;
            do
            {
                Console.Write(title);
                input = Console.ReadLine();
                if (input == "c") break;
                if (!InptValidation(validationType, input))
                    Console.WriteLine(error);
            } while (!InptValidation(validationType, input));
            return input;
        }
    }
}