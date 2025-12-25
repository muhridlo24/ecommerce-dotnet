using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ecommerce.Core;

namespace ecommerce.Forms
{
    public partial class LoginForm : Form
    {
        private string loginType = "User"; // Default selection

        private string dbDir;
        private string dbPathFull;
        private string baseDir;
        private readonly string connectionString;

        public LoginForm()
        {
            InitializeComponent();

            baseDir = "C:/Users/Muhammad Ridlo/OneDrive/project/ecommerce/ecommerce/";
            dbDir = Path.Combine(baseDir, "Database");
            dbPathFull = Path.Combine(dbDir, "ecommerce.db");
            connectionString = $"Data Source={dbPathFull};Version=3;";

            InitializeTempDatabase();
        }

        private void InitializeTempDatabase()
        {
            if (!Directory.Exists(dbDir)) Directory.CreateDirectory(dbDir);
            if (!File.Exists(dbPathFull)) SQLiteConnection.CreateFile(dbPathFull);

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // --- TABLE CREATION (Same as before) ---
                string userTableQuery = @"CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT NOT NULL UNIQUE, Email TEXT UNIQUE, PasswordHash TEXT NOT NULL, Role TEXT NOT NULL, CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP);";
                string productTableQuery = @"CREATE TABLE IF NOT EXISTS Products (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Description TEXT, Price REAL NOT NULL, Stock INTEGER NOT NULL, Rating INTEGER DEFAULT 0, CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP);";
                string orderTableQuery = @"CREATE TABLE IF NOT EXISTS Orders (Id INTEGER PRIMARY KEY AUTOINCREMENT, UserId INTEGER NOT NULL, OrderDate DATETIME DEFAULT CURRENT_TIMESTAMP, Status TEXT NOT NULL, TotalAmount REAL NOT NULL, FOREIGN KEY (UserId) REFERENCES Users(Id));";
                string purchasedItemTableQuery = @"CREATE TABLE IF NOT EXISTS OrderItems (Id INTEGER PRIMARY KEY AUTOINCREMENT, OrderId INTEGER NOT NULL, ProductId INTEGER NOT NULL, Quantity INTEGER NOT NULL, UnitPrice REAL NOT NULL, FOREIGN KEY (OrderId) REFERENCES Orders(Id), FOREIGN KEY (ProductId) REFERENCES Products(Id));";
                string transactionTableQuery = @"CREATE TABLE IF NOT EXISTS Transactions (Id INTEGER PRIMARY KEY AUTOINCREMENT, OrderId INTEGER NOT NULL, PaymentMethod TEXT NOT NULL, PaymentStatus TEXT NOT NULL, PaidAmount REAL NOT NULL, TransactionDate DATETIME DEFAULT CURRENT_TIMESTAMP, FOREIGN KEY (OrderId) REFERENCES Orders(Id));";
                string userLoginTableQuery = @"CREATE TABLE IF NOT EXISTS UserLogin (LoginId INTEGER PRIMARY KEY AUTOINCREMENT, UserId INTEGER, LoginType TEXT, LoginTime DATETIME DEFAULT CURRENT_TIMESTAMP, FOREIGN KEY (UserId) REFERENCES Users(Id));";

                var commands = new[] { userTableQuery, productTableQuery, orderTableQuery, purchasedItemTableQuery, transactionTableQuery, userLoginTableQuery };
                foreach (var query in commands) { using var cmd = conn.CreateCommand(); cmd.CommandText = query; cmd.ExecuteNonQuery(); }

                // --- ADMIN CHECK ---
                using (var checkCmd = conn.CreateCommand())
                {
                    checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = 'admin' OR Email = 'admin@gmail.com'";
                    long adminCount = (long)checkCmd.ExecuteScalar();

                    if (adminCount == 0)
                    {
                        using (var insertCmd = conn.CreateCommand())
                        {
                            insertCmd.CommandText = "INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES ('admin', 'admin@gmail.com', 'admin', 'Admin')";
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // ---------------------------------------------------------
        // UPDATED LOGIN LOGIC
        // ---------------------------------------------------------
        private void loginbutton_Click(object sender, EventArgs e)
        {
            string input = usernameTextbox.Text.Trim();
            string password = passwordTextbox.Text;

            bool isLogin = false;
            int userId = 0;
            string dbRole = ""; // Store the actual role from DB

            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username/Email and Password are required");
                return;
            }

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // 1. GET USER INFO
                using (var cmd = conn.CreateCommand())
                {
                    // We DO NOT check @role in SQL anymore. We check it in C# below.
                    cmd.CommandText = @"
                        SELECT Id, Role 
                        FROM Users 
                        WHERE (Username = @input OR Email = @input) 
                          AND PasswordHash = @password
                        LIMIT 1;";

                    cmd.Parameters.AddWithValue("@input", input);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userId = Convert.ToInt32(reader["Id"]);
                            dbRole = reader["Role"].ToString();

                            // --- CRITICAL LOGIC CHANGE ---
                            // Rule 1: If DB says user is "Admin", they can login as ANYTHING.
                            if (dbRole == "Admin")
                            {
                                isLogin = true;
                            }
                            // Rule 2: If not Admin, the role must match exactly.
                            else if (dbRole == loginType)
                            {
                                isLogin = true;
                            }
                            // Else: Access Denied (e.g., User trying to be Merchant)
                        }
                    }
                }

                // 2. LOG ATTEMPT
                if (isLogin)
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO UserLogin (UserId, LoginType, LoginTime) VALUES (@userId, @type, @time);";
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@type", loginType); // Log what they chose to login as
                        cmd.Parameters.AddWithValue("@time", DateTime.Now);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            // 3. NAVIGATE
            if (!isLogin)
            {
                MessageBox.Show($"Access Denied.\nYou cannot log in as '{loginType}' with these credentials.");
            }
            else
            {
                // Set Session
                Session.UserId = userId;
                Session.Username = input;

                // IMPORTANT: We store their ACTUAL role in Session for permissions,
                // but we navigate based on their SELECTED loginType.
                Session.Role = dbRole;

                this.Hide();

                // Navigate based on the Radio Button selection (loginType)
                if (loginType == "User")
                {
                    new ProductForm().Show();
                }
                else if (loginType == "Merchant")
                {
                    new MerchantProduct().Show();
                }
                else if (loginType == "Admin")
                {
                    new AdminForm().Show();
                }
            }
        }

        // --- RADIO BUTTON EVENTS ---
        private void adminbutton_CheckedChanged(object sender, EventArgs e) { if (adminbutton.Checked) loginType = "Admin"; }
        private void userbutton_CheckedChanged(object sender, EventArgs e) { if (userbutton.Checked) loginType = "User"; }
        private void merchantbutton_CheckedChanged(object sender, EventArgs e) { if (merchantbutton.Checked) loginType = "Merchant"; }

        // --- EMPTY HANDLERS ---
        private void Form1_Load(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}