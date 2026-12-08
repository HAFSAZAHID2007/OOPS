namespace InventoryBillingSystem.Winforms
{
    partial class SalesForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblHeading = new Label();
            lblTotalBills = new Label();
            lblTotalSales = new Label();
            txtSearchSales = new TextBox();
            btnRefresh = new Button();
            lblCustomerName = new Label();
            lblGrandTotal = new Label();
            lblSubtotal = new Label();
            lblDiscountAmount = new Label();
            lblDiscount = new Label();
            lblCustomerMobile = new Label();
            dgvSaleDetails = new DataGridView();
            colProductName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            dgvSales = new DataGridView();
            colBillid = new DataGridViewTextBoxColumn();
            colCustomerName = new DataGridViewTextBoxColumn();
            colMobile = new DataGridViewTextBoxColumn();
            colFinalTotal = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvSaleDetails).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(425, 9);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(366, 60);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Sales Dashboard";
            // 
            // lblTotalBills
            // 
            lblTotalBills.AutoSize = true;
            lblTotalBills.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBills.Location = new Point(99, 89);
            lblTotalBills.Name = "lblTotalBills";
            lblTotalBills.Size = new Size(151, 38);
            lblTotalBills.TabIndex = 1;
            lblTotalBills.Text = "Total Bills ";
            // 
            // lblTotalSales
            // 
            lblTotalSales.AutoSize = true;
            lblTotalSales.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalSales.Location = new Point(362, 89);
            lblTotalSales.Name = "lblTotalSales";
            lblTotalSales.Size = new Size(155, 38);
            lblTotalSales.TabIndex = 2;
            lblTotalSales.Text = "Total Sales";
            // 
            // txtSearchSales
            // 
            txtSearchSales.Location = new Point(94, 154);
            txtSearchSales.Name = "txtSearchSales";
            txtSearchSales.Size = new Size(423, 31);
            txtSearchSales.TabIndex = 3;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DarkBlue;
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = SystemColors.ButtonFace;
            btnRefresh.Location = new Point(560, 139);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(112, 57);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomerName.Location = new Point(674, 231);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(151, 25);
            lblCustomerName.TabIndex = 6;
            lblCustomerName.Text = "Customer Name:";
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrandTotal.Location = new Point(674, 470);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(108, 25);
            lblGrandTotal.TabIndex = 7;
            lblGrandTotal.Text = "Grand Total";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(674, 413);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(83, 25);
            lblSubtotal.TabIndex = 8;
            lblSubtotal.Text = "Subtotal";
            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiscountAmount.Location = new Point(674, 369);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(159, 25);
            lblDiscountAmount.TabIndex = 9;
            lblDiscountAmount.Text = "Discount Amount";
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiscount.Location = new Point(674, 329);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(86, 25);
            lblDiscount.TabIndex = 10;
            lblDiscount.Text = "Discount";
            // 
            // lblCustomerMobile
            // 
            lblCustomerMobile.AutoSize = true;
            lblCustomerMobile.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomerMobile.Location = new Point(674, 279);
            lblCustomerMobile.Name = "lblCustomerMobile";
            lblCustomerMobile.Size = new Size(71, 25);
            lblCustomerMobile.TabIndex = 11;
            lblCustomerMobile.Text = "Mobile";
            // 
            // dgvSaleDetails
            // 
            dgvSaleDetails.AllowUserToAddRows = false;
            dgvSaleDetails.AllowUserToResizeRows = false;
            dgvSaleDetails.BackgroundColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSaleDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSaleDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSaleDetails.Columns.AddRange(new DataGridViewColumn[] { colProductName, colPrice, colQuantity, colTotal });
            dgvSaleDetails.Location = new Point(1053, 207);
            dgvSaleDetails.Name = "dgvSaleDetails";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSaleDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSaleDetails.RowHeadersVisible = false;
            dgvSaleDetails.RowHeadersWidth = 62;
            dgvSaleDetails.ScrollBars = ScrollBars.Horizontal;
            dgvSaleDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSaleDetails.Size = new Size(601, 461);
            dgvSaleDetails.TabIndex = 12;
            dgvSaleDetails.CellContentClick += dgvSaleDetails_CellContentClick;
            // 
            // colProductName
            // 
            colProductName.HeaderText = "Product Name";
            colProductName.MinimumWidth = 8;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            colProductName.Width = 150;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 8;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 150;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Quantity";
            colQuantity.MinimumWidth = 8;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 150;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.MinimumWidth = 8;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.Width = 150;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToResizeRows = false;
            dgvSales.BackgroundColor = SystemColors.ButtonFace;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvSales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { colBillid, colCustomerName, colMobile, colFinalTotal });
            dgvSales.Location = new Point(12, 221);
            dgvSales.MultiSelect = false;
            dgvSales.Name = "dgvSales";
            dgvSales.RowHeadersVisible = false;
            dgvSales.RowHeadersWidth = 62;
            dgvSales.ScrollBars = ScrollBars.Horizontal;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(606, 461);
            dgvSales.TabIndex = 5;
            // 
            // colBillid
            // 
            colBillid.HeaderText = "Bill ID";
            colBillid.MinimumWidth = 8;
            colBillid.Name = "colBillid";
            colBillid.ReadOnly = true;
            colBillid.Width = 150;
            // 
            // colCustomerName
            // 
            colCustomerName.HeaderText = "Customer Name";
            colCustomerName.MinimumWidth = 8;
            colCustomerName.Name = "colCustomerName";
            colCustomerName.ReadOnly = true;
            colCustomerName.Width = 150;
            // 
            // colMobile
            // 
            colMobile.HeaderText = "Mobile";
            colMobile.MinimumWidth = 8;
            colMobile.Name = "colMobile";
            colMobile.ReadOnly = true;
            colMobile.Width = 150;
            // 
            // colFinalTotal
            // 
            colFinalTotal.HeaderText = "Grand Total";
            colFinalTotal.MinimumWidth = 8;
            colFinalTotal.Name = "colFinalTotal";
            colFinalTotal.ReadOnly = true;
            colFinalTotal.Width = 150;
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 694);
            Controls.Add(dgvSaleDetails);
            Controls.Add(lblCustomerMobile);
            Controls.Add(lblDiscount);
            Controls.Add(lblDiscountAmount);
            Controls.Add(lblSubtotal);
            Controls.Add(lblGrandTotal);
            Controls.Add(lblCustomerName);
            Controls.Add(dgvSales);
            Controls.Add(btnRefresh);
            Controls.Add(txtSearchSales);
            Controls.Add(lblTotalSales);
            Controls.Add(lblTotalBills);
            Controls.Add(lblHeading);
            Name = "SalesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sales Dashboard";
            ((System.ComponentModel.ISupportInitialize)dgvSaleDetails).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label lblTotalBills;
        private Label lblTotalSales;
        private TextBox txtSearchSales;
        private Button btnRefresh;
        private Label lblCustomerName;
        private Label lblGrandTotal;
        private Label lblSubtotal;
        private Label lblDiscountAmount;
        private Label lblDiscount;
        private Label lblCustomerMobile;
        private DataGridView dgvSaleDetails;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridView dgvSales;
        private DataGridViewTextBoxColumn colBillid;
        private DataGridViewTextBoxColumn colCustomerName;
        private DataGridViewTextBoxColumn colMobile;
        private DataGridViewTextBoxColumn colFinalTotal;
    }
}