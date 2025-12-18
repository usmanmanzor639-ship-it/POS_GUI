namespace POS
{
    partial class MainForm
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
			btnCustomers = new Button();
			btnOrders = new Button();
			btnProducts = new Button();
			mainDashboard = new Label();
			SuspendLayout();
			// 
			// btnCustomers
			// 
			btnCustomers.BackColor = Color.Linen;
			btnCustomers.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
			btnCustomers.Location = new Point(185, 212);
			btnCustomers.Name = "btnCustomers";
			btnCustomers.Size = new Size(241, 87);
			btnCustomers.TabIndex = 0;
			btnCustomers.Text = "Customer Menu";
			btnCustomers.UseVisualStyleBackColor = false;
			btnCustomers.Click += btnCustomers_Click;
			// 
			// btnOrders
			// 
			btnOrders.BackColor = Color.Linen;
			btnOrders.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
			btnOrders.Location = new Point(349, 336);
			btnOrders.Name = "btnOrders";
			btnOrders.Size = new Size(241, 87);
			btnOrders.TabIndex = 1;
			btnOrders.Text = "Order Menu";
			btnOrders.UseVisualStyleBackColor = false;
			btnOrders.Click += btnOrders_Click;
			// 
			// btnProducts
			// 
			btnProducts.BackColor = Color.Linen;
			btnProducts.Font = new Font("Segoe UI", 13F, FontStyle.Bold | FontStyle.Italic);
			btnProducts.Location = new Point(469, 212);
			btnProducts.Name = "btnProducts";
			btnProducts.Size = new Size(241, 87);
			btnProducts.TabIndex = 2;
			btnProducts.Text = "Product Menu";
			btnProducts.UseVisualStyleBackColor = false;
			btnProducts.Click += btnProducts_Click;
			// 
			// mainDashboard
			// 
			mainDashboard.AutoSize = true;
			mainDashboard.Font = new Font("", 25F);
			mainDashboard.ForeColor = Color.FromArgb(64, 0, 0);
			mainDashboard.Location = new Point(147, 71);
			mainDashboard.Name = "mainDashboard";
			mainDashboard.Size = new Size(695, 62);
			mainDashboard.TabIndex = 3;
			mainDashboard.Text = "Shop Management System";
			mainDashboard.Click += mainDashboard_Click;
			// 
			// MainForm
			// 
			AutoScaleMode = AutoScaleMode.Inherit;
			BackColor = Color.SlateGray;
			ClientSize = new Size(967, 490);
			Controls.Add(mainDashboard);
			Controls.Add(btnProducts);
			Controls.Add(btnOrders);
			Controls.Add(btnCustomers);
			Name = "MainForm";
			Text = "MainForm";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button btnCustomers;
        private Button btnOrders;
        private Button btnProducts;
        private Label mainDashboard;
    }
}