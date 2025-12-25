using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Data.SQLite;
using ecommerce.Models;
using ecommerce.Core;

namespace ecommerce.Forms
{
    public partial class AdminForm : Form
    {
        private string connectionString;
        private string dbDir;
        private string dbPathFull;
        private string baseDir;

        // TRACKING VARIABLE: 
        // 0 = New User (Insert mode)
        // >0 = Existing User ID (Update mode)
        private int _currentUserId = 0;

        public AdminForm()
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
            LoadUserData();
        }

        // ---------------------------------------------------------
        // 1. SETUP GRID FOR USERS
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

            // -- Username Column --
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Username",
                Name = "Username",
                HeaderText = "Username",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // -- Email Column --
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                Name = "Email",
                HeaderText = "Email",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // -- PasswordHash Column --
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PasswordHash",
                Name = "PasswordHash",
                HeaderText = "PasswordHash",
                Width = 120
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

            // Ensure event is linked
            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
        }

        // ---------------------------------------------------------
        // 2. LOAD DATA FROM USERS TABLE
        // ---------------------------------------------------------
        private void LoadUserData()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT Id, Username, PasswordHash, Email FROM Users";

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading users: " + ex.Message);
                }
            }
        }

        // ---------------------------------------------------------
        // 3. HANDLE GRID CLICKS
        // ---------------------------------------------------------
        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Check if column index is valid before accessing
            if (e.ColumnIndex < 0 || e.ColumnIndex >= dataGridView1.Columns.Count) return;

            int clickedUserId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Id"].Value);

            // -- EDIT LOGIC --
            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                string username = dataGridView1.Rows[e.RowIndex].Cells["Username"].Value?.ToString() ?? "";
                string PasswordHash = dataGridView1.Rows[e.RowIndex].Cells["PasswordHash"].Value?.ToString() ?? "";
                string email = dataGridView1.Rows[e.RowIndex].Cells["Email"].Value?.ToString() ?? "";

                // Fill TextBoxes
                txtUsername.Text = username;
                txtPasswordHash.Text = PasswordHash;
                txtEmail.Text = email;

                _currentUserId = clickedUserId;
                button1.Text = "Update User";
            }

            // -- DELETE LOGIC --
            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                if (MessageBox.Show("Delete this User?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DeleteUser(clickedUserId);
                }
            }
        }

        // ---------------------------------------------------------
        // 4. SAVE / UPDATE USER (FIXED)
        // ---------------------------------------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            // A. Basic Validation
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) { MessageBox.Show("Username required."); return; }
            if (string.IsNullOrWhiteSpace(txtPasswordHash.Text)) { MessageBox.Show("PasswordHash required."); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { MessageBox.Show("Email required."); return; }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // B. DUPLICATE CHECK (This fixes the "Constraint Failed" error)
                    // We check if Username OR Email exists. 
                    // If Updating, we make sure we don't count our own ID as a duplicate.
                    string checkSql = "SELECT COUNT(*) FROM Users WHERE (Username = @u OR Email = @e)";
                    if (_currentUserId > 0)
                    {
                        checkSql += " AND Id != @id";
                    }

                    using (SQLiteCommand checkCmd = new SQLiteCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                        if (_currentUserId > 0)
                        {
                            checkCmd.Parameters.AddWithValue("@id", _currentUserId);
                        }

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Error: Username or Email already exists. Please choose another.");
                            return; // STOP HERE
                        }
                    }

                    // C. Execute Insert/Update
                    string sql;
                    if (_currentUserId == 0)
                    {
                        sql = @"INSERT INTO Users (Username, PasswordHash, Email) 
                                VALUES (@u, @p, @e)";
                    }
                    else
                    {
                        sql = @"UPDATE Users 
                                SET Username = @u, PasswordHash = @p, Email = @e 
                                WHERE Id = @id";
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", txtPasswordHash.Text.Trim());
                        cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());

                        if (_currentUserId > 0)
                        {
                            cmd.Parameters.AddWithValue("@id", _currentUserId);
                        }

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(_currentUserId == 0 ? "User Added!" : "User Updated!");
                    LoadUserData();
                    ClearForm();
                }
                catch (SQLiteException sqlEx)
                {
                    // Specific Database Error Catch
                    MessageBox.Show("Database Error: " + sqlEx.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("General Error: " + ex.Message);
                }
            }
        }

        private void DeleteUser(int id)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM Users WHERE Id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadUserData();
                    MessageBox.Show("User Deleted.");
                    ClearForm();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void ClearForm()
        {
            txtUsername.Clear();
            txtPasswordHash.Clear();
            txtEmail.Clear();
            _currentUserId = 0;
            button1.Text = "Save User"; // Reset button text
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Logout Logic
        private void label8_Click(object sender, EventArgs e)
        {
            Session.Username = null;
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}