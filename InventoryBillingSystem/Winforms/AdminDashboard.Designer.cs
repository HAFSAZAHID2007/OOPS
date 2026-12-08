namespace InventoryBillingSystem.Winforms
{
    partial class AdminDashboard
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
            btnProducts = new Button();
            lblWelcome = new Label();
            btnSales = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // btnProducts
            // 
            btnProducts.BackColor = Color.DarkBlue;
            btnProducts.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProducts.ForeColor = SystemColors.ButtonFace;
            btnProducts.Location = new Point(106, 250);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(173, 97);
            btnProducts.TabIndex = 0;
            btnProducts.Text = "Product Dashboard";
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.Navy;
            lblWelcome.Location = new Point(39, 113);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(812, 60);
            lblWelcome.TabIndex = 3;
            lblWelcome.Text = "Welcome To Inventory Billing System ";
            // 
            // btnSales
            // 
            btnSales.BackColor = Color.DarkBlue;
            btnSales.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSales.ForeColor = SystemColors.ButtonFace;
            btnSales.Location = new Point(351, 250);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(173, 97);
            btnSales.TabIndex = 4;
            btnSales.Text = "Sales Dashboard";
            btnSales.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Red;
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ButtonFace;
            btnLogout.Location = new Point(600, 250);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(173, 97);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(887, 537);
            Controls.Add(btnLogout);
            Controls.Add(btnSales);
            Controls.Add(lblWelcome);
            Controls.Add(btnProducts);
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProducts;
        private Label lblWelcome;
        private Button btnSales;
        private Button btnLogout;
    }
}