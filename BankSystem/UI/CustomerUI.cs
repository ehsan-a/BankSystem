using BankSystem.Models;
using BankSystem.Models.Input;
using BankSystem.Services;
using BankSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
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
            Console.WriteLine(customer.GetFullDetail());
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
                    Console.WriteLine(customer.GetFullDetail());
                }
                else
                {
                    Console.WriteLine("CUSTOMER/SEARCH/ No record found!");
                }
            } while (_customerService.Read(idNumber) == null);
            if (idNumber == "c") return null;
            return customer;
        }
    }
}