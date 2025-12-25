namespace ecommerce.Forms
{
    partial class MerchantProduct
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
            panel1 = new Panel();
            label8 = new Label();
            label1 = new Label();
            label10 = new Label();
            panel2 = new Panel();
            label7 = new Label();
            textBox5 = new TextBox();
            label6 = new Label();
            txtPrice = new TextBox();
            label4 = new Label();
            txtStock = new TextBox();
            label3 = new Label();
            txtDescription = new TextBox();
            label2 = new Label();
            txtProductName = new TextBox();
            button1 = new Button();
            panel3 = new Panel();
            panel4 = new Panel();
            totalitem = new Label();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            toppanel = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSeaGreen;
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label10);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(211, 761);
            panel1.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 118);
            label8.Name = "label8";
            label8.Size = new Size(53, 15);
            label8.TabIndex = 25;
            label8.Text = "Sign Out";
            label8.Click += label8_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 0;
            label1.Text = "E Commerce";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(12, 78);
            label10.Margin = new Padding(3, 0, 3, 5);
            label10.Name = "label10";
            label10.Size = new Size(54, 15);
            label10.TabIndex = 23;
            label10.Text = "Products";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(textBox5);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txtPrice);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txtStock);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txtDescription);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtProductName);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(toppanel);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(981, 761);
            panel2.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(700, 570);
            label7.Name = "label7";
            label7.Size = new Size(77, 15);
            label7.TabIndex = 22;
            label7.Text = "Product Type";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(700, 589);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(163, 23);
            textBox5.TabIndex = 21;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(512, 636);
            label6.Name = "label6";
            label6.Size = new Size(33, 15);
            label6.TabIndex = 20;
            label6.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(512, 655);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(163, 23);
            txtPrice.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(512, 570);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 18;
            label4.Text = "Stock";
            // 
            // txtStock
            // 
            txtStock.Location = new Point(512, 589);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(163, 23);
            txtStock.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(325, 636);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 16;
            label3.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(325, 655);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(163, 23);
            txtDescription.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(325, 570);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 14;
            label2.Text = "Product Name";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(325, 589);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(163, 23);
            txtProductName.TabIndex = 13;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(700, 636);
            button1.Name = "button1";
            button1.Size = new Size(163, 60);
            button1.TabIndex = 12;
            button1.Text = "Add/Edit Product";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(totalitem);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(211, 78);
            panel3.Name = "panel3";
            panel3.Size = new Size(771, 410);
            panel3.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.BackColor = Color.DarkGray;
            panel4.Location = new Point(0, 411);
            panel4.Name = "panel4";
            panel4.Size = new Size(774, 272);
            panel4.TabIndex = 13;
            // 
            // totalitem
            // 
            totalitem.AutoSize = true;
            totalitem.Font = new Font("Segoe UI", 11F);
            totalitem.Location = new Point(618, 14);
            totalitem.Name = "totalitem";
            totalitem.Size = new Size(89, 20);
            totalitem.TabIndex = 7;
            totalitem.Text = "Total Items: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label5.Location = new Point(6, 7);
            label5.Name = "label5";
            label5.Size = new Size(192, 28);
            label5.TabIndex = 4;
            label5.Text = "Merchant Products";
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.LightGray;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 40);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(771, 367);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // toppanel
            // 
            toppanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            toppanel.BackColor = Color.DarkGreen;
            toppanel.Location = new Point(211, 0);
            toppanel.Name = "toppanel";
            toppanel.Size = new Size(771, 78);
            toppanel.TabIndex = 1;
            // 
            // MerchantProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 761);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "MerchantProduct";
            Text = "E-Commerce";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Panel panel3;
        private Panel toppanel;
        private DataGridView dataGridView1;
        private Label label5;
        private Label totalitem;
        private Panel panel4;
        private Button button1;
        private Label label6;
        private TextBox txtPrice;
        private Label label4;
        private TextBox txtStock;
        private Label label3;
        private TextBox txtDescription;
        private Label label2;
        private TextBox txtProductName;
        private Label label7;
        private TextBox textBox5;
        private Label label8;
        private Label label10;
    }
}