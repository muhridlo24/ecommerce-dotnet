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
using ecommerce.Forms;
using ecommerce.Core;

namespace ecommerce.Forms
{
    public partial class CartListForm : Form
    {
        private List<CartItem> _shoppingCart;

        // Database path variables
        private string dbDir;
        private string dbPathFull;
        private string baseDir;
        private readonly string connectionString;

        public CartListForm(List<CartItem> incomingCart)
        {
            InitializeComponent();

            // Dynamic Database Path
            baseDir = "C:/Users/Muhammad Ridlo/OneDrive/project/ecommerce/ecommerce/";
            dbDir = Path.Combine(baseDir, "Database");
            dbPathFull = Path.Combine(dbDir, "ecommerce.db");
            connectionString = $"Data Source={dbPathFull};Version=3;";

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            _shoppingCart = incomingCart;

            LoadPage();
            SetupGrid();
            LoadCartData();
        }

        private void LoadPage()
        {
            if (Session.Username != null)
            {
                label5.Text = "Cart for: " + Session.Username;
            }

            decimal totalcost = GetCartTotal();
            totalcostlabel.Text = totalcost.ToString("C2");

            labelpayment.Text = DateTime.Now.ToString("MMMM dd, yyyy HH:mm:ss");
            totalitem.Text = "Total Items: " + _shoppingCart.Count.ToString();
        }

        private decimal GetCartTotal()
        {
            decimal total = 0;
            foreach (var item in _shoppingCart)
            {
                total += (decimal)(item.Price * item.Quantity);
            }
            return total;
        }

        private void LoadCartData()
        {
            if (_shoppingCart != null)
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = new BindingList<CartItem>(_shoppingCart);
            }
        }

        private void SetupGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                Name = "ProductName",
                HeaderText = "Item Name",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                Name = "Price",
                HeaderText = "Price",
                ReadOnly = true,
                DefaultCellStyle = { Format = "C2" }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                Name = "Quantity",
                HeaderText = "Qty",
                ReadOnly = true
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SubTotal",
                Name = "Total",
                HeaderText = "Total",
                ReadOnly = true,
                DefaultCellStyle = { Format = "C2" }
            });
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ---------------------------------------------------------
        //  PAYMENT BUTTON CLICK
        // ---------------------------------------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            string payment = paymentMethod.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(payment))
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            if (_shoppingCart == null || _shoppingCart.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                using (SQLiteTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. INSERT INTO ORDERS
                        // (Based on your previous Order schema)
                        string insertOrderSql = @"
                            INSERT INTO Orders (UserId, OrderDate, TotalAmount, Status) 
                            VALUES (@uid, @date, @total, @status);
                            SELECT last_insert_rowid();";

                        long newOrderId;

                        using (SQLiteCommand cmd = new SQLiteCommand(insertOrderSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", Session.UserId);
                            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            cmd.Parameters.AddWithValue("@total", GetCartTotal());
                            cmd.Parameters.AddWithValue("@status", "Pending");

                            newOrderId = (long)cmd.ExecuteScalar();
                        }

                        // 2. INSERT INTO ORDER ITEMS
                        // (Based on your previous OrderItems schema)
                        string insertItemSql = @"
                            INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) 
                            VALUES (@oid, @pid, @qty, @price)";

                        foreach (var item in _shoppingCart)
                        {
                            using (SQLiteCommand cmd = new SQLiteCommand(insertItemSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@oid", newOrderId);
                                cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@price", item.Price);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. INSERT INTO TRANSACTIONS
                        // FIX: Updated to match your new CREATE TABLE schema
                        string insertTransSql = @"
                            INSERT INTO Transactions (OrderId, PaymentMethod, PaymentStatus, PaidAmount, TransactionDate) 
                            VALUES (@oid, @method, @status, @amount, @date)";

                        using (SQLiteCommand cmd = new SQLiteCommand(insertTransSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@oid", newOrderId);
                            cmd.Parameters.AddWithValue("@method", payment);
                            cmd.Parameters.AddWithValue("@status", "Success");     // New Column
                            cmd.Parameters.AddWithValue("@amount", GetCartTotal()); // Renamed to PaidAmount
                            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            cmd.ExecuteNonQuery();
                        }

                        // Commit
                        transaction.Commit();

                        MessageBox.Show($"Payment Successful! Order #{newOrderId} created.");

                        _shoppingCart.Clear();
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error processing order: " + ex.Message);
                    }
                }
            }
        }
    }
}