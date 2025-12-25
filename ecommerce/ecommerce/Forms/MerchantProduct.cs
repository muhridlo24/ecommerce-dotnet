using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO; // Required for Path
using System.Windows.Forms;
using System.Data.SQLite;
using ecommerce.Models;
using ecommerce.Forms;
using ecommerce.Core;

namespace ecommerce.Forms
{
    public partial class MerchantProduct : Form
    {
        private string connectionString;
        private string dbDir;
        private string dbPathFull;
        private string baseDir;

        // TRACKING VARIABLE: 
        // 0 = New Product (Insert mode)
        // >0 = Existing Product ID (Update mode)
        private int _currentProductId = 0;

        public MerchantProduct()
        {
            InitializeComponent();

            // Dynamic Path Logic
            baseDir = "C:/Users/Muhammad Ridlo/OneDrive/project/ecommerce/ecommerce/";
            dbDir = Path.Combine(baseDir, "Database");
            dbPathFull = Path.Combine(dbDir, "ecommerce.db");
            connectionString = $"Data Source={dbPathFull};Version=3;";

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            SetupGrid();
            LoadProductData();
        }

        // ---------------------------------------------------------
        // 1. SETUP GRID
        // ---------------------------------------------------------
        private void SetupGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // -- ID Column (Hidden) --
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                Name = "Id",
                HeaderText = "ID",
                Visible = false
            });

            // -- Name Column --
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                Name = "Name",
                HeaderText = "Product Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // -- Description Column --
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description",
                Name = "Description",
                HeaderText = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // -- Price Column --
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                Name = "Price",
                HeaderText = "Price",
                DefaultCellStyle = { Format = "C2" },
                Width = 100
            });

            // -- Stock Column --
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Stock",
                Name = "Stock",
                HeaderText = "Stock",
                Width = 80
            });

            // -- EDIT BUTTON --
            DataGridViewButtonColumn editBtn = new DataGridViewButtonColumn();
            editBtn.HeaderText = "Edit";
            editBtn.Name = "btnEdit";
            editBtn.Text = "✏️ Edit";
            editBtn.UseColumnTextForButtonValue = true;
            editBtn.Width = 70;
            dataGridView1.Columns.Add(editBtn);

            // -- DELETE BUTTON --
            DataGridViewButtonColumn delBtn = new DataGridViewButtonColumn();
            delBtn.HeaderText = "Delete";
            delBtn.Name = "btnDelete";
            delBtn.Text = "🗑️ Delete";
            delBtn.UseColumnTextForButtonValue = true;
            delBtn.Width = 80;
            delBtn.DefaultCellStyle.ForeColor = Color.Red;
            dataGridView1.Columns.Add(delBtn);

            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
        }

        // ---------------------------------------------------------
        // 2. LOAD DATA (Fixed: Added Description to Select)
        // ---------------------------------------------------------
        private void LoadProductData()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // FIX: Added 'Description' to the SELECT statement
                    string sql = "SELECT Id, Name, Description, Price, Stock FROM Products";

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading products: " + ex.Message);
                }
            }
        }

        // ---------------------------------------------------------
        // 3. HANDLE GRID CLICKS
        // ---------------------------------------------------------
        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int clickedProductId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Id"].Value);

            // -- EDIT LOGIC --
            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                // Retrieve data safely
                string name = dataGridView1.Rows[e.RowIndex].Cells["Name"].Value?.ToString() ?? "";
                string description = dataGridView1.Rows[e.RowIndex].Cells["Description"].Value?.ToString() ?? "";
                string price = dataGridView1.Rows[e.RowIndex].Cells["Price"].Value?.ToString() ?? "0";
                string stock = dataGridView1.Rows[e.RowIndex].Cells["Stock"].Value?.ToString() ?? "0";

                // Fill TextBoxes
                txtProductName.Text = name;
                txtDescription.Text = description;
                txtPrice.Text = price;
                txtStock.Text = stock;

                _currentProductId = clickedProductId;
                button1.Text = "Update Product";
            }

            // -- DELETE LOGIC --
            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DeleteProduct(clickedProductId);
                }
            }
        }

        // ---------------------------------------------------------
        // 4. SAVE / UPDATE (Fixed SQL Syntax)
        // ---------------------------------------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text)) { MessageBox.Show("Name required."); return; }
            if (!decimal.TryParse(txtPrice.Text, out decimal price)) { MessageBox.Show("Invalid Price."); return; }
            if (!int.TryParse(txtStock.Text, out int stock)) { MessageBox.Show("Invalid Stock."); return; }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql;

                    if (_currentProductId == 0)
                    {
                        // INSERT NEW: 
                        // FIX: Removed duplicate 'Description' column from SQL
                        sql = @"INSERT INTO Products (Name, Description, Price, Stock, CreatedAt, Rating) 
                                VALUES (@name, @description, @price, @stock, @date, 0)";
                    }
                    else
                    {
                        // UPDATE EXISTING:
                        // FIX: Added 'Description = @description' to the update logic
                        sql = @"UPDATE Products 
                                SET Name = @name, Description = @description, Price = @price, Stock = @stock 
                                WHERE Id = @id";
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                        if (_currentProductId > 0)
                        {
                            cmd.Parameters.AddWithValue("@id", _currentProductId);
                        }

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(_currentProductId == 0 ? "Product Added!" : "Product Updated!");
                    LoadProductData();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving: " + ex.Message);
                }
            }
        }

        private void DeleteProduct(int id)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM Products WHERE Id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadProductData();
                    MessageBox.Show("Deleted.");
                    ClearForm();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void ClearForm()
        {
            txtProductName.Clear();
            txtDescription.Clear(); // FIX: Clear description box
            txtPrice.Clear();
            txtStock.Clear();
            _currentProductId = 0;
            button1.Text = "Add Product";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Session.Username = null;
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Duplicate event handler - can be ignored or removed
        }
    }
}