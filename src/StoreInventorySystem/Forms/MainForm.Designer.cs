namespace StoreInventorySystem.Forms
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabProducts = new System.Windows.Forms.TabPage();
            this.tabCategories = new System.Windows.Forms.TabPage();
            this.tabStatistics = new System.Windows.Forms.TabPage();
            this.grpProductDetails = new System.Windows.Forms.GroupBox();
            this.lblProductId = new System.Windows.Forms.Label();
            this.txtProductId = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnUpdateProduct = new System.Windows.Forms.Button();
            this.btnDeleteProduct = new System.Windows.Forms.Button();
            this.btnClearProduct = new System.Windows.Forms.Button();
            this.lblProductHint = new System.Windows.Forms.Label();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilterCategory = new System.Windows.Forms.Label();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblProductCount = new System.Windows.Forms.Label();
            this.grpCategoryDetails = new System.Windows.Forms.GroupBox();
            this.lblCategoryId = new System.Windows.Forms.Label();
            this.txtCategoryId = new System.Windows.Forms.TextBox();
            this.lblCategoryName = new System.Windows.Forms.Label();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.btnUpdateCategory = new System.Windows.Forms.Button();
            this.btnDeleteCategory = new System.Windows.Forms.Button();
            this.btnClearCategory = new System.Windows.Forms.Button();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblTotalProductsCaption = new System.Windows.Forms.Label();
            this.lblTotalProductsValue = new System.Windows.Forms.Label();
            this.lblTotalQuantityCaption = new System.Windows.Forms.Label();
            this.lblTotalQuantityValue = new System.Windows.Forms.Label();
            this.lblTotalValueCaption = new System.Windows.Forms.Label();
            this.lblTotalValueValue = new System.Windows.Forms.Label();
            this.lblAveragePriceCaption = new System.Windows.Forms.Label();
            this.lblAveragePriceValue = new System.Windows.Forms.Label();
            this.lblStdDevCaption = new System.Windows.Forms.Label();
            this.lblStdDevValue = new System.Windows.Forms.Label();
            this.lblMostExpensiveCaption = new System.Windows.Forms.Label();
            this.lblMostExpensiveValue = new System.Windows.Forms.Label();
            this.lblCheapestCaption = new System.Windows.Forms.Label();
            this.lblCheapestValue = new System.Windows.Forms.Label();
            this.lblHighestValueCaption = new System.Windows.Forms.Label();
            this.lblHighestValueValue = new System.Windows.Forms.Label();
            this.lblLowStockCaption = new System.Windows.Forms.Label();
            this.lblLowStockValue = new System.Windows.Forms.Label();
            this.lblOutOfStockCaption = new System.Windows.Forms.Label();
            this.lblOutOfStockValue = new System.Windows.Forms.Label();
            this.grpCategoryStats = new System.Windows.Forms.GroupBox();
            this.dgvCategoryStats = new System.Windows.Forms.DataGridView();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlHeader.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabProducts.SuspendLayout();
            this.tabCategories.SuspendLayout();
            this.tabStatistics.SuspendLayout();
            this.grpProductDetails.SuspendLayout();
            this.grpSearch.SuspendLayout();
            this.grpCategoryDetails.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.grpCategoryStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategoryStats)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1184, 64);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(14, 6);
            this.lblTitle.Text = "Store Inventory Management System";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblSubtitle.Location = new System.Drawing.Point(17, 40);
            this.lblSubtitle.Text = "Computer Programming 2 (C#.NET) - Taif University - C# WinForms + SQL Server (ADO.NET)";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabProducts);
            this.tabMain.Controls.Add(this.tabCategories);
            this.tabMain.Controls.Add(this.tabStatistics);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 64);
            this.tabMain.Size = new System.Drawing.Size(1184, 575);
            this.tabMain.TabIndex = 1;
            this.tabMain.Padding = new System.Drawing.Point(14, 5);
            this.tabMain.Name = "tabMain";
            // 
            // tabProducts
            // 
            this.tabProducts.Controls.Add(this.grpProductDetails);
            this.tabProducts.Controls.Add(this.grpSearch);
            this.tabProducts.Controls.Add(this.dgvProducts);
            this.tabProducts.Controls.Add(this.lblProductCount);
            this.tabProducts.Location = new System.Drawing.Point(4, 30);
            this.tabProducts.Size = new System.Drawing.Size(1176, 541);
            this.tabProducts.Text = "Products";
            this.tabProducts.Padding = new System.Windows.Forms.Padding(3);
            this.tabProducts.UseVisualStyleBackColor = true;
            this.tabProducts.TabIndex = 2;
            this.tabProducts.Name = "tabProducts";
            // 
            // tabCategories
            // 
            this.tabCategories.Controls.Add(this.grpCategoryDetails);
            this.tabCategories.Controls.Add(this.dgvCategories);
            this.tabCategories.Location = new System.Drawing.Point(4, 30);
            this.tabCategories.Size = new System.Drawing.Size(1176, 541);
            this.tabCategories.Text = "Categories";
            this.tabCategories.Padding = new System.Windows.Forms.Padding(3);
            this.tabCategories.UseVisualStyleBackColor = true;
            this.tabCategories.TabIndex = 3;
            this.tabCategories.Name = "tabCategories";
            // 
            // tabStatistics
            // 
            this.tabStatistics.Controls.Add(this.btnRefreshStats);
            this.tabStatistics.Controls.Add(this.grpSummary);
            this.tabStatistics.Controls.Add(this.grpCategoryStats);
            this.tabStatistics.Location = new System.Drawing.Point(4, 30);
            this.tabStatistics.Size = new System.Drawing.Size(1176, 541);
            this.tabStatistics.Text = "Statistics";
            this.tabStatistics.Padding = new System.Windows.Forms.Padding(3);
            this.tabStatistics.UseVisualStyleBackColor = true;
            this.tabStatistics.TabIndex = 4;
            this.tabStatistics.Name = "tabStatistics";
            // 
            // grpProductDetails
            // 
            this.grpProductDetails.Controls.Add(this.lblProductId);
            this.grpProductDetails.Controls.Add(this.txtProductId);
            this.grpProductDetails.Controls.Add(this.lblProductName);
            this.grpProductDetails.Controls.Add(this.txtProductName);
            this.grpProductDetails.Controls.Add(this.lblPrice);
            this.grpProductDetails.Controls.Add(this.numPrice);
            this.grpProductDetails.Controls.Add(this.lblQuantity);
            this.grpProductDetails.Controls.Add(this.numQuantity);
            this.grpProductDetails.Controls.Add(this.lblCategory);
            this.grpProductDetails.Controls.Add(this.cmbCategory);
            this.grpProductDetails.Controls.Add(this.btnAddProduct);
            this.grpProductDetails.Controls.Add(this.btnUpdateProduct);
            this.grpProductDetails.Controls.Add(this.btnDeleteProduct);
            this.grpProductDetails.Controls.Add(this.btnClearProduct);
            this.grpProductDetails.Controls.Add(this.lblProductHint);
            this.grpProductDetails.Location = new System.Drawing.Point(12, 10);
            this.grpProductDetails.Size = new System.Drawing.Size(340, 395);
            this.grpProductDetails.Text = "Product Details";
            this.grpProductDetails.TabIndex = 5;
            this.grpProductDetails.Name = "grpProductDetails";
            // 
            // lblProductId
            // 
            this.lblProductId.AutoSize = true;
            this.lblProductId.Location = new System.Drawing.Point(15, 35);
            this.lblProductId.Text = "Product ID:";
            this.lblProductId.Name = "lblProductId";
            // 
            // txtProductId
            // 
            this.txtProductId.Location = new System.Drawing.Point(120, 32);
            this.txtProductId.Size = new System.Drawing.Size(200, 25);
            this.txtProductId.TabIndex = 6;
            this.txtProductId.ReadOnly = true;
            this.txtProductId.BackColor = System.Drawing.SystemColors.Control;
            this.txtProductId.Name = "txtProductId";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(15, 75);
            this.lblProductName.Text = "Name:";
            this.lblProductName.Name = "lblProductName";
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(120, 72);
            this.txtProductName.Size = new System.Drawing.Size(200, 25);
            this.txtProductName.TabIndex = 7;
            this.txtProductName.MaxLength = 150;
            this.txtProductName.Name = "txtProductName";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(15, 115);
            this.lblPrice.Text = "Price (SAR):";
            this.lblPrice.Name = "lblPrice";
            // 
            // numPrice
            // 
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPrice.Location = new System.Drawing.Point(120, 112);
            this.numPrice.Size = new System.Drawing.Size(200, 25);
            this.numPrice.TabIndex = 8;
            this.numPrice.ThousandsSeparator = true;
            this.numPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPrice.Name = "numPrice";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(15, 155);
            this.lblQuantity.Text = "Quantity:";
            this.lblQuantity.Name = "lblQuantity";
            // 
            // numQuantity
            // 
            this.numQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numQuantity.Location = new System.Drawing.Point(120, 152);
            this.numQuantity.Size = new System.Drawing.Size(200, 25);
            this.numQuantity.TabIndex = 9;
            this.numQuantity.ThousandsSeparator = true;
            this.numQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numQuantity.Name = "numQuantity";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(15, 195);
            this.lblCategory.Text = "Category:";
            this.lblCategory.Name = "lblCategory";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(120, 192);
            this.cmbCategory.Size = new System.Drawing.Size(200, 25);
            this.cmbCategory.TabIndex = 10;
            this.cmbCategory.Name = "cmbCategory";
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Location = new System.Drawing.Point(15, 245);
            this.btnAddProduct.Size = new System.Drawing.Size(150, 38);
            this.btnAddProduct.Text = "Add";
            this.btnAddProduct.TabIndex = 11;
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // btnUpdateProduct
            // 
            this.btnUpdateProduct.Location = new System.Drawing.Point(172, 245);
            this.btnUpdateProduct.Size = new System.Drawing.Size(150, 38);
            this.btnUpdateProduct.Text = "Update";
            this.btnUpdateProduct.TabIndex = 12;
            this.btnUpdateProduct.UseVisualStyleBackColor = true;
            this.btnUpdateProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnUpdateProduct.ForeColor = System.Drawing.Color.White;
            this.btnUpdateProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateProduct.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateProduct.Name = "btnUpdateProduct";
            this.btnUpdateProduct.Click += new System.EventHandler(this.btnUpdateProduct_Click);
            // 
            // btnDeleteProduct
            // 
            this.btnDeleteProduct.Location = new System.Drawing.Point(15, 292);
            this.btnDeleteProduct.Size = new System.Drawing.Size(150, 38);
            this.btnDeleteProduct.Text = "Delete";
            this.btnDeleteProduct.TabIndex = 13;
            this.btnDeleteProduct.UseVisualStyleBackColor = true;
            this.btnDeleteProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteProduct.ForeColor = System.Drawing.Color.White;
            this.btnDeleteProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteProduct.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteProduct.Name = "btnDeleteProduct";
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);
            // 
            // btnClearProduct
            // 
            this.btnClearProduct.Location = new System.Drawing.Point(172, 292);
            this.btnClearProduct.Size = new System.Drawing.Size(150, 38);
            this.btnClearProduct.Text = "Clear";
            this.btnClearProduct.TabIndex = 14;
            this.btnClearProduct.UseVisualStyleBackColor = true;
            this.btnClearProduct.Name = "btnClearProduct";
            this.btnClearProduct.Click += new System.EventHandler(this.btnClearProduct_Click);
            // 
            // lblProductHint
            // 
            this.lblProductHint.AutoSize = false;
            this.lblProductHint.Location = new System.Drawing.Point(15, 345);
            this.lblProductHint.Text = "Light red row = low stock (5 or less). Dark red row = out of stock.";
            this.lblProductHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblProductHint.Size = new System.Drawing.Size(310, 40);
            this.lblProductHint.Name = "lblProductHint";
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.lblSearch);
            this.grpSearch.Controls.Add(this.txtSearch);
            this.grpSearch.Controls.Add(this.lblFilterCategory);
            this.grpSearch.Controls.Add(this.cmbFilterCategory);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnShowAll);
            this.grpSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSearch.Location = new System.Drawing.Point(365, 10);
            this.grpSearch.Size = new System.Drawing.Size(800, 68);
            this.grpSearch.Text = "Search";
            this.grpSearch.TabIndex = 15;
            this.grpSearch.Name = "grpSearch";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 30);
            this.lblSearch.Text = "Name:";
            this.lblSearch.Name = "lblSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(62, 27);
            this.txtSearch.Size = new System.Drawing.Size(220, 25);
            this.txtSearch.TabIndex = 16;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // lblFilterCategory
            // 
            this.lblFilterCategory.AutoSize = true;
            this.lblFilterCategory.Location = new System.Drawing.Point(298, 30);
            this.lblFilterCategory.Text = "Category:";
            this.lblFilterCategory.Name = "lblFilterCategory";
            // 
            // cmbFilterCategory
            // 
            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Location = new System.Drawing.Point(370, 27);
            this.cmbFilterCategory.Size = new System.Drawing.Size(200, 25);
            this.cmbFilterCategory.TabIndex = 17;
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(585, 24);
            this.btnSearch.Size = new System.Drawing.Size(95, 31);
            this.btnSearch.Text = "Search";
            this.btnSearch.TabIndex = 18;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.Location = new System.Drawing.Point(688, 24);
            this.btnShowAll.Size = new System.Drawing.Size(95, 31);
            this.btnShowAll.Text = "Show All";
            this.btnShowAll.TabIndex = 19;
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Location = new System.Drawing.Point(365, 88);
            this.dgvProducts.Size = new System.Drawing.Size(800, 418);
            this.dgvProducts.TabIndex = 20;
            this.dgvProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvProducts_CellFormatting);
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);
            // 
            // lblProductCount
            // 
            this.lblProductCount.AutoSize = true;
            this.lblProductCount.Location = new System.Drawing.Point(365, 512);
            this.lblProductCount.Text = "Showing 0 product(s)";
            this.lblProductCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblProductCount.Name = "lblProductCount";
            // 
            // grpCategoryDetails
            // 
            this.grpCategoryDetails.Controls.Add(this.lblCategoryId);
            this.grpCategoryDetails.Controls.Add(this.txtCategoryId);
            this.grpCategoryDetails.Controls.Add(this.lblCategoryName);
            this.grpCategoryDetails.Controls.Add(this.txtCategoryName);
            this.grpCategoryDetails.Controls.Add(this.lblDescription);
            this.grpCategoryDetails.Controls.Add(this.txtDescription);
            this.grpCategoryDetails.Controls.Add(this.btnAddCategory);
            this.grpCategoryDetails.Controls.Add(this.btnUpdateCategory);
            this.grpCategoryDetails.Controls.Add(this.btnDeleteCategory);
            this.grpCategoryDetails.Controls.Add(this.btnClearCategory);
            this.grpCategoryDetails.Location = new System.Drawing.Point(12, 10);
            this.grpCategoryDetails.Size = new System.Drawing.Size(340, 330);
            this.grpCategoryDetails.Text = "Category Details";
            this.grpCategoryDetails.TabIndex = 21;
            this.grpCategoryDetails.Name = "grpCategoryDetails";
            // 
            // lblCategoryId
            // 
            this.lblCategoryId.AutoSize = true;
            this.lblCategoryId.Location = new System.Drawing.Point(15, 35);
            this.lblCategoryId.Text = "Category ID:";
            this.lblCategoryId.Name = "lblCategoryId";
            // 
            // txtCategoryId
            // 
            this.txtCategoryId.Location = new System.Drawing.Point(120, 32);
            this.txtCategoryId.Size = new System.Drawing.Size(200, 25);
            this.txtCategoryId.TabIndex = 22;
            this.txtCategoryId.ReadOnly = true;
            this.txtCategoryId.BackColor = System.Drawing.SystemColors.Control;
            this.txtCategoryId.Name = "txtCategoryId";
            // 
            // lblCategoryName
            // 
            this.lblCategoryName.AutoSize = true;
            this.lblCategoryName.Location = new System.Drawing.Point(15, 75);
            this.lblCategoryName.Text = "Name:";
            this.lblCategoryName.Name = "lblCategoryName";
            // 
            // txtCategoryName
            // 
            this.txtCategoryName.Location = new System.Drawing.Point(120, 72);
            this.txtCategoryName.Size = new System.Drawing.Size(200, 25);
            this.txtCategoryName.TabIndex = 23;
            this.txtCategoryName.MaxLength = 100;
            this.txtCategoryName.Name = "txtCategoryName";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(15, 115);
            this.lblDescription.Text = "Description:";
            this.lblDescription.Name = "lblDescription";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(120, 112);
            this.txtDescription.Size = new System.Drawing.Size(200, 80);
            this.txtDescription.Multiline = true;
            this.txtDescription.MaxLength = 250;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.TabIndex = 24;
            this.txtDescription.Name = "txtDescription";
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.Location = new System.Drawing.Point(15, 220);
            this.btnAddCategory.Size = new System.Drawing.Size(150, 38);
            this.btnAddCategory.Text = "Add";
            this.btnAddCategory.TabIndex = 25;
            this.btnAddCategory.UseVisualStyleBackColor = true;
            this.btnAddCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAddCategory.ForeColor = System.Drawing.Color.White;
            this.btnAddCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCategory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            // 
            // btnUpdateCategory
            // 
            this.btnUpdateCategory.Location = new System.Drawing.Point(172, 220);
            this.btnUpdateCategory.Size = new System.Drawing.Size(150, 38);
            this.btnUpdateCategory.Text = "Update";
            this.btnUpdateCategory.TabIndex = 26;
            this.btnUpdateCategory.UseVisualStyleBackColor = true;
            this.btnUpdateCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnUpdateCategory.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateCategory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateCategory.Name = "btnUpdateCategory";
            this.btnUpdateCategory.Click += new System.EventHandler(this.btnUpdateCategory_Click);
            // 
            // btnDeleteCategory
            // 
            this.btnDeleteCategory.Location = new System.Drawing.Point(15, 267);
            this.btnDeleteCategory.Size = new System.Drawing.Size(150, 38);
            this.btnDeleteCategory.Text = "Delete";
            this.btnDeleteCategory.TabIndex = 27;
            this.btnDeleteCategory.UseVisualStyleBackColor = true;
            this.btnDeleteCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteCategory.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCategory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteCategory.Name = "btnDeleteCategory";
            this.btnDeleteCategory.Click += new System.EventHandler(this.btnDeleteCategory_Click);
            // 
            // btnClearCategory
            // 
            this.btnClearCategory.Location = new System.Drawing.Point(172, 267);
            this.btnClearCategory.Size = new System.Drawing.Size(150, 38);
            this.btnClearCategory.Text = "Clear";
            this.btnClearCategory.TabIndex = 28;
            this.btnClearCategory.UseVisualStyleBackColor = true;
            this.btnClearCategory.Name = "btnClearCategory";
            this.btnClearCategory.Click += new System.EventHandler(this.btnClearCategory_Click);
            // 
            // dgvCategories
            // 
            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.AllowUserToDeleteRows = false;
            this.dgvCategories.AllowUserToResizeRows = false;
            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategories.MultiSelect = false;
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.RowHeadersVisible = false;
            this.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.Location = new System.Drawing.Point(365, 16);
            this.dgvCategories.Size = new System.Drawing.Size(800, 490);
            this.dgvCategories.TabIndex = 29;
            this.dgvCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.SelectionChanged += new System.EventHandler(this.dgvCategories_SelectionChanged);
            // 
            // btnRefreshStats
            // 
            this.btnRefreshStats.Location = new System.Drawing.Point(12, 12);
            this.btnRefreshStats.Size = new System.Drawing.Size(190, 36);
            this.btnRefreshStats.Text = "Refresh Statistics";
            this.btnRefreshStats.TabIndex = 30;
            this.btnRefreshStats.UseVisualStyleBackColor = true;
            this.btnRefreshStats.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshStats.Name = "btnRefreshStats";
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);
            // 
            // grpSummary
            // 
            this.grpSummary.Controls.Add(this.lblTotalProductsCaption);
            this.grpSummary.Controls.Add(this.lblTotalProductsValue);
            this.grpSummary.Controls.Add(this.lblTotalQuantityCaption);
            this.grpSummary.Controls.Add(this.lblTotalQuantityValue);
            this.grpSummary.Controls.Add(this.lblTotalValueCaption);
            this.grpSummary.Controls.Add(this.lblTotalValueValue);
            this.grpSummary.Controls.Add(this.lblAveragePriceCaption);
            this.grpSummary.Controls.Add(this.lblAveragePriceValue);
            this.grpSummary.Controls.Add(this.lblStdDevCaption);
            this.grpSummary.Controls.Add(this.lblStdDevValue);
            this.grpSummary.Controls.Add(this.lblMostExpensiveCaption);
            this.grpSummary.Controls.Add(this.lblMostExpensiveValue);
            this.grpSummary.Controls.Add(this.lblCheapestCaption);
            this.grpSummary.Controls.Add(this.lblCheapestValue);
            this.grpSummary.Controls.Add(this.lblHighestValueCaption);
            this.grpSummary.Controls.Add(this.lblHighestValueValue);
            this.grpSummary.Controls.Add(this.lblLowStockCaption);
            this.grpSummary.Controls.Add(this.lblLowStockValue);
            this.grpSummary.Controls.Add(this.lblOutOfStockCaption);
            this.grpSummary.Controls.Add(this.lblOutOfStockValue);
            this.grpSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpSummary.Location = new System.Drawing.Point(12, 58);
            this.grpSummary.Size = new System.Drawing.Size(470, 448);
            this.grpSummary.Text = "Inventory Summary (calculated in C#)";
            this.grpSummary.TabIndex = 31;
            this.grpSummary.Name = "grpSummary";
            // 
            // lblTotalProductsCaption
            // 
            this.lblTotalProductsCaption.AutoSize = false;
            this.lblTotalProductsCaption.Size = new System.Drawing.Size(160, 22);
            this.lblTotalProductsCaption.Location = new System.Drawing.Point(15, 35);
            this.lblTotalProductsCaption.Text = "Total products:";
            this.lblTotalProductsCaption.Name = "lblTotalProductsCaption";
            // 
            // lblTotalProductsValue
            // 
            this.lblTotalProductsValue.AutoSize = false;
            this.lblTotalProductsValue.Size = new System.Drawing.Size(285, 22);
            this.lblTotalProductsValue.Location = new System.Drawing.Point(175, 35);
            this.lblTotalProductsValue.Text = "-";
            this.lblTotalProductsValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalProductsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblTotalProductsValue.Name = "lblTotalProductsValue";
            // 
            // lblTotalQuantityCaption
            // 
            this.lblTotalQuantityCaption.AutoSize = false;
            this.lblTotalQuantityCaption.Size = new System.Drawing.Size(160, 22);
            this.lblTotalQuantityCaption.Location = new System.Drawing.Point(15, 75);
            this.lblTotalQuantityCaption.Text = "Total quantity:";
            this.lblTotalQuantityCaption.Name = "lblTotalQuantityCaption";
            // 
            // lblTotalQuantityValue
            // 
            this.lblTotalQuantityValue.AutoSize = false;
            this.lblTotalQuantityValue.Size = new System.Drawing.Size(285, 22);
            this.lblTotalQuantityValue.Location = new System.Drawing.Point(175, 75);
            this.lblTotalQuantityValue.Text = "-";
            this.lblTotalQuantityValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalQuantityValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblTotalQuantityValue.Name = "lblTotalQuantityValue";
            // 
            // lblTotalValueCaption
            // 
            this.lblTotalValueCaption.AutoSize = false;
            this.lblTotalValueCaption.Size = new System.Drawing.Size(160, 22);
            this.lblTotalValueCaption.Location = new System.Drawing.Point(15, 115);
            this.lblTotalValueCaption.Text = "Total stock value:";
            this.lblTotalValueCaption.Name = "lblTotalValueCaption";
            // 
            // lblTotalValueValue
            // 
            this.lblTotalValueValue.AutoSize = false;
            this.lblTotalValueValue.Size = new System.Drawing.Size(285, 22);
            this.lblTotalValueValue.Location = new System.Drawing.Point(175, 115);
            this.lblTotalValueValue.Text = "-";
            this.lblTotalValueValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalValueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblTotalValueValue.Name = "lblTotalValueValue";
            // 
            // lblAveragePriceCaption
            // 
            this.lblAveragePriceCaption.AutoSize = false;
            this.lblAveragePriceCaption.Size = new System.Drawing.Size(160, 22);
            this.lblAveragePriceCaption.Location = new System.Drawing.Point(15, 155);
            this.lblAveragePriceCaption.Text = "Average price:";
            this.lblAveragePriceCaption.Name = "lblAveragePriceCaption";
            // 
            // lblAveragePriceValue
            // 
            this.lblAveragePriceValue.AutoSize = false;
            this.lblAveragePriceValue.Size = new System.Drawing.Size(285, 22);
            this.lblAveragePriceValue.Location = new System.Drawing.Point(175, 155);
            this.lblAveragePriceValue.Text = "-";
            this.lblAveragePriceValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAveragePriceValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblAveragePriceValue.Name = "lblAveragePriceValue";
            // 
            // lblStdDevCaption
            // 
            this.lblStdDevCaption.AutoSize = false;
            this.lblStdDevCaption.Size = new System.Drawing.Size(160, 22);
            this.lblStdDevCaption.Location = new System.Drawing.Point(15, 195);
            this.lblStdDevCaption.Text = "Price std. deviation:";
            this.lblStdDevCaption.Name = "lblStdDevCaption";
            // 
            // lblStdDevValue
            // 
            this.lblStdDevValue.AutoSize = false;
            this.lblStdDevValue.Size = new System.Drawing.Size(285, 22);
            this.lblStdDevValue.Location = new System.Drawing.Point(175, 195);
            this.lblStdDevValue.Text = "-";
            this.lblStdDevValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStdDevValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblStdDevValue.Name = "lblStdDevValue";
            // 
            // lblMostExpensiveCaption
            // 
            this.lblMostExpensiveCaption.AutoSize = false;
            this.lblMostExpensiveCaption.Size = new System.Drawing.Size(160, 22);
            this.lblMostExpensiveCaption.Location = new System.Drawing.Point(15, 235);
            this.lblMostExpensiveCaption.Text = "Most expensive:";
            this.lblMostExpensiveCaption.Name = "lblMostExpensiveCaption";
            // 
            // lblMostExpensiveValue
            // 
            this.lblMostExpensiveValue.AutoSize = false;
            this.lblMostExpensiveValue.Size = new System.Drawing.Size(285, 22);
            this.lblMostExpensiveValue.Location = new System.Drawing.Point(175, 235);
            this.lblMostExpensiveValue.Text = "-";
            this.lblMostExpensiveValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostExpensiveValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblMostExpensiveValue.Name = "lblMostExpensiveValue";
            // 
            // lblCheapestCaption
            // 
            this.lblCheapestCaption.AutoSize = false;
            this.lblCheapestCaption.Size = new System.Drawing.Size(160, 22);
            this.lblCheapestCaption.Location = new System.Drawing.Point(15, 275);
            this.lblCheapestCaption.Text = "Cheapest:";
            this.lblCheapestCaption.Name = "lblCheapestCaption";
            // 
            // lblCheapestValue
            // 
            this.lblCheapestValue.AutoSize = false;
            this.lblCheapestValue.Size = new System.Drawing.Size(285, 22);
            this.lblCheapestValue.Location = new System.Drawing.Point(175, 275);
            this.lblCheapestValue.Text = "-";
            this.lblCheapestValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheapestValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblCheapestValue.Name = "lblCheapestValue";
            // 
            // lblHighestValueCaption
            // 
            this.lblHighestValueCaption.AutoSize = false;
            this.lblHighestValueCaption.Size = new System.Drawing.Size(160, 22);
            this.lblHighestValueCaption.Location = new System.Drawing.Point(15, 315);
            this.lblHighestValueCaption.Text = "Highest stock value:";
            this.lblHighestValueCaption.Name = "lblHighestValueCaption";
            // 
            // lblHighestValueValue
            // 
            this.lblHighestValueValue.AutoSize = false;
            this.lblHighestValueValue.Size = new System.Drawing.Size(285, 22);
            this.lblHighestValueValue.Location = new System.Drawing.Point(175, 315);
            this.lblHighestValueValue.Text = "-";
            this.lblHighestValueValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighestValueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblHighestValueValue.Name = "lblHighestValueValue";
            // 
            // lblLowStockCaption
            // 
            this.lblLowStockCaption.AutoSize = false;
            this.lblLowStockCaption.Size = new System.Drawing.Size(160, 22);
            this.lblLowStockCaption.Location = new System.Drawing.Point(15, 355);
            this.lblLowStockCaption.Text = "Low stock (<= 5):";
            this.lblLowStockCaption.Name = "lblLowStockCaption";
            // 
            // lblLowStockValue
            // 
            this.lblLowStockValue.AutoSize = false;
            this.lblLowStockValue.Size = new System.Drawing.Size(285, 22);
            this.lblLowStockValue.Location = new System.Drawing.Point(175, 355);
            this.lblLowStockValue.Text = "-";
            this.lblLowStockValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblLowStockValue.Name = "lblLowStockValue";
            // 
            // lblOutOfStockCaption
            // 
            this.lblOutOfStockCaption.AutoSize = false;
            this.lblOutOfStockCaption.Size = new System.Drawing.Size(160, 22);
            this.lblOutOfStockCaption.Location = new System.Drawing.Point(15, 395);
            this.lblOutOfStockCaption.Text = "Out of stock:";
            this.lblOutOfStockCaption.Name = "lblOutOfStockCaption";
            // 
            // lblOutOfStockValue
            // 
            this.lblOutOfStockValue.AutoSize = false;
            this.lblOutOfStockValue.Size = new System.Drawing.Size(285, 22);
            this.lblOutOfStockValue.Location = new System.Drawing.Point(175, 395);
            this.lblOutOfStockValue.Text = "-";
            this.lblOutOfStockValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutOfStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(96)))));
            this.lblOutOfStockValue.Name = "lblOutOfStockValue";
            // 
            // grpCategoryStats
            // 
            this.grpCategoryStats.Controls.Add(this.dgvCategoryStats);
            this.grpCategoryStats.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCategoryStats.Location = new System.Drawing.Point(495, 58);
            this.grpCategoryStats.Size = new System.Drawing.Size(670, 448);
            this.grpCategoryStats.Text = "Stock Value per Category";
            this.grpCategoryStats.TabIndex = 32;
            this.grpCategoryStats.Name = "grpCategoryStats";
            // 
            // dgvCategoryStats
            // 
            this.dgvCategoryStats.AllowUserToAddRows = false;
            this.dgvCategoryStats.AllowUserToDeleteRows = false;
            this.dgvCategoryStats.AllowUserToResizeRows = false;
            this.dgvCategoryStats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategoryStats.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategoryStats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategoryStats.MultiSelect = false;
            this.dgvCategoryStats.ReadOnly = true;
            this.dgvCategoryStats.RowHeadersVisible = false;
            this.dgvCategoryStats.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategoryStats.Location = new System.Drawing.Point(3, 21);
            this.dgvCategoryStats.Size = new System.Drawing.Size(664, 424);
            this.dgvCategoryStats.TabIndex = 33;
            this.dgvCategoryStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCategoryStats.Name = "dgvCategoryStats";
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 639);
            this.statusStrip.Size = new System.Drawing.Size(1184, 22);
            this.statusStrip.Name = "statusStrip";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(39, 17);
            this.lblStatus.Text = "Ready";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Store Inventory Management System";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpCategoryStats.ResumeLayout(false);
            this.grpCategoryStats.PerformLayout();
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            this.grpCategoryDetails.ResumeLayout(false);
            this.grpCategoryDetails.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpProductDetails.ResumeLayout(false);
            this.grpProductDetails.PerformLayout();
            this.tabStatistics.ResumeLayout(false);
            this.tabStatistics.PerformLayout();
            this.tabCategories.ResumeLayout(false);
            this.tabCategories.PerformLayout();
            this.tabProducts.ResumeLayout(false);
            this.tabProducts.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategoryStats)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabProducts;
        private System.Windows.Forms.TabPage tabCategories;
        private System.Windows.Forms.TabPage tabStatistics;
        private System.Windows.Forms.GroupBox grpProductDetails;
        private System.Windows.Forms.Label lblProductId;
        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnUpdateProduct;
        private System.Windows.Forms.Button btnDeleteProduct;
        private System.Windows.Forms.Button btnClearProduct;
        private System.Windows.Forms.Label lblProductHint;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblProductCount;
        private System.Windows.Forms.GroupBox grpCategoryDetails;
        private System.Windows.Forms.Label lblCategoryId;
        private System.Windows.Forms.TextBox txtCategoryId;
        private System.Windows.Forms.Label lblCategoryName;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.Button btnUpdateCategory;
        private System.Windows.Forms.Button btnDeleteCategory;
        private System.Windows.Forms.Button btnClearCategory;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.Button btnRefreshStats;
        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.Label lblTotalProductsCaption;
        private System.Windows.Forms.Label lblTotalProductsValue;
        private System.Windows.Forms.Label lblTotalQuantityCaption;
        private System.Windows.Forms.Label lblTotalQuantityValue;
        private System.Windows.Forms.Label lblTotalValueCaption;
        private System.Windows.Forms.Label lblTotalValueValue;
        private System.Windows.Forms.Label lblAveragePriceCaption;
        private System.Windows.Forms.Label lblAveragePriceValue;
        private System.Windows.Forms.Label lblStdDevCaption;
        private System.Windows.Forms.Label lblStdDevValue;
        private System.Windows.Forms.Label lblMostExpensiveCaption;
        private System.Windows.Forms.Label lblMostExpensiveValue;
        private System.Windows.Forms.Label lblCheapestCaption;
        private System.Windows.Forms.Label lblCheapestValue;
        private System.Windows.Forms.Label lblHighestValueCaption;
        private System.Windows.Forms.Label lblHighestValueValue;
        private System.Windows.Forms.Label lblLowStockCaption;
        private System.Windows.Forms.Label lblLowStockValue;
        private System.Windows.Forms.Label lblOutOfStockCaption;
        private System.Windows.Forms.Label lblOutOfStockValue;
        private System.Windows.Forms.GroupBox grpCategoryStats;
        private System.Windows.Forms.DataGridView dgvCategoryStats;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
