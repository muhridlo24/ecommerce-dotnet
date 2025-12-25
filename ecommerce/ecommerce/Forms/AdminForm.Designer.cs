namespace ecommerce.Forms
{
    partial class AdminForm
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
            label6 = new Label();
            label4 = new Label();
            txtEmail = new TextBox();
            label3 = new Label();
            txtPasswordHash = new TextBox();
            label2 = new Label();
            txtUsername = new TextBox();
            button1 = new Button();
            panel3 = new Panel();
            panel4 = new Panel();
            totalitem = new Label();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            toppanel = new Panel();
            comboRole = new ComboBox();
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
            panel2.Controls.Add(comboRole);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txtEmail);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txtPasswordHash);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtUsername);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(toppanel);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(981, 761);
            panel2.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(512, 636);
            label6.Name = "label6";
            label6.Size = new Size(30, 15);
            label6.TabIndex = 20;
            label6.Text = "Role";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(512, 570);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 18;
            label4.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(512, 589);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(163, 23);
            txtEmail.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(325, 636);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 16;
            label3.Text = "Password";
            // 
            // txtPassword
            // 
            txtPasswordHash.Location = new Point(325, 655);
            txtPasswordHash.Name = "txtPassword";
            txtPasswordHash.Size = new Size(163, 23);
            txtPasswordHash.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(325, 570);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 14;
            label2.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(325, 589);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(163, 23);
            txtUsername.TabIndex = 13;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(703, 570);
            button1.Name = "button1";
            button1.Size = new Size(163, 60);
            button1.TabIndex = 12;
            button1.Text = "Insert/Edit User";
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
            label5.Size = new Size(164, 28);
            label5.TabIndex = 4;
            label5.Text = "Admin/User List";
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
            //dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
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
            // comboRole
            // 
            comboRole.FormattingEnabled = true;
            comboRole.Items.AddRange(new object[] { "Admin", "User", "Merchant" });
            comboRole.Location = new Point(512, 655);
            comboRole.Name = "comboRole";
            comboRole.Size = new Size(163, 23);
            comboRole.TabIndex = 23;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 761);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "AdminForm";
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
        private TextBox txtEmail;
        private Label label3;
        private TextBox txtPasswordHash;
        private Label label2;
        private TextBox txtUsername;
        private Label label7;
        private TextBox textBox5;
        private Label label8;
        private Label label10;
        private ComboBox comboRole;
    }
}