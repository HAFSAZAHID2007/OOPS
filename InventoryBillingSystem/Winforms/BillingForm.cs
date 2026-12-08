using InventoryBillingSystem.Billing;
using InventoryBillingSystem.Product;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventoryBillingSystem.Winforms
{
    public partial class BillingForm : Form
    {
        private ProductService productService = new ProductService();
        BillingService billingService = new BillingService();
        List<ProductModel> products = new List<ProductModel>();
        BillingModel currentBill;
        private int selectedProductId = 0;


        private void LoadProducts()
        {
            products = productService.ViewProducts();

            dgvProducts.Rows.Clear();

            foreach (ProductModel p in products)
            {
                dgvProducts.Rows.Add(
                    p.ProductId,
                    p.ProductName,
                    p.ProductPrice,
                    p.ProductQty,
                    p.ProductCtg
                );
            }
        }
        public BillingForm()
        {
            InitializeComponent();
            currentBill = billingService.CreateBill("", "", "Cash");

            LoadProducts();

            dgvProducts.CellClick += dgvProducts_CellClick;

            txtSearchProduct.TextChanged += txtSearchProduct_TextChanged;

            txtQuantity.TextChanged += txtQuantity_TextChanged;

            btnAddProduct.Click += btnAddProduct_Click;

            btnRemoveProduct.Click += btnRemoveProduct_Click;

            btnSaveBill.Click += btnSaveBill_Click;

            txtDiscount.TextChanged += txtDiscount_TextChanged;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Producttable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            dgvProducts.Rows.Clear();

            foreach (ProductModel p in products)
            {
                if (p.ProductName.ToLower().Contains(txtSearchProduct.Text.ToLower()))
                {
                    dgvProducts.Rows.Add(
                        p.ProductId,
                        p.ProductName,
                        p.ProductPrice,
                        p.ProductQty,
                        p.ProductCtg
                    );
                }
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProductId = Convert.ToInt32(
                    dgvProducts.Rows[e.RowIndex].Cells[0].Value
                );

                txtProductName.Text =
                    dgvProducts.Rows[e.RowIndex].Cells[1].Value.ToString();

                txtPrice.Text =
                    dgvProducts.Rows[e.RowIndex].Cells[2].Value.ToString();

                txtQuantity.Text = "";
                lblProductTotal.Text = "0";
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            int quantity;
            int price;

            if (int.TryParse(txtQuantity.Text, out quantity) &&
                int.TryParse(txtPrice.Text, out price))
            {
                int total = quantity * price;
                lblProductTotal.Text = total.ToString();
            }
            else
            {
                lblProductTotal.Text = "0";
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            int quantity;

            if (selectedProductId == 0)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Enter a valid quantity.");
                return;
            }

            string message;

            bool result = billingService.AddItemToBill(
                currentBill,
                selectedProductId,
                quantity,
                out message
            );

            if (result)
            {
                int index = currentBill.ProductNames.Count - 1;

                dgvBill.Rows.Add(
                    currentBill.ProductNames[index],
                    currentBill.ProductPrices[index],
                    currentBill.ProductQuantities[index],
                    currentBill.ProductTotals[index]
                );

                CalculateBillTotal();

                txtProductName.Clear();
                txtPrice.Clear();
                txtQuantity.Clear();

                lblProductTotal.Text = "0";
                selectedProductId = 0;
            }
            else
            {
                MessageBox.Show(message);
            }

        }
        private void CalculateBillTotal()
        {
            decimal subtotal = 0;

            foreach (int total in currentBill.ProductTotals)
            {
                subtotal = subtotal + total;
            }

            decimal discount = 0;

            decimal.TryParse(txtDiscount.Text, out discount);

            if (discount < 0 || discount > 100)
            {
                discount = 0;
            }

            decimal discountAmount = subtotal * discount / 100;

            decimal grandTotal = subtotal - discountAmount;

            currentBill.Subtotal = subtotal;
            currentBill.Discount = discount;
            currentBill.DiscountAmount = discountAmount;
            currentBill.FinalTotal = grandTotal;

            lblSubtotal.Text = subtotal.ToString("0.00");
            lblDiscountAmount.Text = discountAmount.ToString("0.00");
            lblGrandTotal.Text = grandTotal.ToString("0.00");
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {
            if (dgvBill.CurrentRow == null ||
     dgvBill.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            int index = dgvBill.CurrentRow.Index;

            if (index < currentBill.ProductNames.Count)
            {
                currentBill.ProductIds.RemoveAt(index);
                currentBill.ProductNames.RemoveAt(index);
                currentBill.ProductQuantities.RemoveAt(index);
                currentBill.ProductPrices.RemoveAt(index);
                currentBill.ProductTotals.RemoveAt(index);

                dgvBill.Rows.RemoveAt(index);

                CalculateBillTotal();
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateBillTotal();
        }

        private void btnSaveBill_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "")
            {
                MessageBox.Show("Please enter customer name.");
                return;
            }

            if (currentBill.ProductIds.Count == 0)
            {
                MessageBox.Show("Please add products first.");
                return;
            }

            currentBill.CustomerName = txtCustomerName.Text;
            currentBill.CustomerMobile = txtCustomerMobile.Text;
            currentBill.PaymentType = "Cash";

            CalculateBillTotal();

            string message;

            bool result = billingService.SaveBill(currentBill, out message);

            MessageBox.Show(message);

            if (result)
            {
                ClearBill();
            }
        }
        private void ClearBill()
        {
            currentBill = billingService.CreateBill("", "", "Cash");

            dgvBill.Rows.Clear();

            txtCustomerName.Clear();
            txtCustomerMobile.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDiscount.Clear();

            lblProductTotal.Text = "0";
            lblSubtotal.Text = "0";
            lblDiscountAmount.Text = "0";
            lblGrandTotal.Text = "0";

            selectedProductId = 0;

            LoadProducts();
        }

        private void dgvBill_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BillingForm_Load(object sender, EventArgs e)
        {

        }

        private void dgvBill_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
