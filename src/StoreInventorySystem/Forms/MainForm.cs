using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using StoreInventorySystem.Data;
using StoreInventorySystem.Models;
using StoreInventorySystem.Services;

namespace StoreInventorySystem.Forms
{
    /// <summary>
    /// Main window: Products (CRUD + search), Categories (CRUD) and Statistics.
    /// The form only handles the UI; database work is done by the repository classes.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly CategoryRepository _categoryRepository = new CategoryRepository();

        // Prevents SelectionChanged from refilling the form while the grid is being reloaded
        private bool _isLoading;

        public MainForm()
        {
            InitializeComponent();
        }

        // =====================================================================
        //  Form load
        // =====================================================================
        private void MainForm_Load(object sender, EventArgs e)
        {
            SetupProductGrid();
            SetupCategoryGrid();
            SetupStatisticsGrid();

            string error;
            if (!DbHelper.TestConnection(out error))
            {
                SetStatus("Not connected to the database.", true);
                MessageBox.Show(
                    "Could not connect to SQL Server.\n\n" + error +
                    "\n\n1) Run database/schema_and_data.sql in SSMS.\n" +
                    "2) Check the server name in App.config (e.g. .\\SQLEXPRESS).",
                    "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                ReloadAll();
                SetStatus("Connected to ProjectDB.", false);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        private void ReloadAll()
        {
            LoadCategories();
            LoadProducts(_productRepository.GetAll());
            RefreshStatistics();
        }

        // =====================================================================
        //  Grid setup (columns are defined manually for clean headers/format)
        // =====================================================================
        private void SetupProductGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            AddColumn(dgvProducts, "ProductID", "ID", 50, null);
            AddColumn(dgvProducts, "ProductName", "Product Name", 200, null);
            AddColumn(dgvProducts, "CategoryName", "Category", 120, null);
            AddColumn(dgvProducts, "Price", "Price (SAR)", 95, "N2");
            AddColumn(dgvProducts, "Quantity", "Quantity", 75, "N0");
            AddColumn(dgvProducts, "TotalValue", "Total Value (SAR)", 120, "N2");
        }

        private void SetupCategoryGrid()
        {
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.Columns.Clear();
            AddColumn(dgvCategories, "CategoryID", "ID", 50, null);
            AddColumn(dgvCategories, "CategoryName", "Category Name", 180, null);
            AddColumn(dgvCategories, "Description", "Description", 400, null);
        }

        private void SetupStatisticsGrid()
        {
            dgvCategoryStats.AutoGenerateColumns = false;
            dgvCategoryStats.Columns.Clear();
            AddColumn(dgvCategoryStats, "CategoryName", "Category", 150, null);
            AddColumn(dgvCategoryStats, "ProductCount", "Products", 80, "N0");
            AddColumn(dgvCategoryStats, "TotalQuantity", "Quantity", 80, "N0");
            AddColumn(dgvCategoryStats, "TotalValue", "Stock Value (SAR)", 140, "N2");
            AddColumn(dgvCategoryStats, "PercentOfTotal", "% of Total", 90, "N2");
        }

        private static void AddColumn(DataGridView grid, string property, string header, int width, string format)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.Name = "col" + property;
            column.HeaderText = header;
            column.FillWeight = width;
            if (format != null)
            {
                column.DefaultCellStyle.Format = format;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            grid.Columns.Add(column);
        }

        // =====================================================================
        //  PRODUCTS  -  load / select
        // =====================================================================
        private void LoadProducts(List<Product> products)
        {
            _isLoading = true;
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = products;
            dgvProducts.ClearSelection();
            _isLoading = false;

            lblProductCount.Text = "Showing " + products.Count + " product(s)";
            ClearProductForm();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading || dgvProducts.CurrentRow == null || !dgvProducts.CurrentRow.Selected)
                return;

            Product product = dgvProducts.CurrentRow.DataBoundItem as Product;
            if (product == null) return;

            txtProductId.Text = product.ProductID.ToString();
            txtProductName.Text = product.ProductName;
            numPrice.Value = Math.Min(product.Price, numPrice.Maximum);
            numQuantity.Value = Math.Min(product.Quantity, numQuantity.Maximum);
            cmbCategory.SelectedValue = product.CategoryID;
        }

        /// <summary>Colors low-stock rows (light red) and out-of-stock rows (stronger red).</summary>
        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Product product = dgvProducts.Rows[e.RowIndex].DataBoundItem as Product;
            if (product == null) return;

            if (product.Quantity == 0)
                e.CellStyle.BackColor = Color.FromArgb(248, 200, 200);
            else if (product.IsLowStock)
                e.CellStyle.BackColor = Color.FromArgb(255, 235, 235);
        }

        // =====================================================================
        //  PRODUCTS  -  INSERT
        // =====================================================================
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                Product product = ReadProductFromForm();
                int newId = _productRepository.Add(product);

                LoadProducts(_productRepository.GetAll());
                RefreshStatistics();
                SelectRowById(dgvProducts, "ProductID", newId);
                SetStatus("Product added successfully (ID = " + newId + ").", false);
            }
            catch (ArgumentException ex)          // validation error from the Product class
            {
                ShowWarning(ex.Message);
            }
            catch (SqlException ex)               // database error
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)                  // anything else
            {
                ShowUnexpectedError(ex);
            }
        }

        // =====================================================================
        //  PRODUCTS  -  UPDATE
        // =====================================================================
        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GetSelectedId(txtProductId, "product");
                Product product = ReadProductFromForm();
                product.ProductID = id;

                if (!_productRepository.Update(product))
                {
                    ShowWarning("The product was not found. It may have been deleted.");
                    return;
                }

                LoadProducts(_productRepository.GetAll());
                RefreshStatistics();
                SelectRowById(dgvProducts, "ProductID", id);
                SetStatus("Product updated successfully (ID = " + id + ").", false);
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        // =====================================================================
        //  PRODUCTS  -  DELETE
        // =====================================================================
        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GetSelectedId(txtProductId, "product");

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete \"" + txtProductName.Text + "\"?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes) return;

                if (_productRepository.Delete(id))
                    SetStatus("Product deleted successfully (ID = " + id + ").", false);
                else
                    ShowWarning("The product was not found. It may have been deleted already.");

                LoadProducts(_productRepository.GetAll());
                RefreshStatistics();
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        private void btnClearProduct_Click(object sender, EventArgs e)
        {
            dgvProducts.ClearSelection();
            ClearProductForm();
        }

        // =====================================================================
        //  PRODUCTS  -  SEARCH (SELECT with WHERE)
        // =====================================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                int? categoryId = null;
                if (cmbFilterCategory.SelectedValue is int && (int)cmbFilterCategory.SelectedValue > 0)
                    categoryId = (int)cmbFilterCategory.SelectedValue;

                List<Product> results = _productRepository.Search(txtSearch.Text, categoryId);
                LoadProducts(results);
                SetStatus("Search finished: " + results.Count + " result(s).", false);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click(sender, EventArgs.Empty);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Clear();
                if (cmbFilterCategory.Items.Count > 0) cmbFilterCategory.SelectedIndex = 0;
                LoadProducts(_productRepository.GetAll());
                SetStatus("Showing all products.", false);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        // =====================================================================
        //  CATEGORIES  -  load / select
        // =====================================================================
        private void LoadCategories()
        {
            List<Category> categories = _categoryRepository.GetAll();

            _isLoading = true;
            dgvCategories.DataSource = null;
            dgvCategories.DataSource = categories;
            dgvCategories.ClearSelection();
            _isLoading = false;

            // Category combo in the product form
            cmbCategory.DataSource = null;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            cmbCategory.DataSource = new List<Category>(categories);
            cmbCategory.SelectedIndex = -1;

            // Filter combo with an extra "All" item (ID = 0)
            List<Category> filterItems = new List<Category>();
            filterItems.Add(new Category(0, "(All Categories)", string.Empty));
            filterItems.AddRange(categories);
            cmbFilterCategory.DataSource = null;
            cmbFilterCategory.DisplayMember = "CategoryName";
            cmbFilterCategory.ValueMember = "CategoryID";
            cmbFilterCategory.DataSource = filterItems;

            ClearCategoryForm();
        }

        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading || dgvCategories.CurrentRow == null || !dgvCategories.CurrentRow.Selected)
                return;

            Category category = dgvCategories.CurrentRow.DataBoundItem as Category;
            if (category == null) return;

            txtCategoryId.Text = category.CategoryID.ToString();
            txtCategoryName.Text = category.CategoryName;
            txtDescription.Text = category.Description;
        }

        // =====================================================================
        //  CATEGORIES  -  INSERT / UPDATE / DELETE
        // =====================================================================
        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            try
            {
                Category category = new Category(txtCategoryName.Text, txtDescription.Text);
                int newId = _categoryRepository.Add(category);

                ReloadAll();
                SelectRowById(dgvCategories, "CategoryID", newId);
                SetStatus("Category added successfully (ID = " + newId + ").", false);
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GetSelectedId(txtCategoryId, "category");
                Category category = new Category(id, txtCategoryName.Text, txtDescription.Text);

                if (!_categoryRepository.Update(category))
                {
                    ShowWarning("The category was not found. It may have been deleted.");
                    return;
                }

                ReloadAll();
                SelectRowById(dgvCategories, "CategoryID", id);
                SetStatus("Category updated successfully (ID = " + id + ").", false);
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GetSelectedId(txtCategoryId, "category");

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete the category \"" + txtCategoryName.Text + "\"?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes) return;

                if (_categoryRepository.Delete(id))
                    SetStatus("Category deleted successfully (ID = " + id + ").", false);

                ReloadAll();
            }
            catch (InvalidOperationException ex)  // category still has products
            {
                ShowWarning(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        private void btnClearCategory_Click(object sender, EventArgs e)
        {
            dgvCategories.ClearSelection();
            ClearCategoryForm();
        }

        // =====================================================================
        //  STATISTICS  (calculated in C# by InventoryStatistics)
        // =====================================================================
        private void btnRefreshStats_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshStatistics();
                SetStatus("Statistics refreshed.", false);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        }

        private void RefreshStatistics()
        {
            InventoryStatistics stats = new InventoryStatistics(_productRepository.GetAll());

            lblTotalProductsValue.Text = stats.ProductCount.ToString("N0");
            lblTotalQuantityValue.Text = stats.TotalQuantity.ToString("N0") + " units";
            lblTotalValueValue.Text = stats.TotalInventoryValue.ToString("N2") + " SAR";
            lblAveragePriceValue.Text = stats.AveragePrice.ToString("N2") + " SAR";
            lblStdDevValue.Text = stats.PriceStandardDeviation.ToString("N2") + " SAR";
            lblMostExpensiveValue.Text = DescribeProduct(stats.MostExpensiveProduct, false);
            lblCheapestValue.Text = DescribeProduct(stats.CheapestProduct, false);
            lblHighestValueValue.Text = DescribeProduct(stats.HighestValueProduct, true);
            lblLowStockValue.Text = stats.LowStockCount + " product(s)";
            lblOutOfStockValue.Text = stats.OutOfStockCount + " product(s)";

            dgvCategoryStats.DataSource = null;
            dgvCategoryStats.DataSource = stats.CategoryBreakdown;
            dgvCategoryStats.ClearSelection();
        }

        private static string DescribeProduct(Product product, bool showTotalValue)
        {
            if (product == null) return "-";
            decimal amount = showTotalValue ? product.TotalValue : product.Price;
            return product.ProductName + "  (" + amount.ToString("N2") + " SAR)";
        }

        // =====================================================================
        //  Helpers
        // =====================================================================
        /// <summary>Builds a Product object from the input controls (validation happens in the class).</summary>
        private Product ReadProductFromForm()
        {
            if (!(cmbCategory.SelectedValue is int))
                throw new ArgumentException("Please select a category.");

            return new Product(
                txtProductName.Text,
                numPrice.Value,
                (int)numQuantity.Value,
                (int)cmbCategory.SelectedValue);
        }

        private static int GetSelectedId(TextBox idBox, string itemName)
        {
            int id;
            if (!int.TryParse(idBox.Text, out id) || id <= 0)
                throw new ArgumentException("Please select a " + itemName + " from the table first.");
            return id;
        }

        private static void SelectRowById(DataGridView grid, string idProperty, int id)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                object item = row.DataBoundItem;
                if (item == null) continue;
                object value = item.GetType().GetProperty(idProperty).GetValue(item, null);
                if (value is int && (int)value == id)
                {
                    grid.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    grid.FirstDisplayedScrollingRowIndex = row.Index;
                    return;
                }
            }
        }

        private void ClearProductForm()
        {
            txtProductId.Clear();
            txtProductName.Clear();
            numPrice.Value = 0;
            numQuantity.Value = 0;
            cmbCategory.SelectedIndex = -1;
            txtProductName.Focus();
        }

        private void ClearCategoryForm()
        {
            txtCategoryId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        private void SetStatus(string message, bool isError)
        {
            lblStatus.Text = DateTime.Now.ToString("HH:mm:ss") + "  -  " + message;
            lblStatus.ForeColor = isError ? Color.Firebrick : Color.DarkGreen;
        }

        private void ShowWarning(string message)
        {
            SetStatus(message, true);
            MessageBox.Show(message, "Check Your Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Translates common SQL Server error numbers into clear messages.</summary>
        private void ShowDatabaseError(SqlException ex)
        {
            string message;
            switch (ex.Number)
            {
                case 547:   // FOREIGN KEY or CHECK constraint violation
                    message = "The operation violates a database rule (Foreign Key / Check constraint).";
                    break;
                case 2627:  // UNIQUE / PRIMARY KEY violation
                case 2601:  // duplicate key in unique index
                    message = "This name already exists. Please enter a different name.";
                    break;
                case 4060:  // cannot open database
                    message = "Database 'ProjectDB' was not found. Run database/schema_and_data.sql first.";
                    break;
                case 18456: // login failed
                    message = "Login to SQL Server failed. Check the connection string in App.config.";
                    break;
                case -2:    // timeout
                    message = "The database did not respond in time. Please try again.";
                    break;
                case 2:
                case 53:
                case -1:    // server not found / not reachable
                    message = "Cannot reach SQL Server. Check that the server is running and the name in App.config is correct.";
                    break;
                default:
                    message = ex.Message;
                    break;
            }

            SetStatus("Database error " + ex.Number + ".", true);
            MessageBox.Show(message + "\n\n(SQL Error " + ex.Number + ")",
                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowUnexpectedError(Exception ex)
        {
            SetStatus("Unexpected error.", true);
            MessageBox.Show("An unexpected error occurred:\n\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
