namespace InventoryBillingSystem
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lblTitle = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtProductName = new TextBox();
            txtProductCtg = new TextBox();
            txtProductPrice = new TextBox();
            txtProductQty = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvProducts = new DataGridView();
            ProductId = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            ProductPrice = new DataGridViewTextBoxColumn();
            ProductQty = new DataGridViewTextBoxColumn();
            ProductCtg = new DataGridViewTextBoxColumn();
            label1 = new Label();
            txtProductId = new TextBox();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(2131, 0);
            flowLayoutPanel1.Margin = new Padding(7, 6, 7, 6);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(720, 324);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(575, 9);
            lblTitle.Margin = new Padding(7, 0, 7, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(511, 54);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "PRODUCT MANAGEMENT";
            lblTitle.Click += lblTitle_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(54, 220);
            label2.Name = "label2";
            label2.Size = new Size(137, 25);
            label2.TabIndex = 2;
            label2.Text = "Product Name ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(54, 555);
            label3.Name = "label3";
            label3.Size = new Size(159, 25);
            label3.TabIndex = 3;
            label3.Text = "Product Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(54, 335);
            label4.Name = "label4";
            label4.Size = new Size(124, 25);
            label4.TabIndex = 4;
            label4.Text = "Product Price";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(54, 441);
            label5.Name = "label5";
            label5.Size = new Size(156, 25);
            label5.TabIndex = 5;
            label5.Text = "Product Quantity";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(244, 194);
            txtProductName.MaxLength = 327;
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(350, 61);
            txtProductName.TabIndex = 6;
            txtProductName.TextChanged += textBox1_TextChanged;
            // 
            // txtProductCtg
            // 
            txtProductCtg.Location = new Point(244, 538);
            txtProductCtg.Name = "txtProductCtg";
            txtProductCtg.Size = new Size(350, 61);
            txtProductCtg.TabIndex = 7;
            // 
            // txtProductPrice
            // 
            txtProductPrice.Location = new Point(244, 309);
            txtProductPrice.Name = "txtProductPrice";
            txtProductPrice.Size = new Size(350, 61);
            txtProductPrice.TabIndex = 8;
            txtProductPrice.TextChanged += txtProductPrice_TextChanged;
            // 
            // txtProductQty
            // 
            txtProductQty.Location = new Point(244, 415);
            txtProductQty.Name = "txtProductQty";
            txtProductQty.Size = new Size(350, 61);
            txtProductQty.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkBlue;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ButtonFace;
            btnAdd.Location = new Point(31, 654);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(124, 74);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add ";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkBlue;
            btnUpdate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = SystemColors.ButtonFace;
            btnUpdate.Location = new Point(185, 654);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(138, 74);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkBlue;
            btnDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ButtonFace;
            btnDelete.Location = new Point(364, 658);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(122, 67);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(703, 127);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(137, 25);
            lblSearch.TabIndex = 13;
            lblSearch.Text = "Search Product";
            lblSearch.Click += lblSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(935, 107);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(498, 61);
            txtSearch.TabIndex = 14;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkBlue;
            btnSearch.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.ButtonFace;
            btnSearch.Location = new Point(1553, 106);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(127, 62);
            btnSearch.TabIndex = 15;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkBlue;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProducts.ColumnHeadersHeight = 65;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { ProductId, ProductName, ProductPrice, ProductQty, ProductCtg });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProducts.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProducts.Location = new Point(703, 194);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.Size = new Size(1016, 611);
            dgvProducts.TabIndex = 16;
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.CellContentClick += dgvProducts_CellContentClick;
            // 
            // ProductId
            // 
            ProductId.DataPropertyName = "ProductId";
            ProductId.HeaderText = "Product ID";
            ProductId.MinimumWidth = 8;
            ProductId.Name = "ProductId";
            ProductId.ReadOnly = true;
            // 
            // ProductName
            // 
            ProductName.DataPropertyName = "ProductName";
            ProductName.HeaderText = "Product Name";
            ProductName.MinimumWidth = 8;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            // 
            // ProductPrice
            // 
            ProductPrice.DataPropertyName = "ProductPrice";
            ProductPrice.HeaderText = "Product Price";
            ProductPrice.MinimumWidth = 8;
            ProductPrice.Name = "ProductPrice";
            ProductPrice.ReadOnly = true;
            // 
            // ProductQty
            // 
            ProductQty.DataPropertyName = "ProductQty";
            ProductQty.HeaderText = "Product Quantity";
            ProductQty.MinimumWidth = 8;
            ProductQty.Name = "ProductQty";
            ProductQty.ReadOnly = true;
            // 
            // ProductCtg
            // 
            ProductCtg.DataPropertyName = "ProductCtg";
            ProductCtg.HeaderText = "Product category";
            ProductCtg.MinimumWidth = 8;
            ProductCtg.Name = "ProductCtg";
            ProductCtg.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(54, 127);
            label1.Name = "label1";
            label1.Size = new Size(101, 25);
            label1.TabIndex = 17;
            label1.Text = "Product ID";
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(244, 107);
            txtProductId.MaxLength = 327;
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(350, 61);
            txtProductId.TabIndex = 18;
            txtProductId.TextChanged += txtProductId_TextChanged;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkBlue;
            btnClear.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.ButtonFace;
            btnClear.Location = new Point(517, 658);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(122, 67);
            btnClear.TabIndex = 19;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(24F, 54F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1864, 817);
            Controls.Add(btnClear);
            Controls.Add(txtProductId);
            Controls.Add(label1);
            Controls.Add(dgvProducts);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtProductQty);
            Controls.Add(txtProductPrice);
            Controls.Add(txtProductCtg);
            Controls.Add(txtProductName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Controls.Add(flowLayoutPanel1);
            Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(7, 6, 7, 6);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product Management";
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Label lblTitle;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtProductName;
        private TextBox txtProductCtg;
        private TextBox txtProductPrice;
        private TextBox txtProductQty;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvProducts;
        private DataGridViewTextBoxColumn colProductId;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colProductPrice;
        private DataGridViewTextBoxColumn colProductQty;
        private DataGridViewTextBoxColumn colProductCtg;
        private Label label1;
        private TextBox txtProductId;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn ProductPrice;
        private DataGridViewTextBoxColumn ProductQty;
        private DataGridViewTextBoxColumn lProductCtg;
        private DataGridViewTextBoxColumn ProductCtg;
        private Button btnClear;
    }
}