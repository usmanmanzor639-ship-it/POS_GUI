namespace POS
{
    partial class OrderForm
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
			CustomerDataGrid = new DataGridView();
			ProductDataGrid = new DataGridView();
			label1 = new Label();
			button1 = new Button();
			label4 = new Label();
			txtQuantity = new TextBox();
			button2 = new Button();
			button3 = new Button();
			OrderItemsGrid = new DataGridView();
			NewCustomerNameBox = new TextBox();
			label2 = new Label();
			NewCustomerPhoneBox = new TextBox();
			label3 = new Label();
			NewCustomerAgeBox = new TextBox();
			NewCustomerAddressBox = new TextBox();
			label5 = new Label();
			label6 = new Label();
			btnAddCustomer = new Button();
			((System.ComponentModel.ISupportInitialize)CustomerDataGrid).BeginInit();
			((System.ComponentModel.ISupportInitialize)ProductDataGrid).BeginInit();
			((System.ComponentModel.ISupportInitialize)OrderItemsGrid).BeginInit();
			SuspendLayout();
			// 
			// CustomerDataGrid
			// 
			CustomerDataGrid.AllowUserToAddRows = false;
			CustomerDataGrid.AllowUserToDeleteRows = false;
			CustomerDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			CustomerDataGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
			CustomerDataGrid.BackgroundColor = SystemColors.Control;
			CustomerDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			CustomerDataGrid.Location = new Point(40, 437);
			CustomerDataGrid.Name = "CustomerDataGrid";
			CustomerDataGrid.RowHeadersWidth = 62;
			CustomerDataGrid.Size = new Size(690, 353);
			CustomerDataGrid.TabIndex = 0;
			// 
			// ProductDataGrid
			// 
			ProductDataGrid.AllowUserToAddRows = false;
			ProductDataGrid.AllowUserToDeleteRows = false;
			ProductDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			ProductDataGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
			ProductDataGrid.BackgroundColor = SystemColors.Control;
			ProductDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			ProductDataGrid.Location = new Point(823, 437);
			ProductDataGrid.Name = "ProductDataGrid";
			ProductDataGrid.RowHeadersWidth = 62;
			ProductDataGrid.Size = new Size(621, 353);
			ProductDataGrid.TabIndex = 1;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Microsoft Sans Serif", 33F);
			label1.ForeColor = Color.Cornsilk;
			label1.Location = new Point(478, 28);
			label1.Name = "label1";
			label1.Size = new Size(385, 75);
			label1.TabIndex = 2;
			label1.Text = "Order Menu";
			// 
			// button1
			// 
			button1.BackColor = Color.Linen;
			button1.Location = new Point(735, 294);
			button1.Name = "button1";
			button1.Size = new Size(90, 34);
			button1.TabIndex = 4;
			button1.Text = "Add";
			button1.UseVisualStyleBackColor = false;
			button1.Click += btnAddOrder_Click;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(617, 229);
			label4.Name = "label4";
			label4.Size = new Size(80, 25);
			label4.TabIndex = 5;
			label4.Text = "Quantity";
			// 
			// txtQuantity
			// 
			txtQuantity.Location = new Point(703, 223);
			txtQuantity.Name = "txtQuantity";
			txtQuantity.Size = new Size(260, 31);
			txtQuantity.TabIndex = 3;
			// 
			// button2
			// 
			button2.BackColor = Color.Linen;
			button2.Location = new Point(831, 294);
			button2.Name = "button2";
			button2.Size = new Size(96, 34);
			button2.TabIndex = 4;
			button2.Text = "Submit";
			button2.UseVisualStyleBackColor = false;
			button2.Click += btnSumbitOrder_Click;
			// 
			// button3
			// 
			button3.BackColor = Color.Linen;
			button3.Location = new Point(761, 334);
			button3.Name = "button3";
			button3.Size = new Size(126, 34);
			button3.TabIndex = 4;
			button3.Text = "Total Bill";
			button3.UseVisualStyleBackColor = false;
			button3.Click += btnShowTotal_Click;
			// 
			// OrderItemsGrid
			// 
			OrderItemsGrid.AllowUserToAddRows = false;
			OrderItemsGrid.AllowUserToDeleteRows = false;
			OrderItemsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			OrderItemsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
			OrderItemsGrid.BackgroundColor = SystemColors.Control;
			OrderItemsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			OrderItemsGrid.Location = new Point(989, 186);
			OrderItemsGrid.Name = "OrderItemsGrid";
			OrderItemsGrid.ReadOnly = true;
			OrderItemsGrid.RowHeadersWidth = 62;
			OrderItemsGrid.Size = new Size(455, 225);
			OrderItemsGrid.TabIndex = 6;
			// 
			// NewCustomerNameBox
			// 
			NewCustomerNameBox.Location = new Point(256, 180);
			NewCustomerNameBox.Name = "NewCustomerNameBox";
			NewCustomerNameBox.Size = new Size(260, 31);
			NewCustomerNameBox.TabIndex = 3;
			NewCustomerNameBox.TextChanged += NewCustomerNameBox_TextChanged;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(54, 186);
			label2.Name = "label2";
			label2.Size = new Size(178, 25);
			label2.TabIndex = 5;
			label2.Text = "NewCustomer_Name";
			// 
			// NewCustomerPhoneBox
			// 
			NewCustomerPhoneBox.Location = new Point(256, 223);
			NewCustomerPhoneBox.Name = "NewCustomerPhoneBox";
			NewCustomerPhoneBox.Size = new Size(260, 31);
			NewCustomerPhoneBox.TabIndex = 3;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(54, 229);
			label3.Name = "label3";
			label3.Size = new Size(181, 25);
			label3.TabIndex = 5;
			label3.Text = "NewCustomer_Phone";
			// 
			// NewCustomerAgeBox
			// 
			NewCustomerAgeBox.Location = new Point(256, 269);
			NewCustomerAgeBox.Name = "NewCustomerAgeBox";
			NewCustomerAgeBox.Size = new Size(260, 31);
			NewCustomerAgeBox.TabIndex = 3;
			// 
			// NewCustomerAddressBox
			// 
			NewCustomerAddressBox.Location = new Point(256, 312);
			NewCustomerAddressBox.Name = "NewCustomerAddressBox";
			NewCustomerAddressBox.Size = new Size(260, 31);
			NewCustomerAddressBox.TabIndex = 3;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(54, 275);
			label5.Name = "label5";
			label5.Size = new Size(163, 25);
			label5.TabIndex = 5;
			label5.Text = "NewCustomer_Age";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(54, 318);
			label6.Name = "label6";
			label6.Size = new Size(196, 25);
			label6.TabIndex = 5;
			label6.Text = "NewCustomer_Address";
			// 
			// btnAddCustomer
			// 
			btnAddCustomer.BackColor = SystemColors.ScrollBar;
			btnAddCustomer.Location = new Point(272, 360);
			btnAddCustomer.Name = "btnAddCustomer";
			btnAddCustomer.Size = new Size(214, 51);
			btnAddCustomer.TabIndex = 4;
			btnAddCustomer.Text = "Add New Customer";
			btnAddCustomer.UseVisualStyleBackColor = false;
			btnAddCustomer.Click += btnAddCustomer_Click;
			// 
			// OrderForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.SlateGray;
			ClientSize = new Size(1561, 835);
			Controls.Add(OrderItemsGrid);
			Controls.Add(label6);
			Controls.Add(label3);
			Controls.Add(label5);
			Controls.Add(label2);
			Controls.Add(label4);
			Controls.Add(NewCustomerAddressBox);
			Controls.Add(NewCustomerPhoneBox);
			Controls.Add(NewCustomerAgeBox);
			Controls.Add(NewCustomerNameBox);
			Controls.Add(txtQuantity);
			Controls.Add(button2);
			Controls.Add(button3);
			Controls.Add(btnAddCustomer);
			Controls.Add(button1);
			Controls.Add(label1);
			Controls.Add(ProductDataGrid);
			Controls.Add(CustomerDataGrid);
			ForeColor = Color.DarkSlateGray;
			Name = "OrderForm";
			Text = "OrderForm";
			((System.ComponentModel.ISupportInitialize)CustomerDataGrid).EndInit();
			((System.ComponentModel.ISupportInitialize)ProductDataGrid).EndInit();
			((System.ComponentModel.ISupportInitialize)OrderItemsGrid).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private DataGridView CustomerDataGrid;
        private DataGridView ProductDataGrid;
        private Label label1;
        private Button button1;
        private Label label4;
        private TextBox txtQuantity;
        private Button button2;
        private Button button3;
        private DataGridView OrderItemsGrid;
        private TextBox NewCustomerNameBox;
        private Label label2;
        private TextBox NewCustomerPhoneBox;
        private Label label3;
        private TextBox NewCustomerAgeBox;
        private TextBox NewCustomerAddressBox;
        private Label label5;
        private Label label6;
        private Button btnAddCustomer;
    }
}