using System;
using System.Windows.Forms;

namespace POS
{
    public partial class CustomerForm : Form
    {
        private CustomerService _customerService = new CustomerService();

        public CustomerForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            string name = NameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string address = AddressBox.Text.Trim();
            int age = Convert.ToInt32(AgeBox.Text.Trim());

            CustomerModel customer = new CustomerModel(name, phone, age, address);
            _customerService.AddCustomer(customer);
            LoadCustomers();
            MessageBox.Show("Customer added successfully!");
            ClearInputs();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(CustomerDataGrid.SelectedRows[0].Cells["CustomerID"].Value);
            string name = NameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string address = AddressBox.Text.Trim();
            int age = 0;
            if (AgeBox.Text.Trim() != "")
                age = Convert.ToInt32(AgeBox.Text.Trim());

            _customerService.UpdateCustomer(id, name, phone, age, address);
            LoadCustomers();
            MessageBox.Show("Customer updated successfully!");
            ClearInputs();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(CustomerDataGrid.SelectedRows[0].Cells["CustomerID"].Value);
            _customerService.DeleteCustomer(id);
            LoadCustomers();
            MessageBox.Show("Customer deleted successfully!");
        }

        private void ClearInputs()
        {
            NameBox.Text = "";
            PhoneBox.Text = "";
            AgeBox.Text = "";
            AddressBox.Text = "";
        }

        private void LoadCustomers()
        {
            CustomerDataGrid.DataSource = _customerService.GetAllCustomers();
        }

        private void View_All(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void AdvanceSearchButton_Click(object sender, EventArgs e)
        {
            CustomerAdvanceSearchForm searchForm = new CustomerAdvanceSearchForm();
            searchForm.ShowDialog();
        }
    }
}
