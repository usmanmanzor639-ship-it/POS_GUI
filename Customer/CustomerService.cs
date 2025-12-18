using System;
using System.Collections.Generic;

namespace POS
{
    internal class CustomerService
    {
        private CustomerRepoDB dbRepo = new CustomerRepoDB();

        public void AddCustomer(CustomerModel customer)
        {
            dbRepo.Create(customer);
        }

        public CustomerModel FindCustomerByID(int id)
        {
            return dbRepo.FindByID(id);
        }

        public List<CustomerModel> FindCustomerByName(string name)
        {
            return dbRepo.FindByName(name);
        }

        public bool UpdateCustomer(
            int customerID,
            string newName,
            string newPhone,
            int newAge,
            string newAddress
        )
        {
            List<CustomerModel> customers = dbRepo.GetAll();

            for (int i = 0; i < customers.Count; i++)
            {
                if (customers[i].GetCustomerID() == customerID)
                {
                    customers[i].SetName(newName);
                    customers[i].SetPhoneNumber(newPhone);
                    customers[i].SetAge(newAge);
                    customers[i].SetAddress(newAddress);
                    return dbRepo.Update(customerID, customers[i]);
                }
            }
            return false;
        }

        public bool DeleteCustomer(int id)
        {
            return dbRepo.Delete(id);
        }

        public List<CustomerModel> GetAllCustomers()
        {
            return dbRepo.GetAll();
        }

        public List<CustomerModel> FindCustomerByFirstChar(string firstChar)
        {
            return dbRepo.FindByFirstChar(firstChar);
        }

        public CustomerModel FindCustomerByPhoneNumber(string phoneNumber)
        {
            return dbRepo.FindByPhoneNo(phoneNumber);
        }

        public List<CustomerModel> FindCustomerByAddress(string address)
        {
            return dbRepo.FindByAddress(address);
        }

        public List<CustomerModel> FindCustomerByAge(int age)
        {
            return dbRepo.FindByAge(age);
        }
    }
}
