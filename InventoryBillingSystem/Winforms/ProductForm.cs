using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;
using InventoryBillingSystem.Product;

namespace InventoryBillingSystem
{
    public partial class ProductForm : Form
    {
        private ProductService productService = new ProductService();
        private int selectedProductId = 0;
        private void LoadProducts()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = productService.ViewProducts();
        }
        private void ClearFields()
        {

            txtProductId.Text = "";
            txtProductName.Text = "";
            txtProductPrice.Text = "";
            txtProductQty.Text = "";
            txtProductCtg.Text = "";
            selectedProductId = 0;
        }


        public ProductForm()
        {
            InitializeComponent();
            LoadProducts();



        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == "")
            {
                LoadProducts();
            }

        }

        private void ProductForm_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int price;
            int qty;
            if (int.TryParse(txtProductPrice.Text, out price) == false)
            {
                MessageBox.Show("Enter a valid price.");
                return;
            }
            if (int.TryParse(txtProductQty.Text, out qty) == false)
            {
                MessageBox.Show("Enter a valid quantity.");
                return;
            }
            ProductModel product = new ProductModel();
            product.ProductName = txtProductName.Text;
            product.ProductPrice = price;
            product.ProductQty = qty;
            product.ProductCtg = txtProductCtg.Text;
            if (productService.AddProduct(product))
            {
                MessageBox.Show("Product added successfully!");
                LoadProducts();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please enter valid product details.");
            }

        }

        private void btn_Click(object sender, EventArgs e)
        {


        }

        private void lblSearch_Click(object sender, EventArgs e)
        {

        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtProductPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ProductModel product = new ProductModel();

            product.ProductId = Convert.ToInt32(txtProductId.Text);
            product.ProductName = txtProductName.Text;
            product.ProductPrice = Convert.ToInt32(txtProductPrice.Text);
            product.ProductQty = Convert.ToInt32(txtProductQty.Text);
            product.ProductCtg = txtProductCtg.Text;

            bool result = productService.UpdateProduct(product);

            if (result == true)
            {
                MessageBox.Show("Product updated successfully!");
                LoadProducts();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Product update failed. Check the entered details.");
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtProductId.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductId"].Value.ToString();

                txtProductName.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();

                txtProductPrice.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductPrice"].Value.ToString();

                txtProductQty.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductQty"].Value.ToString();

                txtProductCtg.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductCtg"].Value.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            int productId = Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["ProductId"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool deleted = productService.DeleteProduct(productId);

                if (deleted)
                {
                    MessageBox.Show("Product deleted successfully.");
                    LoadProducts();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Product could not be deleted.");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string productName = txtSearch.Text.Trim();

            if (productName == "")
            {
                MessageBox.Show("Please enter product name.");
                return;
            }

            ProductModel product = productService.SearchProduct(productName);

            if (product != null)
            {
                List<ProductModel> products = new List<ProductModel>();

                products.Add(product);

                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products;
            }
            else
            {
                dgvProducts.DataSource = null;

                MessageBox.Show("Product not found.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadProducts();
            txtSearch.Clear();
        }

        private void txtProductId_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
