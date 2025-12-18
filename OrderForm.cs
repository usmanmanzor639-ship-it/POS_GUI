using POS;
using System;
using System.Windows.Forms;

namespace POS
{
	public partial class OrderForm : Form
	{
		private CustomerRepoDB _customerRepo = new CustomerRepoDB();
		private ProductRepoDB _productRepo = new ProductRepoDB();
		private OrderService _orderService = new OrderService();

		private OrderModel currentOrder;
		private double totalAmount = 0;

		public OrderForm()
		{
			InitializeComponent();
			LoadCustomers();
			LoadProducts();
			SetupOrderItemsGrid();
		}

		private void LoadCustomers()
		{
			CustomerDataGrid.DataSource = _customerRepo.GetAll();
		}

		private void LoadProducts()
		{
			ProductDataGrid.DataSource = _productRepo.GetAll();
		}

		private void SetupOrderItemsGrid()
		{
			OrderItemsGrid.Columns.Clear();
			OrderItemsGrid.Columns.Add("ProductName", "Product Name");
			OrderItemsGrid.Columns.Add("Quantity", "Quantity");
			OrderItemsGrid.Columns.Add("Subtotal", "Subtotal $");
		}

		private void btnAddOrder_Click(object sender, EventArgs e)
		{
			if (CustomerDataGrid.SelectedRows.Count == 0 || ProductDataGrid.SelectedRows.Count == 0)
			{
				MessageBox.Show("Select a customer and a product.");
				return;
			}

			int quantity = Convert.ToInt32(txtQuantity.Text.Trim());

			DataGridViewRow customerRow = CustomerDataGrid.SelectedRows[0];
			if (currentOrder == null)
			{
				string name = customerRow.Cells["Name"].Value.ToString();
				string phone = customerRow.Cells["PhoneNumber"].Value.ToString();
				int age = Convert.ToInt32(customerRow.Cells["Age"].Value);
				string address = customerRow.Cells["Address"].Value.ToString();
				currentOrder = new OrderModel(name, phone, age, address);
			}

			DataGridViewRow productRow = ProductDataGrid.SelectedRows[0];
			string productName = productRow.Cells["Name"].Value.ToString();
			double price = Convert.ToDouble(productRow.Cells["SalePrice"].Value);
			double discount = Convert.ToDouble(productRow.Cells["Discount"].Value);

			OrderItemModel item = new OrderItemModel(productName, price, discount, quantity);
			currentOrder.AddItems(item);

			double subtotal = item.GetSubtotal();
			totalAmount += subtotal;

			OrderItemsGrid.Rows.Add(productName, quantity, subtotal.ToString());
			txtQuantity.Clear();
		}

		private void btnAddCustomer_Click(object sender, EventArgs e)
		{
			string name = NewCustomerNameBox.Text.Trim();
			string phone = NewCustomerPhoneBox.Text.Trim();
			int age = Convert.ToInt32(NewCustomerAgeBox.Text.Trim());
			string address = NewCustomerAddressBox.Text.Trim();

			CustomerModel newCustomer = new CustomerModel(name, phone, age, address);
			_customerRepo.Create(newCustomer);

			LoadCustomers();
			ClearInputs();

			foreach (DataGridViewRow row in CustomerDataGrid.Rows)
			{
				if (row.Cells["PhoneNumber"].Value.ToString() == phone)
				{
					row.Selected = true;
					CustomerDataGrid.CurrentCell = row.Cells["Name"];
					break;
				}
			}

			MessageBox.Show("Customer added successfully!");
		}

		private void btnShowTotal_Click(object sender, EventArgs e)
		{
			if (currentOrder != null && currentOrder.OrderList.Count > 0)
				MessageBox.Show("Total Bill: " + totalAmount.ToString("C2"));
		}

		private void btnSumbitOrder_Click(object sender, EventArgs e)
		{
			if (currentOrder == null || currentOrder.OrderList.Count == 0)
			{
				MessageBox.Show("No items added to the order.");
				return;
			}

			_orderService.CreateNewOrder(currentOrder);

			currentOrder = null;
			totalAmount = 0;
			OrderItemsGrid.Rows.Clear();
			txtQuantity.Clear();

			MessageBox.Show("Order submitted successfully!");
		}

		private void ClearInputs()
		{
			NewCustomerNameBox.Text = "";
			NewCustomerPhoneBox.Text = "";
			NewCustomerAgeBox.Text = "";
			NewCustomerAddressBox.Text = "";
		}

		private void NewCustomerNameBox_TextChanged(object sender, EventArgs e)
		{

		}
	}
}
