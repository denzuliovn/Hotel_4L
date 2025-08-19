using BusinessObjects.Entities;
using Repositories;
using System.Collections.Generic;

namespace Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public List<Customer> GetCustomers() => _customerRepository.GetCustomers();
        public Customer GetCustomerById(string id) => _customerRepository.GetCustomerById(id);
        public void SaveCustomer(Customer customer) => _customerRepository.SaveCustomer(customer);
        public void UpdateCustomer(Customer customer) => _customerRepository.UpdateCustomer(customer);
        public void DeleteCustomer(Customer customer) => _customerRepository.DeleteCustomer(customer);
    }
}