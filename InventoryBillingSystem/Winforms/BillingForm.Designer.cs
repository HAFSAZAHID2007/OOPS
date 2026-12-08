namespace InventoryBillingSystem.Winforms
{
    partial class BillingForm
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
            label1 = new Label();
            dgvProducts = new DataGridView();
            ProductId = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            ProductPrice = new DataGridViewTextBoxColumn();
            ProductQty = new DataGridViewTextBoxColumn();
            ProductCtg = new DataGridViewTextBoxColumn();
            label13 = new Label();
            txtSearchProduct = new TextBox();
            Total = new DataGridViewTextBoxColumn();
            Qty = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Product = new DataGridViewTextBoxColumn();
            dgvBill = new DataGridView();
            btnSaveBill = new Button();
            txtDiscount = new TextBox();
            label12 = new Label();
            lblDiscountAmount = new Label();
            lblGrandTotal = new Label();
            lblSubtotal = new Label();
            btnRemoveProduct = new Button();
            btnAddProduct = new Button();
            txtProductName = new TextBox();
            txtPrice = new TextBox();
            txtCustomerName = new TextBox();
            lblProductTotal = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtCustomerMobile = new TextBox();
            txtQuantity = new TextBox();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBill).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(755, 9);
            label1.Name = "label1";
            label1.Size = new Size(289, 54);
            label1.TabIndex = 0;
            label1.Text = "Billing System";
            label1.Click += label1_Click;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { ProductId, ProductName, ProductPrice, ProductQty, ProductCtg });
            dgvProducts.Location = new Point(9, 137);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.Size = new Size(580, 475);
            dgvProducts.TabIndex = 23;
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.CellContentClick += Producttable_CellContentClick;
            // 
            // ProductId
            // 
            ProductId.HeaderText = "Product ID";
            ProductId.MinimumWidth = 8;
            ProductId.Name = "ProductId";
            ProductId.Width = 150;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Product Name";
            ProductName.MinimumWidth = 8;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            ProductName.Width = 150;
            // 
            // ProductPrice
            // 
            ProductPrice.HeaderText = "Product Price";
            ProductPrice.MinimumWidth = 8;
            ProductPrice.Name = "ProductPrice";
            ProductPrice.ReadOnly = true;
            ProductPrice.Width = 150;
            // 
            // ProductQty
            // 
            ProductQty.HeaderText = "Product Quantity";
            ProductQty.MinimumWidth = 8;
            ProductQty.Name = "ProductQty";
            ProductQty.ReadOnly = true;
            ProductQty.Width = 150;
            // 
            // ProductCtg
            // 
            ProductCtg.HeaderText = "Product Category";
            ProductCtg.MinimumWidth = 8;
            ProductCtg.Name = "ProductCtg";
            ProductCtg.ReadOnly = true;
            ProductCtg.Width = 150;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(12, 61);
            label13.Name = "label13";
            label13.Size = new Size(131, 25);
            label13.TabIndex = 24;
            label13.Text = "Search Product";
            // 
            // txtSearchProduct
            // 
            txtSearchProduct.Location = new Point(166, 61);
            txtSearchProduct.Name = "txtSearchProduct";
            txtSearchProduct.Size = new Size(407, 31);
            txtSearchProduct.TabIndex = 25;
            txtSearchProduct.TextChanged += txtSearchProduct_TextChanged;
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.MinimumWidth = 8;
            Total.Name = "Total";
            Total.Width = 150;
            // 
            // Qty
            // 
            Qty.HeaderText = "Qty";
            Qty.MinimumWidth = 8;
            Qty.Name = "Qty";
            Qty.Width = 150;
            // 
            // Price
            // 
            Price.HeaderText = "Price";
            Price.MinimumWidth = 8;
            Price.Name = "Price";
            Price.Width = 150;
            // 
            // Product
            // 
            Product.HeaderText = "Product";
            Product.MinimumWidth = 8;
            Product.Name = "Product";
            Product.Width = 150;
            // 
            // dgvBill
            // 
            dgvBill.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBill.Columns.AddRange(new DataGridViewColumn[] { Product, Price, Qty, Total });
            dgvBill.Location = new Point(1104, 118);
            dgvBill.Name = "dgvBill";
            dgvBill.RowHeadersWidth = 62;
            dgvBill.Size = new Size(637, 532);
            dgvBill.TabIndex = 8;
            dgvBill.CellContentClick += dgvBill_CellContentClick_1;
            // 
            // btnSaveBill
            // 
            btnSaveBill.Location = new Point(892, 651);
            btnSaveBill.Name = "btnSaveBill";
            btnSaveBill.Size = new Size(112, 34);
            btnSaveBill.TabIndex = 44;
            btnSaveBill.Text = "Save bill";
            btnSaveBill.UseVisualStyleBackColor = true;
            // 
            // txtDiscount
            // 
            txtDiscount.Location = new Point(892, 525);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(171, 31);
            txtDiscount.TabIndex = 43;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(655, 525);
            label12.Name = "label12";
            label12.Size = new Size(82, 25);
            label12.TabIndex = 42;
            label12.Text = "Discount";
            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.Location = new Point(655, 567);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(152, 25);
            lblDiscountAmount.TabIndex = 41;
            lblDiscountAmount.Text = "Discount Amount";
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Location = new Point(655, 609);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(102, 25);
            lblGrandTotal.TabIndex = 40;
            lblGrandTotal.Text = "Grand Total";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(655, 489);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(79, 25);
            lblSubtotal.TabIndex = 39;
            lblSubtotal.Text = "Subtotal";
            // 
            // btnRemoveProduct
            // 
            btnRemoveProduct.Location = new Point(848, 389);
            btnRemoveProduct.Name = "btnRemoveProduct";
            btnRemoveProduct.Size = new Size(141, 74);
            btnRemoveProduct.TabIndex = 38;
            btnRemoveProduct.Text = "Remove Product from bill";
            btnRemoveProduct.UseVisualStyleBackColor = true;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(655, 389);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(157, 74);
            btnAddProduct.TabIndex = 37;
            btnAddProduct.Text = "Add Product to bill";
            btnAddProduct.UseVisualStyleBackColor = true;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(892, 208);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(150, 31);
            txtProductName.TabIndex = 36;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(892, 282);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(150, 31);
            txtPrice.TabIndex = 35;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(892, 134);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(150, 31);
            txtCustomerName.TabIndex = 34;
            // 
            // lblProductTotal
            // 
            lblProductTotal.AutoSize = true;
            lblProductTotal.Location = new Point(655, 330);
            lblProductTotal.Name = "lblProductTotal";
            lblProductTotal.Size = new Size(116, 25);
            lblProductTotal.TabIndex = 33;
            lblProductTotal.Text = "Prdouct Total";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(655, 243);
            label6.Name = "label6";
            label6.Size = new Size(80, 25);
            label6.TabIndex = 32;
            label6.Text = "Quantity";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(655, 282);
            label5.Name = "label5";
            label5.Size = new Size(49, 25);
            label5.TabIndex = 31;
            label5.Text = "Price";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(655, 208);
            label4.Name = "label4";
            label4.Size = new Size(126, 25);
            label4.TabIndex = 30;
            label4.Text = "Product Name";
            // 
            // txtCustomerMobile
            // 
            txtCustomerMobile.Location = new Point(892, 171);
            txtCustomerMobile.Name = "txtCustomerMobile";
            txtCustomerMobile.Size = new Size(150, 31);
            txtCustomerMobile.TabIndex = 29;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(892, 245);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(150, 31);
            txtQuantity.TabIndex = 28;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(655, 174);
            label3.Name = "label3";
            label3.Size = new Size(171, 25);
            label3.TabIndex = 27;
            label3.Text = "Customer PhoneNO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(653, 137);
            label2.Name = "label2";
            label2.Size = new Size(141, 25);
            label2.TabIndex = 26;
            label2.Text = "Customer Name";
            // 
            // BillingForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1782, 703);
            Controls.Add(btnSaveBill);
            Controls.Add(txtDiscount);
            Controls.Add(label12);
            Controls.Add(lblDiscountAmount);
            Controls.Add(lblGrandTotal);
            Controls.Add(lblSubtotal);
            Controls.Add(btnRemoveProduct);
            Controls.Add(btnAddProduct);
            Controls.Add(txtProductName);
            Controls.Add(txtPrice);
            Controls.Add(txtCustomerName);
            Controls.Add(lblProductTotal);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtCustomerMobile);
            Controls.Add(txtQuantity);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtSearchProduct);
            Controls.Add(label13);
            Controls.Add(dgvProducts);
            Controls.Add(dgvBill);
            Controls.Add(label1);
            Name = "BillingForm";
            Text = "Billing System";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBill).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtQuantity;
        private TextBox txtCustomerMobile;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lblProductTotal;
        private TextBox txtCustomerName;
        private TextBox txtPrice;
        private TextBox txtProductName;
        private Button btnAddProduct;
        private Button btnRemoveProduct;
        private Label label8;
        private Label lblSubtotal;
        private Label lblGrandTotal;
        private Label lblDiscountAmount;
        private Label label12;
        private TextBox txtDiscount;
        private Button btnSaveBill;
        private DataGridView dgvProducts;
        private Label label13;
        private TextBox txtSearchProduct;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn ProductPrice;
        private DataGridViewTextBoxColumn ProductQty;
        private DataGridViewTextBoxColumn ProductCtg;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn Qty;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Product;
        private DataGridView dgvBill;
    }
}