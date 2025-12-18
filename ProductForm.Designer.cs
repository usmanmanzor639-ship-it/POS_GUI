namespace POS
{
    partial class ProductForm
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
            button1 = new Button();
            label1 = new Label();
            NameBox = new TextBox();
            label2 = new Label();
            PurchasePriceBox = new TextBox();
            label3 = new Label();
            SalePriceBox = new TextBox();
            label4 = new Label();
            DiscountBox = new TextBox();
            label5 = new Label();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            btnAdvanceSearchMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)ProductDataGrid).BeginInit();
            SuspendLayout();
            // 
            // ProductDataGrid
            // 
            ProductDataGrid.AllowUserToAddRows = false;
            ProductDataGrid.AllowUserToDeleteRows = false;
            ProductDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ProductDataGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            ProductDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProductDataGrid.Location = new Point(586, 217);
            ProductDataGrid.Name = "ProductDataGrid";
            ProductDataGrid.RowHeadersWidth = 62;
            ProductDataGrid.Size = new Size(794, 439);
            ProductDataGrid.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Linen;
            button1.ForeColor = Color.DarkSlateGray;
            button1.Location = new Point(232, 455);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 1;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = false;
            button1.Click += Add_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.SlateGray;
            label1.Font = new Font("", 33F);
            label1.ForeColor = Color.Cornsilk;
            label1.Location = new Point(415, 52);
            label1.Name = "label1";
            label1.Size = new Size(538, 81);
            label1.TabIndex = 2;
            label1.Text = "Product Menu";
            // 
            // NameBox
            // 
            NameBox.Location = new Point(222, 220);
            NameBox.Name = "NameBox";
            NameBox.Size = new Size(282, 31);
            NameBox.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(45, 217);
            label2.Name = "label2";
            label2.Size = new Size(78, 32);
            label2.TabIndex = 2;
            label2.Text = "Name";
            // 
            // PurchasePriceBox
            // 
            PurchasePriceBox.Location = new Point(222, 271);
            PurchasePriceBox.Name = "PurchasePriceBox";
            PurchasePriceBox.Size = new Size(282, 31);
            PurchasePriceBox.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(45, 271);
            label3.Name = "label3";
            label3.Size = new Size(160, 32);
            label3.TabIndex = 2;
            label3.Text = "PurchasePrice";
            // 
            // SalePriceBox
            // 
            SalePriceBox.Location = new Point(222, 325);
            SalePriceBox.Name = "SalePriceBox";
            SalePriceBox.Size = new Size(282, 31);
            SalePriceBox.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(45, 328);
            label4.Name = "label4";
            label4.Size = new Size(109, 32);
            label4.TabIndex = 2;
            label4.Text = "SalePrice";
            // 
            // DiscountBox
            // 
            DiscountBox.Location = new Point(222, 382);
            DiscountBox.Name = "DiscountBox";
            DiscountBox.Size = new Size(282, 31);
            DiscountBox.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(45, 382);
            label5.Name = "label5";
            label5.Size = new Size(108, 32);
            label5.TabIndex = 2;
            label5.Text = "Discount";
            // 
            // button2
            // 
            button2.BackColor = Color.Linen;
            button2.ForeColor = Color.DarkSlateGray;
            button2.Location = new Point(352, 455);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 1;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = false;
            button2.Click += Update_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Linen;
            button3.ForeColor = Color.DarkSlateGray;
            button3.Location = new Point(352, 495);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 1;
            button3.Text = "View All";
            button3.UseVisualStyleBackColor = false;
            button3.Click += ViewAll_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Linen;
            button4.ForeColor = Color.DarkSlateGray;
            button4.Location = new Point(232, 495);
            button4.Name = "button4";
            button4.Size = new Size(112, 34);
            button4.TabIndex = 1;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = false;
            button4.Click += Delete_Click;
            // 
            // btnAdvanceSearchMenu
            // 
            btnAdvanceSearchMenu.BackColor = SystemColors.ButtonShadow;
            btnAdvanceSearchMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdvanceSearchMenu.ForeColor = Color.Transparent;
            btnAdvanceSearchMenu.Location = new Point(176, 590);
            btnAdvanceSearchMenu.Name = "btnAdvanceSearchMenu";
            btnAdvanceSearchMenu.Size = new Size(288, 66);
            btnAdvanceSearchMenu.TabIndex = 1;
            btnAdvanceSearchMenu.Text = "Advance Search Menu";
            btnAdvanceSearchMenu.UseVisualStyleBackColor = false;
            btnAdvanceSearchMenu.Click += btnAdvanceSearchMenu_Click;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SlateGray;
            ClientSize = new Size(1392, 717);
            Controls.Add(DiscountBox);
            Controls.Add(SalePriceBox);
            Controls.Add(PurchasePriceBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(NameBox);
            Controls.Add(label1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnAdvanceSearchMenu);
            Controls.Add(button1);
            Controls.Add(ProductDataGrid);
            ForeColor = Color.DarkSlateGray;
            Name = "ProductForm";
            Text = "ProductForm";
            ((System.ComponentModel.ISupportInitialize)ProductDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView ProductDataGrid;
        private Button button1;
        private Label label1;
        private TextBox NameBox;
        private Label label2;
        private TextBox PurchasePriceBox;
        private Label label3;
        private TextBox SalePriceBox;
        private Label label4;
        private TextBox DiscountBox;
        private Label label5;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button btnAdvanceSearchMenu;
    }
}