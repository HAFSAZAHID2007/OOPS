using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventoryBillingSystem.Winforms
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
            btnProducts.Click += btnProducts_Click;
            btnSales.Click += btnSales_Click;
            btnLogout.Click += btnLogout_Click;
        }
        private void btnProducts_Click(object sender, EventArgs e)
        {
         

            ProductForm product = new ProductForm();
            product.ShowDialog();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SalesForm sales = new SalesForm();
            sales.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}