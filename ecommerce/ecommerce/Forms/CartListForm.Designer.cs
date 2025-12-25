namespace ecommerce.Forms
{
    partial class CartListForm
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
            label1 = new Label();
            panel2 = new Panel();
            totalcostlabel = new Label();
            button1 = new Button();
            label8 = new Label();
            labelpayment = new Label();
            label10 = new Label();
            label9 = new Label();
            paymentMethod = new ComboBox();
            panel3 = new Panel();
            panel4 = new Panel();
            totalitem = new Label();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            toppanel = new Panel();
            label7 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            toppanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSeaGreen;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(211, 761);
            panel1.TabIndex = 1;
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
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(totalcostlabel);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(labelpayment);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(paymentMethod);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(toppanel);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(981, 761);
            panel2.TabIndex = 2;
            // 
            // totalcostlabel
            // 
            totalcostlabel.AutoSize = true;
            totalcostlabel.BackColor = Color.Transparent;
            totalcostlabel.Font = new Font("Segoe UI", 11F);
            totalcostlabel.Location = new Point(800, 515);
            totalcostlabel.Name = "totalcostlabel";
            totalcostlabel.Size = new Size(78, 20);
            totalcostlabel.TabIndex = 13;
            totalcostlabel.Text = "Total Cost:";
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(805, 610);
            button1.Name = "button1";
            button1.Size = new Size(142, 50);
            button1.TabIndex = 12;
            button1.Text = "Confirm Payment";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(716, 515);
            label8.Name = "label8";
            label8.Size = new Size(78, 20);
            label8.TabIndex = 8;
            label8.Text = "Total Cost:";
            // 
            // labelpayment
            // 
            labelpayment.AutoSize = true;
            labelpayment.BackColor = Color.Transparent;
            labelpayment.Font = new Font("Segoe UI", 11F);
            labelpayment.Location = new Point(471, 536);
            labelpayment.Name = "labelpayment";
            labelpayment.Size = new Size(104, 20);
            labelpayment.TabIndex = 11;
            labelpayment.Text = "Payment Date:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(471, 515);
            label10.Name = "label10";
            label10.Size = new Size(84, 15);
            label10.TabIndex = 10;
            label10.Text = "Payment Date:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(246, 515);
            label9.Name = "label9";
            label9.Size = new Size(102, 15);
            label9.TabIndex = 4;
            label9.Text = "Payment Method:";
            // 
            // paymentMethod
            // 
            paymentMethod.FormattingEnabled = true;
            paymentMethod.Items.AddRange(new object[] { "E-Money", "Paylater", "Bank Account", "Cash on Delivery" });
            paymentMethod.Location = new Point(246, 533);
            paymentMethod.Name = "paymentMethod";
            paymentMethod.Size = new Size(121, 23);
            paymentMethod.TabIndex = 9;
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
            label5.Size = new Size(110, 28);
            label5.TabIndex = 4;
            label5.Text = "Cart Items";
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.LightGray;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 40);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(771, 348);
            dataGridView1.TabIndex = 0;
            // 
            // toppanel
            // 
            toppanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            toppanel.BackColor = Color.DarkGreen;
            toppanel.Controls.Add(label7);
            toppanel.Location = new Point(211, 0);
            toppanel.Name = "toppanel";
            toppanel.Size = new Size(771, 78);
            toppanel.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F);
            label7.Location = new Point(6, 9);
            label7.Name = "label7";
            label7.Size = new Size(143, 20);
            label7.TabIndex = 6;
            label7.Text = "<< Back to Products";
            label7.Click += btnBack_Click;
            // 
            // CartListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 761);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "CartListForm";
            Text = "E-Commerce";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            toppanel.ResumeLayout(false);
            toppanel.PerformLayout();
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
        private Label label8;
        private Label totalitem;
        private Label label7;
        private Label labelpayment;
        private Label label10;
        private Label label9;
        private ComboBox paymentMethod;
        private Button button1;
        private Panel panel4;
        private Label totalcostlabel;
    }
}