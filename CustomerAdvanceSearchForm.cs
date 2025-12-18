using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace POS
{
	public partial class CustomerAdvanceSearchForm : Form
	{
		private CustomerService _customerService = new CustomerService();

		public CustomerAdvanceSearchForm()
		{
			InitializeComponent();
			SetupDataGrid();
		}

		private void SetupDataGrid()
		{
			CustomerDataGrid.Columns.Clear();
			CustomerDataGrid.Columns.Add("CustomerID", "ID");
			CustomerDataGrid.Columns.Add("Name", "Name");
			CustomerDataGrid.Columns.Add("PhoneNumber", "Phone");
			CustomerDataGrid.Columns.Add("Age", "Age");
			CustomerDataGrid.Columns.Add("Address", "Address");
		}

		private void btnSearchByName_Click(object sender, EventArgs e)
		{
			string name = txtName.Text.Trim();
			List<CustomerModel> results = _customerService.FindCustomerByName(name);
			ShowSearchMessage(results.Count);
			DisplayResults(results);
			ClearInputs();
		}

		private void btnSearchByPhone_Click(object sender, EventArgs e)
		{
			string phone = txtPhone.Text.Trim();
			CustomerModel c = _customerService.FindCustomerByPhoneNumber(phone);

			List<CustomerModel> list = new List<CustomerModel>();

			if (c != null)
			{
				list.Add(c);
			}

			ShowSearchMessage(list.Count);
			DisplayResults(list);
			ClearInputs();
		}

		private void btnSearchByAge_Click(object sender, EventArgs e)
		{
			int age = Convert.ToInt32(txtAge.Text.Trim());
			List<CustomerModel> results = _customerService.FindCustomerByAge(age);
			ShowSearchMessage(results.Count);
			DisplayResults(results);
			ClearInputs();
		}

		private void btnSearchByAddress_Click(object sender, EventArgs e)
		{
			string address = txtAddress.Text.Trim();
			List<CustomerModel> results = _customerService.FindCustomerByAddress(address);
			ShowSearchMessage(results.Count);
			DisplayResults(results);
			ClearInputs();
		}

		private void btnSearchByFirstChar_Click(object sender, EventArgs e)
		{
			string firstChar = txtFirstChar.Text.Trim();
			List<CustomerModel> results = _customerService.FindCustomerByFirstChar(firstChar);
			ShowSearchMessage(results.Count);
			DisplayResults(results);
			ClearInputs();
		}

		private void DisplayResults(List<CustomerModel> results)
		{
			CustomerDataGrid.Rows.Clear();

			foreach (CustomerModel c in results)
			{
				CustomerDataGrid.Rows.Add(
					c.GetCustomerID(),
					c.GetName(),
					c.GetPhoneNumber(),
					c.GetAge(),
					c.GetAddress()
				);
			}
		}

		private void ShowSearchMessage(int count)
		{
			if (count > 0)
			{
				MessageBox.Show("Search successful! Records found: " + count);
			}
			else
			{
				MessageBox.Show("No matching records found.");
			}
		}

		private void ClearInputs()
		{
			txtName.Text = "";
			txtPhone.Text = "";
			txtAge.Text = "";
			txtAddress.Text = "";
			txtFirstChar.Text = "";
		}

		private void txtName_TextChanged(object sender, EventArgs e)
		{

		}
	}
}
