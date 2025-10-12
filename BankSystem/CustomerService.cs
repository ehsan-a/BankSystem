using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class CustomerService : IService<Customer>
    {
        public Customer Create(Bank bank)
        {
            string idNumber = ValidationService.InputValidation("CUSTOMER/CREATE/ ID Number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
            if (idNumber == "c") return null;
            if (bank.GetCustomerByIdNumber(idNumber) != null)
            {
                Console.WriteLine("Customer AvailAble!");
                Console.WriteLine(bank.GetCustomerByIdNumber(idNumber).GetDetail());
                return null;
            }
            else
            {
                string firstName = ValidationService.InputValidation("CUSTOMER/CREATE/ First Name: ", "Error : input is incorrect!", ValidationService.ValidationType.Name);
                string lastName = ValidationService.InputValidation("CUSTOMER/CREATE/ Last Name: ", "Error : input is incorrect!", ValidationService.ValidationType.Name);
                string phone = ValidationService.InputValidation("CUSTOMER/CREATE/ Phone Number: ", "Error : input is incorrect!", ValidationService.ValidationType.PhoneNumber);
                DateTime birthDate = Convert.ToDateTime(ValidationService.InputValidation("CUSTOMER/CREATE/ BirthDate: ", "Error : input is incorrect!", ValidationService.ValidationType.Date));
                string address = ValidationService.InputValidation("CUSTOMER/CREATE/ Address: ", "Error : input is incorrect!", ValidationService.ValidationType.Address);
                Customer customer = new Customer(AuthService.CurrentUser.Account.Branch, firstName, lastName, birthDate, idNumber, phone, address);
                Console.WriteLine(customer.GetFullDetail());
                bank.AddCustomer(customer);
                Console.WriteLine("CUSTOMER/CREATE/ Regiser Status: [Successfull]");
                return customer;
            }
        }
        public Customer Read(Bank bank)
        {
            string idNumber;
            Customer customer = null;
            do
            {
                idNumber = ValidationService.InputValidation("CUSTOMER / SEARCH / Customer ID Number [c - Cancel]: ", "Error : input is incorrect!", ValidationService.ValidationType.IdNUmber);
                if (idNumber == "c") break;
                if (bank.GetCustomerByIdNumber(idNumber) != null)
                {
                    customer = bank.GetCustomerByIdNumber(idNumber);
                    Console.WriteLine(customer.GetFullDetail());
                }
                else
                {
                    Console.WriteLine("CUSTOMER/SEARCH/ No record found!");
                }
            } while (bank.GetCustomerByIdNumber(idNumber) == null);
            if (idNumber == "c") return null;
            return customer;
        }
        public IEnumerable<Customer> ReadAll(Bank bank)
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