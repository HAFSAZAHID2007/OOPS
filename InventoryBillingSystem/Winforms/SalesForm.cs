using InventoryBillingSystem.Billing;
using InventoryBillingSystem.Sales;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventoryBillingSystem.Winforms
{
    public partial class SalesForm : Form
    {
        SalesService salesService = new SalesService();

        List<BillingModel> allSales =
            new List<BillingModel>();
        public SalesForm()
        {
            InitializeComponent();

            LoadSales();

            dgvSales.CellClick += dgvSales_CellClick;

            txtSearchSales.TextChanged +=
                txtSearchSales_TextChanged;

            btnRefresh.Click += btnRefresh_Click;
        }



        // Load all saved bills
        private void LoadSales()
        {
            allSales = salesService.GetAllSales();

            DisplaySales(allSales);

            lblTotalBills.Text =
                "Total Bills: " +
                salesService.GetTotalBills();

            lblTotalSales.Text =
                "Total Sales: " +
                salesService.GetTotalSales().ToString("0.00");
        }

        // Display bills in grid
        private void DisplaySales(List<BillingModel> bills)
        {
            dgvSales.Rows.Clear();

            foreach (BillingModel bill in bills)
            {
                dgvSales.Rows.Add(
                    bill.BillId,
                    bill.CustomerName,
                    bill.CustomerMobile,
                    bill.FinalTotal.ToString("0.00")
                );
            }
        }

        // Search bills
        private void txtSearchSales_TextChanged(
            object sender, EventArgs e)
        {
            List<BillingModel> result =
                salesService.SearchSales(txtSearchSales.Text);

            DisplaySales(result);
        }

        // Select bill from grid
        private void dgvSales_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int billId = Convert.ToInt32(
                dgvSales.Rows[e.RowIndex].Cells[0].Value
            );

            foreach (BillingModel bill in allSales)
            {
                if (bill.BillId == billId)
                {
                    ShowBillDetails(bill);
                    break;
                }
            }
        }

        // Show selected bill details
        private void ShowBillDetails(BillingModel bill)
        {
            dgvSaleDetails.Rows.Clear();

            lblCustomerName.Text =
                "Customer Name: " + bill.CustomerName;

            lblCustomerMobile.Text =
                "Mobile: " + bill.CustomerMobile;

            lblDiscount.Text =
                "Discount: " + bill.Discount + "%";

            lblDiscountAmount.Text =
                "Discount Amount: " +
                bill.DiscountAmount.ToString("0.00");

            lblSubtotal.Text =
                "Subtotal: " +
                bill.Subtotal.ToString("0.00");

            lblGrandTotal.Text =
                "Grand Total: " +
                bill.FinalTotal.ToString("0.00");

            for (int i = 0; i < bill.ProductNames.Count; i++)
            {
                dgvSaleDetails.Rows.Add(
                    bill.ProductNames[i],
                    bill.ProductPrices[i],
                    bill.ProductQuantities[i],
                    bill.ProductTotals[i]
                );
            }
        }

        // Refresh button
        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            txtSearchSales.Clear();

            LoadSales();

            dgvSaleDetails.Rows.Clear();

            lblCustomerName.Text = "Customer Name:";
            lblCustomerMobile.Text = "Mobile:";
            lblDiscount.Text = "Discount:";
            lblDiscountAmount.Text = "Discount Amount:";
            lblSubtotal.Text = "Subtotal:";
            lblGrandTotal.Text = "Grand Total:";
        }

        private void dgvSaleDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}


