using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace POS
{
	public partial class ProductAdvanceSearchForm : Form
	{
		private ProductService _productService = new ProductService();

		public ProductAdvanceSearchForm()
		{
			InitializeComponent();
			SetupDataGrid();
		}

		private void SetupDataGrid()
		{
			ProductDataGrid.Columns.Clear();
			ProductDataGrid.Columns.Add("ProductID", "ID");
			ProductDataGrid.Columns.Add("Name", "Name");
			ProductDataGrid.Columns.Add("PurchasePrice", "Purchase Price");
			ProductDataGrid.Columns.Add("SalePrice", "Sale Price");
			ProductDataGrid.Columns.Add("Discount", "Discount");
		}

		private void ShowSearchMessage(int count)
		{
			if (count > 0)
			{
				MessageBox.Show(count + " Product(s) Found!");
			}
			else
			{
				MessageBox.Show("No Products Found!");
			}
		}

		private void ClearInputs()
		{
			txtName.Clear();
			txtPrice.Clear();
			txtMinPrice.Clear();
			txtMaxPrice.Clear();
			txtSubstring.Clear();
		}

		private void btnSearchByName_Click(object sender, EventArgs e)
		{
			string name = txtName.Text.Trim();
			ProductModel p = _productService.FindProductByName(name);

			List<ProductModel> list = new List<ProductModel>();

			if (p != null)
			{
				list.Add(p);
			}

			ShowSearchMessage(list.Count);
			DisplayResults(list);
			ClearInputs();
		}

		private void btnSearchByPrice_Click(object sender, EventArgs e)
		{
			double price = Convert.ToDouble(txtPrice.Text.Trim());
			List<ProductModel> results = _productService.FindProductsByPrice(price);

			ShowSearchMessage(results.Count);
			DisplayResults(results);
			ClearInputs();
		}

		private void btnSearchByPriceRange_Click(object sender, EventArgs e)
		{
			double min = Convert.ToDouble(txtMinPrice.Text.Trim());
			double max = Convert.ToDouble(txtMaxPrice.Text.Trim());

			List<ProductModel> results = _productService.FindProductsByPriceRange(min, max);

			ShowSearchMessage(results.Count);
			DisplayResults(results);
			ClearInputs();
		}

		private void btnSearchBySubstring_Click(object sender, EventArgs e)
		{
			string sub = txtSubstring.Text.Trim();
			List<ProductModel> results = _productService.FindProductsBySubString(sub);

			ShowSearchMessage(results.Count);
			DisplayResults(results);
			ClearInputs();
		}

		private void DisplayResults(List<ProductModel> results)
		{
			ProductDataGrid.Rows.Clear();

			foreach (ProductModel p in results)
			{
				ProductDataGrid.Rows.Add(
					p.GetProductID(),
					p.GetName(),
					p.GetPurchasePrice(),
					p.GetSalePrice(),
					p.GetDiscount()
				);
			}
		}

		private void txtName_TextChanged(object sender, EventArgs e)
		{

		}
	}
}
