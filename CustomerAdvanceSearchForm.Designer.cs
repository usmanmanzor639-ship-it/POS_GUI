namespace POS
{
    partial class CustomerAdvanceSearchForm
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
			label2 = new Label();
			btnSearchByName = new Button();
			txtName = new TextBox();
			txtPhone = new TextBox();
			btnSearchByPhone = new Button();
			txtAge = new TextBox();
			btnSearchByAge = new Button();
			txtFirstChar = new TextBox();
			btnSearchByFirstChar = new Button();
			txtAddress = new TextBox();
			btnSearchByAddress = new Button();
			((System.ComponentModel.ISupportInitialize)CustomerDataGrid).BeginInit();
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
			CustomerDataGrid.Location = new Point(497, 191);
			CustomerDataGrid.Name = "CustomerDataGrid";
			CustomerDataGrid.RowHeadersWidth = 62;
			CustomerDataGrid.Size = new Size(836, 548);
			CustomerDataGrid.TabIndex = 2;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("", 30F);
			label2.ForeColor = Color.Cornsilk;
			label2.Location = new Point(211, 41);
			label2.Name = "label2";
			label2.Size = new Size(1026, 74);
			label2.TabIndex = 1;
			label2.Text = "Customer Advance Search Menu";
			// 
			// btnSearchByName
			// 
			btnSearchByName.BackColor = Color.Linen;
			btnSearchByName.Location = new Point(130, 241);
			btnSearchByName.Name = "btnSearchByName";
			btnSearchByName.Size = new Size(198, 34);
			btnSearchByName.TabIndex = 3;
			btnSearchByName.Text = "Search By Name";
			btnSearchByName.UseVisualStyleBackColor = false;
			btnSearchByName.Click += btnSearchByName_Click;
			// 
			// txtName
			// 
			txtName.Location = new Point(71, 191);
			txtName.Name = "txtName";
			txtName.Size = new Size(336, 31);
			txtName.TabIndex = 0;
			txtName.TextChanged += txtName_TextChanged;
			// 
			// txtPhone
			// 
			txtPhone.Location = new Point(71, 295);
			txtPhone.Name = "txtPhone";
			txtPhone.Size = new Size(336, 31);
			txtPhone.TabIndex = 0;
			// 
			// btnSearchByPhone
			// 
			btnSearchByPhone.BackColor = Color.Linen;
			btnSearchByPhone.Location = new Point(130, 345);
			btnSearchByPhone.Name = "btnSearchByPhone";
			btnSearchByPhone.Size = new Size(198, 34);
			btnSearchByPhone.TabIndex = 3;
			btnSearchByPhone.Text = "Search By Phone";
			btnSearchByPhone.UseVisualStyleBackColor = false;
			btnSearchByPhone.Click += btnSearchByPhone_Click;
			// 
			// txtAge
			// 
			txtAge.Location = new Point(71, 405);
			txtAge.Name = "txtAge";
			txtAge.Size = new Size(336, 31);
			txtAge.TabIndex = 0;
			// 
			// btnSearchByAge
			// 
			btnSearchByAge.BackColor = Color.Linen;
			btnSearchByAge.Location = new Point(130, 455);
			btnSearchByAge.Name = "btnSearchByAge";
			btnSearchByAge.Size = new Size(198, 34);
			btnSearchByAge.TabIndex = 3;
			btnSearchByAge.Text = "Search By Age";
			btnSearchByAge.UseVisualStyleBackColor = false;
			btnSearchByAge.Click += btnSearchByAge_Click;
			// 
			// txtFirstChar
			// 
			txtFirstChar.Location = new Point(71, 642);
			txtFirstChar.Name = "txtFirstChar";
			txtFirstChar.Size = new Size(336, 31);
			txtFirstChar.TabIndex = 0;
			// 
			// btnSearchByFirstChar
			// 
			btnSearchByFirstChar.BackColor = Color.Linen;
			btnSearchByFirstChar.Location = new Point(130, 692);
			btnSearchByFirstChar.Name = "btnSearchByFirstChar";
			btnSearchByFirstChar.Size = new Size(198, 34);
			btnSearchByFirstChar.TabIndex = 3;
			btnSearchByFirstChar.Text = "Search By FirstChar";
			btnSearchByFirstChar.UseVisualStyleBackColor = false;
			btnSearchByFirstChar.Click += btnSearchByFirstChar_Click;
			// 
			// txtAddress
			// 
			txtAddress.Location = new Point(71, 532);
			txtAddress.Name = "txtAddress";
			txtAddress.Size = new Size(336, 31);
			txtAddress.TabIndex = 0;
			// 
			// btnSearchByAddress
			// 
			btnSearchByAddress.BackColor = Color.Linen;
			btnSearchByAddress.Location = new Point(130, 582);
			btnSearchByAddress.Name = "btnSearchByAddress";
			btnSearchByAddress.Size = new Size(198, 34);
			btnSearchByAddress.TabIndex = 3;
			btnSearchByAddress.Text = "Search By Address";
			btnSearchByAddress.UseVisualStyleBackColor = false;
			btnSearchByAddress.Click += btnSearchByAddress_Click;
			// 
			// CustomerAdvanceSearchForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.SlateGray;
			ClientSize = new Size(1366, 763);
			Controls.Add(btnSearchByAddress);
			Controls.Add(btnSearchByFirstChar);
			Controls.Add(btnSearchByAge);
			Controls.Add(btnSearchByPhone);
			Controls.Add(btnSearchByName);
			Controls.Add(CustomerDataGrid);
			Controls.Add(label2);
			Controls.Add(txtAddress);
			Controls.Add(txtFirstChar);
			Controls.Add(txtAge);
			Controls.Add(txtPhone);
			Controls.Add(txtName);
			ForeColor = Color.DarkSlateGray;
			Name = "CustomerAdvanceSearchForm";
			Text = "CustomerAdvanceSearch";
			((System.ComponentModel.ISupportInitialize)CustomerDataGrid).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox textBox1;
        private Label label1;
        private DataGridView CustomerDataGrid;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private TextBox txtName;
        private Button btnSearchByName;
        private TextBox txtPhone;
        private Button btnSearchByPhone;
        private TextBox txtAge;
        private Button btnSearchByAge;
        private TextBox txtFirstChar;
        private Button btnSearchByFirstChar;
        private TextBox txtAddress;
        private Button btnSearchByAddress;
        private TextBox textBox3;
        private TextBox textBox6;
    }
}