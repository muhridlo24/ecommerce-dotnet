using ecommerce.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ecommerce.Forms
{
    public partial class BuyConfirmationForm : Form
    {
        private Product _product;
        public int SelectedQuantity
        {
            get
            {
                // Assumes your NumericUpDown is named 'buyConfirmQuantity'
                return (int)buyConfirmQuantity.Value;
            }
        }
        public BuyConfirmationForm(Product producttoBuy)
        {
            InitializeComponent();

            _product = producttoBuy;

            label1.Text = _product.Name;
            label2.Text = _product.Price.ToString("C");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {// Optional: Simple validation
            if (buyConfirmQuantity.Value <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            // This sets the result to OK, so the parent form knows the user clicked "Buy"
            this.DialogResult = DialogResult.OK;

            // Close the popup
            this.Close();

        }
    }
}
