using ecommerce.Models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ecommerce.Forms
{
    public partial class ProductCard : UserControl
    {
        private Product _product;

        // The event that the Parent Form listens to
        public event Action<Product> OnBuyClick;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Product Product
        {
            get => _product;
            set
            {
                _product = value;
                BindData();
            }
        }

        public ProductCard()
        {
            InitializeComponent();
        }

        private void BindData()
        {
            if (_product == null) return;

            label1.Text = _product.Name;
            label2.Text = $"{_product.Price:C2}";
            label5.Text = _product.Description;

            int rating = Math.Max(0, Math.Min(5, _product.Rating));
            label3.Text = new string('★', rating) + new string('☆', 5 - rating);

            // REMOVED: Do not trigger OnBuyClick here!
        }

        // ---------------------------------------------------------
        // ADD THIS METHOD
        // You must link this to your "Buy" button in the Designer
        // ---------------------------------------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            // Only fire the event when the USER clicks the button
            if (OnBuyClick != null)
            {
                OnBuyClick.Invoke(this.Product);
            }
        }
    }
}