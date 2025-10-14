using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Services;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.UI
{
    internal class CustomerUI
    {
        private CustomerService _customerService { get; set; }
        public CustomerUI(CustomerService customerService)
        {
            _customerService = customerService;
        }
        public void Create()
        {
            string idNumber = ValidationService.InputValidation("CUSTOMER/CREATE/ ID Number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
            if (idNumber == "c") return;
            string firstName = ValidationService.InputValidation("CUSTOMER/CREATE/ First Name: ", "Error : input is incorrect!", ValidationService.ValidationType.Name);
            string lastName = ValidationService.InputValidation("CUSTOMER/CREATE/ Last Name: ", "Error : input is incorrect!", ValidationService.ValidationType.Name);
            string phone = ValidationService.InputValidation("CUSTOMER/CREATE/ Phone Number: ", "Error : input is incorrect!", ValidationService.ValidationType.PhoneNumber);
            DateTime birthDate = Convert.ToDateTime(ValidationService.InputValidation("CUSTOMER/CREATE/ BirthDate: ", "Error : input is incorrect!", ValidationService.ValidationType.Date));
            string address = ValidationService.InputValidation("CUSTOMER/CREATE/ Address: ", "Error : input is incorrect!", ValidationService.ValidationType.Address);
            Customer customer = _customerService.Create(new CustomerInput(AuthService.CurrentUser.Account.Branch, firstName, lastName, birthDate, idNumber, phone, address));
            customer.GetFullDetail();
            Console.WriteLine("CUSTOMER/CREATE/ Regiser Status: [Successfull]");
        }
        public Customer Read()
        {
            string idNumber;
            Customer customer = null;
            do
            {
                idNumber = ValidationService.InputValidation("CUSTOMER / SEARCH / Customer ID Number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
                if (idNumber == "c") break;
                if (_customerService.Read(idNumber) != null)
                {
                    customer = _customerService.Read(idNumber);
                    customer.GetFullDetail();
                }
                else
                {
                    Console.WriteLine("CUSTOMER/SEARCH/ No record found!");
                }
            } while (_customerService.Read(idNumber) == null);
            if (idNumber == "c") return null;
            return customer;
        }
        public void ReadAll(TransactionService transactionService, AccountService accountService)
        {
            const int pad = 15;
            Console.WriteLine($"+{"".PadRight(6, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"| {"#",-4} | {"ID",-pad + 2} | {"FIRST NAME",-pad + 2} | {"LAST NAME",-pad + 2} | {"ID NUMBER",-pad + 2} | {"PHONE",-pad + 2} | {"Total BALANCE",-pad + 2} |");
            Console.ResetColor();
            Console.WriteLine($"+{"".PadRight(6, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
            int counter = 1;
            foreach (var item in _customerService.ReadAll())
            {
                Console.WriteLine($"| {counter,-4} | {item.Id,-pad + 2} | {item.FirstName,-pad + 2} | {item.LastName,-pad + 2} | {item.IdNumber,-pad + 2} | {item.PhoneNumber,-pad + 2} | {transactionService.GetTotalBalance(item, accountService, transactionService),-pad + 2:c} |");
                Console.WriteLine($"+{"".PadRight(6, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+{"".PadRight(pad, '-')}+");
                counter++;
            }
        }
    }
}