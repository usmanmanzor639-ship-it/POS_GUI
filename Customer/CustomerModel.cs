using System;

namespace POS
{
    internal class CustomerModel
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }

        public CustomerModel(string name, string phoneNumber, int age, string address)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Age = age;
            Address = address;
        }

        public CustomerModel(
            int customerID,
            string name,
            string phoneNumber,
            int age,
            string address
        )
        {
            CustomerID = customerID;
            Name = name;
            PhoneNumber = phoneNumber;
            Age = age;
            Address = address;
        }

        public int GetCustomerID() => CustomerID;

        public string GetName() => Name;

        public string GetPhoneNumber() => PhoneNumber;

        public int GetAge() => Age;

        public string GetAddress() => Address;

        public void SetName(string name) => Name = name;

        public void SetPhoneNumber(string phoneNumber) => PhoneNumber = phoneNumber;

        public void SetAge(int age) => Age = age;

        public void SetAddress(string address) => Address = address;

        public string ToDataString()
        {
            return $"{CustomerID},{Name},{PhoneNumber},{Age},{Address}";
        }

        public override string ToString()
        {
            return $"ID: {CustomerID}, Name: {Name}, Phone: {PhoneNumber}, Age: {Age}, Address: {Address}";
        }
    }
}
