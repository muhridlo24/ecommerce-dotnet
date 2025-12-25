using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ecommerce.Models;
using ecommerce.Forms;
using ecommerce.Core;
//using ecommerce.Services;

namespace ecommerce.Forms
{
    public partial class ProductForm : Form
    {
        private List<Product> _products;
        private readonly ProductRepository _productrepository;
        private List<CartItem> _shoppingCart = new List<CartItem>();

        public ProductForm()
        {
            InitializeComponent();

            // Prevent runtime-only initialization from running inside the WinForms designer.
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            _productrepository = new ProductRepository();
            getData();
            LoadPage();
            LoadProducts();
            //SetupGrid();
        }

        private void getData()
        {
            //function to get products table using sqlite conn

        }

        private void LoadPage()
        {
            label1.Text = "Welcome, " + Session.Username + "!";
        }

        private void AddToCart(Product _product)
        {
            using (var buyPopup = new BuyConfirmationForm(_product))
            {
                var result = buyPopup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    //get the quantity
                    int quantity = buyPopup.SelectedQuantity;
                    //_product.Quantity = quantity;
                    //MessageBox.Show($"Purchase confirmed for {qty} units of {product.Name}");
                    // Add to cart
                    //Cart.AddToCart(_product, quantity);
                    var item = new CartItem
                    {
                        ProductId = _product.Id,
                        ProductName = _product.Name,
                        Price = _product.Price,
                        Quantity = quantity
                    };

                    _shoppingCart.Add(item);
                }
            }
        }

        private void LoadProducts()
        {
            // Dummy data for demonstration

            //_products = new List<Product>
            //{
            //    new Product { Id = 1, Name = "Product A", Price = 10.0m, Stock = 100, Rating = 4 },
            //    new Product { Id = 2, Name = "Product B", Price = 20.0m, Stock = 50, Rating = 4},
            //    new Product { Id = 3, Name = "Product C", Price = 15.5m, Stock = 75, Rating = 5 }
            //};

            //List<Product> _products = _productrepository.GetProducts();

            try
            {
                _products = _productrepository.GetProducts();
                //dataGridView.DataSource = products;
                //if (_products != null)
                //{
                //    data.DataSource = _products;
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load products: {ex.Message}");
                _products = new List<Product>();
            }

            //insert _products to ProductCard
            foreach (var product in _products)
            {
                var productCard = new ProductCard
                {
                    Product = product,
                    Width = 200,
                    Height = 250,
                    Margin = new Padding(10)
                };
                productCard.OnBuyClick += AddToCart;
                //flpProducts.Controls.Add()
                flpProducts.Controls.Add(productCard);
            }

        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (_shoppingCart.Count == 0)
            {
                MessageBox.Show("Your cart is empty! Go buy something first.");
                return;
            }

            // B. The Critical Step: PASS THE LIST
            // We pass '_shoppingCart' into the constructor.
            // Because it is a reference, any changes made inside CartForm
            // (like removing an item) will update _shoppingCart here too.
            using (var cartForm = new CartListForm(_shoppingCart))
            {
                cartForm.ShowDialog(); // ShowDialog freezes the background until closed
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            //reset Session
            Session.Username = null;
            //Session.UserType = null;
            // Close this form to return to Login
            //return to login

            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        //private void SetupGrid()
        //{
        //    // Ensure we have a products list
        //    if (_products == null)
        //        _products = new List<Product>();

        //    // Prepare columns before binding and ensure a clean state.
        //    dataGridView1.AutoGenerateColumns = false;
        //    dataGridView1.Columns.Clear();

        //    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        DataPropertyName = nameof(Product.Id),
        //        Name = "Id",
        //        HeaderText = "Product ID",
        //        ValueType = typeof(int),
        //        ReadOnly = true
        //    });
        //    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        DataPropertyName = nameof(Product.Name),
        //        Name = "Name",
        //        HeaderText = "Product Name",
        //        ValueType = typeof(string),
        //        ReadOnly = true
        //    });
        //    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        DataPropertyName = nameof(Product.Price),
        //        Name = "Price",
        //        HeaderText = "Price",
        //        ValueType = typeof(decimal),
        //        ReadOnly = true,
        //        DefaultCellStyle = { Format = "C2" }
        //    });
        //    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        DataPropertyName = nameof(Product.Stock),
        //        Name = "Stock",
        //        HeaderText = "Stock",
        //        ValueType = typeof(int),
        //        ReadOnly = true
        //    });

        //    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        //    // Bind after configuring columns so they are used for display.
        //    dataGridView1.DataSource = new BindingList<Product>(_products);
        //}
    }
}
