using System;
using System.Windows.Forms;

namespace POS
{
    public partial class ProductForm : Form
    {
        private ProductService productService = new ProductService();

        public ProductForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            string name = NameBox.Text.Trim();
            double  purchasePrice = Convert.ToDouble(PurchasePriceBox.Text.Trim());
            Double salePrice = Convert.ToDouble(SalePriceBox.Text.Trim());
            double discount = Convert.ToDouble(DiscountBox.Text.Trim());

            ProductModel product = new ProductModel(name, purchasePrice, salePrice, discount);
            productService.AddProduct(product);
            LoadProducts();
            MessageBox.Show("Product added successfully!");
            ClearInputs();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (ProductDataGrid.SelectedRows.Count == 0)
                return;

            int id = Convert.ToInt32(ProductDataGrid.SelectedRows[0].Cells["ProductID"].Value);
            string name = NameBox.Text.Trim();
            double purchasePrice = 0;
            double salePrice = 0;
            double discount = 0;

            if (PurchasePriceBox.Text.Trim() != "")
                purchasePrice = Convert.ToDouble(PurchasePriceBox.Text.Trim());

            if (SalePriceBox.Text.Trim() != "")
                salePrice = Convert.ToDouble(SalePriceBox.Text.Trim());
            if (DiscountBox.Text.Trim() != "")
                discount = Convert.ToDouble(DiscountBox.Text.Trim());

            bool result = productService.UpdateProduct(id, name, purchasePrice, salePrice, discount);
            if (result)
            {
                LoadProducts();
                MessageBox.Show("Product updated successfully!");
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Failed to update product.");
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (ProductDataGrid.SelectedRows.Count == 0)
                return;

            int id = Convert.ToInt32(ProductDataGrid.SelectedRows[0].Cells["ProductID"].Value);
            bool result = productService.DeleteProduct(id);
            if (result)
            {
                LoadProducts();
                MessageBox.Show("Product deleted successfully!");
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Failed to delete product.");
            }
        }

        private void LoadProducts()
        {
            ProductDataGrid.DataSource = productService.GetAllProducts();
        }

        private void ViewAll_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void ClearInputs()
        {
            NameBox.Text = "";
            PurchasePriceBox.Text = "";
            SalePriceBox.Text = "";
            DiscountBox.Text = "";
        }

        private void btnAdvanceSearchMenu_Click(object sender, EventArgs e)
        {
            ProductAdvanceSearchForm productAdvanceSearchForm = new ProductAdvanceSearchForm();
            productAdvanceSearchForm.ShowDialog();
        }
    }
}
