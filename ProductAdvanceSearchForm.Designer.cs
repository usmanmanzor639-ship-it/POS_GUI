namespace POS
{
    partial class ProductAdvanceSearchForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			ProductDataGrid = new DataGridView();
			label1 = new Label();
			txtName = new TextBox();
			btnSearchByName = new Button();
			txtPrice = new TextBox();
			btnSearchByPrice = new Button();
			txtSubstring = new TextBox();
			btnSearchBySubstring = new Button();
			txtMinPrice = new TextBox();
			btnSearchByPriceRange = new Button();
			txtMaxPrice = new TextBox();
			label2 = new Label();
			Min = new Label();
			((System.ComponentModel.ISupportInitialize)ProductDataGrid).BeginInit();
			SuspendLayout();
			// 
			// ProductDataGrid
			// 
			ProductDataGrid.AllowUserToAddRows = false;
			ProductDataGrid.AllowUserToDeleteRows = false;
			ProductDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			ProductDataGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
			ProductDataGrid.BackgroundColor = SystemColors.Control;
			ProductDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			ProductDataGrid.Location = new Point(561, 192);
			ProductDataGrid.Name = "ProductDataGrid";
			ProductDataGrid.RowHeadersWidth = 62;
			ProductDataGrid.Size = new Size(758, 479);
			ProductDataGrid.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.BackColor = Color.SlateGray;
			label1.Font = new Font("", 30F);
			label1.ForeColor = Color.Cornsilk;
			label1.Location = new Point(219, 36);
			label1.Name = "label1";
			label1.Size = new Size(996, 74);
			label1.TabIndex = 1;
			label1.Text = "Product Advance Search Menu";
			// 
			// txtName
			// 
			txtName.Location = new Point(141, 213);
			txtName.Name = "txtName";
			txtName.Size = new Size(278, 31);
			txtName.TabIndex = 2;
			txtName.TextChanged += txtName_TextChanged;
			// 
			// btnSearchByName
			// 
			btnSearchByName.BackColor = Color.Linen;
			btnSearchByName.Location = new Point(172, 261);
			btnSearchByName.Name = "btnSearchByName";
			btnSearchByName.Size = new Size(187, 34);
			btnSearchByName.TabIndex = 3;
			btnSearchByName.Text = "Search By Name";
			btnSearchByName.UseVisualStyleBackColor = false;
			btnSearchByName.Click += btnSearchByName_Click;
			// 
			// txtPrice
			// 
			txtPrice.Location = new Point(141, 317);
			txtPrice.Name = "txtPrice";
			txtPrice.Size = new Size(278, 31);
			txtPrice.TabIndex = 2;
			// 
			// btnSearchByPrice
			// 
			btnSearchByPrice.BackColor = Color.Linen;
			btnSearchByPrice.Location = new Point(172, 364);
			btnSearchByPrice.Name = "btnSearchByPrice";
			btnSearchByPrice.Size = new Size(187, 34);
			btnSearchByPrice.TabIndex = 3;
			btnSearchByPrice.Text = "Search By Price";
			btnSearchByPrice.UseVisualStyleBackColor = false;
			btnSearchByPrice.Click += btnSearchByPrice_Click;
			// 
			// txtSubstring
			// 
			txtSubstring.Location = new Point(141, 426);
			txtSubstring.Name = "txtSubstring";
			txtSubstring.Size = new Size(278, 31);
			txtSubstring.TabIndex = 2;
			// 
			// btnSearchBySubstring
			// 
			btnSearchBySubstring.BackColor = Color.Linen;
			btnSearchBySubstring.Location = new Point(172, 474);
			btnSearchBySubstring.Name = "btnSearchBySubstring";
			btnSearchBySubstring.Size = new Size(187, 34);
			btnSearchBySubstring.TabIndex = 3;
			btnSearchBySubstring.Text = "Search By Substring";
			btnSearchBySubstring.UseVisualStyleBackColor = false;
			btnSearchBySubstring.Click += btnSearchBySubstring_Click;
			// 
			// txtMinPrice
			// 
			txtMinPrice.Location = new Point(136, 532);
			txtMinPrice.Name = "txtMinPrice";
			txtMinPrice.Size = new Size(109, 31);
			txtMinPrice.TabIndex = 2;
			// 
			// btnSearchByPriceRange
			// 
			btnSearchByPriceRange.BackColor = Color.Linen;
			btnSearchByPriceRange.Location = new Point(156, 590);
			btnSearchByPriceRange.Name = "btnSearchByPriceRange";
			btnSearchByPriceRange.Size = new Size(216, 34);
			btnSearchByPriceRange.TabIndex = 3;
			btnSearchByPriceRange.Text = "Search By Price Range";
			btnSearchByPriceRange.UseVisualStyleBackColor = false;
			btnSearchByPriceRange.Click += btnSearchByPriceRange_Click;
			// 
			// txtMaxPrice
			// 
			txtMaxPrice.Location = new Point(321, 532);
			txtMaxPrice.Name = "txtMaxPrice";
			txtMaxPrice.Size = new Size(109, 31);
			txtMaxPrice.TabIndex = 2;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 12F);
			label2.Location = new Point(262, 532);
			label2.Name = "label2";
			label2.Size = new Size(59, 32);
			label2.TabIndex = 4;
			label2.Text = "Max";
			// 
			// Min
			// 
			Min.AutoSize = true;
			Min.Font = new Font("Segoe UI", 12F);
			Min.Location = new Point(74, 532);
			Min.Name = "Min";
			Min.Size = new Size(56, 32);
			Min.TabIndex = 4;
			Min.Text = "Min";
			// 
			// ProductAdvanceSearchForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.SlateGray;
			ClientSize = new Size(1351, 715);
			Controls.Add(Min);
			Controls.Add(label2);
			Controls.Add(btnSearchByPriceRange);
			Controls.Add(btnSearchBySubstring);
			Controls.Add(btnSearchByPrice);
			Controls.Add(txtMaxPrice);
			Controls.Add(btnSearchByName);
			Controls.Add(txtMinPrice);
			Controls.Add(txtSubstring);
			Controls.Add(txtPrice);
			Controls.Add(txtName);
			Controls.Add(label1);
			Controls.Add(ProductDataGrid);
			ForeColor = Color.DarkSlateGray;
			Name = "ProductAdvanceSearchForm";
			Text = "ProductAdvanceSearch";
			((System.ComponentModel.ISupportInitialize)ProductDataGrid).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private DataGridView ProductDataGrid;
        private Label label1;
        private TextBox txtName;
        private Button btnSearchByName;
        private TextBox txtPrice;
        private Button btnSearchByPrice;
        private TextBox txtSubstring;
        private Button btnSearchBySubstring;
        private TextBox txtMinPrice;
        private Button btnSearchByPriceRange;
        private TextBox txtMaxPrice;
        private Label label2;
        private Label Min;
    }
}