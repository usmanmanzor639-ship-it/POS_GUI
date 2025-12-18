namespace POS
{
    partial class CustomerForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            button1 = new Button();
            NameBox = new TextBox();
            CustomerDataGrid = new DataGridView();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            PhoneBox = new TextBox();
            AgeBox = new TextBox();
            AddressBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            AdvanceSearchButton = new Button();
            ((System.ComponentModel.ISupportInitialize)CustomerDataGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("", 35F);
            label1.ForeColor = Color.Cornsilk;
            label1.Location = new Point(435, 30);
            label1.Name = "label1";
            label1.Size = new Size(600, 85);
            label1.TabIndex = 0;
            label1.Text = "Customer Menu";
            // 
            // button1
            // 
            button1.BackColor = Color.Linen;
            button1.Location = new Point(321, 523);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 1;
            button1.Text = "View All";
            button1.UseVisualStyleBackColor = false;
            button1.Click += View_All;
            // 
            // NameBox
            // 
            NameBox.Location = new Point(165, 216);
            NameBox.Name = "NameBox";
            NameBox.Size = new Size(338, 31);
            NameBox.TabIndex = 2;
            // 
            // CustomerDataGrid
            // 
            CustomerDataGrid.AllowUserToAddRows = false;
            CustomerDataGrid.AllowUserToDeleteRows = false;
            CustomerDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CustomerDataGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            CustomerDataGrid.BackgroundColor = SystemColors.Control;
            CustomerDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CustomerDataGrid.Location = new Point(584, 182);
            CustomerDataGrid.Name = "CustomerDataGrid";
            CustomerDataGrid.RowHeadersWidth = 62;
            CustomerDataGrid.Size = new Size(834, 466);
            CustomerDataGrid.TabIndex = 3;
            // 
            // button2
            // 
            button2.BackColor = Color.Linen;
            button2.Location = new Point(203, 483);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 1;
            button2.Text = "Add";
            button2.UseVisualStyleBackColor = false;
            button2.Click += Add_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Linen;
            button3.Location = new Point(321, 483);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 1;
            button3.Text = "Update";
            button3.UseVisualStyleBackColor = false;
            button3.Click += Update_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Linen;
            button4.Location = new Point(203, 523);
            button4.Name = "button4";
            button4.Size = new Size(112, 34);
            button4.TabIndex = 1;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = false;
            button4.Click += Delete_Click;
            // 
            // PhoneBox
            // 
            PhoneBox.Location = new Point(165, 271);
            PhoneBox.Name = "PhoneBox";
            PhoneBox.Size = new Size(338, 31);
            PhoneBox.TabIndex = 2;
            // 
            // AgeBox
            // 
            AgeBox.Location = new Point(165, 323);
            AgeBox.Name = "AgeBox";
            AgeBox.Size = new Size(341, 31);
            AgeBox.TabIndex = 2;
            // 
            // AddressBox
            // 
            AddressBox.Location = new Point(165, 385);
            AddressBox.Name = "AddressBox";
            AddressBox.Size = new Size(341, 31);
            AddressBox.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(45, 323);
            label2.Name = "label2";
            label2.Size = new Size(56, 32);
            label2.TabIndex = 0;
            label2.Text = "Age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(45, 216);
            label3.Name = "label3";
            label3.Size = new Size(78, 32);
            label3.TabIndex = 0;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(42, 271);
            label4.Name = "label4";
            label4.Size = new Size(82, 32);
            label4.TabIndex = 0;
            label4.Text = "Phone";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(42, 385);
            label5.Name = "label5";
            label5.Size = new Size(98, 32);
            label5.TabIndex = 0;
            label5.Text = "Address";
            // 
            // AdvanceSearchButton
            // 
            AdvanceSearchButton.BackColor = SystemColors.ButtonShadow;
            AdvanceSearchButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AdvanceSearchButton.ForeColor = Color.Transparent;
            AdvanceSearchButton.Location = new Point(174, 582);
            AdvanceSearchButton.Name = "AdvanceSearchButton";
            AdvanceSearchButton.Size = new Size(288, 66);
            AdvanceSearchButton.TabIndex = 1;
            AdvanceSearchButton.Text = "Advance Search Menu";
            AdvanceSearchButton.UseVisualStyleBackColor = false;
            AdvanceSearchButton.Click += AdvanceSearchButton_Click;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SlateGray;
            ClientSize = new Size(1442, 707);
            Controls.Add(CustomerDataGrid);
            Controls.Add(AddressBox);
            Controls.Add(AgeBox);
            Controls.Add(PhoneBox);
            Controls.Add(NameBox);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(AdvanceSearchButton);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.DarkSlateGray;
            Name = "CustomerForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)CustomerDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private TextBox NameBox;
        private DataGridView CustomerDataGrid;
        private Button button2;
        private Button button3;
        private Button button4;
        private TextBox PhoneBox;
        private TextBox AgeBox;
        private TextBox AddressBox;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button AdvanceSearchButton;
    }
}
