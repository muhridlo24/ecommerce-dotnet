namespace ecommerce.Forms
{
    partial class LoginForm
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
            adminbutton = new RadioButton();
            userbutton = new RadioButton();
            merchantbutton = new RadioButton();
            usernameTextbox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            passwordTextbox = new TextBox();
            loginbutton = new Button();
            label3 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label5 = new Label();
            label6 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // adminbutton
            // 
            adminbutton.AutoSize = true;
            adminbutton.Location = new Point(42, 17);
            adminbutton.Name = "adminbutton";
            adminbutton.Size = new Size(61, 19);
            adminbutton.TabIndex = 0;
            adminbutton.TabStop = true;
            adminbutton.Text = "Admin";
            adminbutton.UseVisualStyleBackColor = true;
            adminbutton.CheckedChanged += adminbutton_CheckedChanged;
            // 
            // userbutton
            // 
            userbutton.AutoSize = true;
            userbutton.Location = new Point(42, 42);
            userbutton.Name = "userbutton";
            userbutton.Size = new Size(48, 19);
            userbutton.TabIndex = 1;
            userbutton.TabStop = true;
            userbutton.Text = "User";
            userbutton.UseVisualStyleBackColor = true;
            userbutton.CheckedChanged += userbutton_CheckedChanged;
            // 
            // merchantbutton
            // 
            merchantbutton.AutoSize = true;
            merchantbutton.Location = new Point(42, 67);
            merchantbutton.Name = "merchantbutton";
            merchantbutton.Size = new Size(76, 19);
            merchantbutton.TabIndex = 2;
            merchantbutton.TabStop = true;
            merchantbutton.Text = "Merchant";
            merchantbutton.UseVisualStyleBackColor = true;
            merchantbutton.CheckedChanged += merchantbutton_CheckedChanged;
            // 
            // usernameTextbox
            // 
            usernameTextbox.Location = new Point(27, 46);
            usernameTextbox.Name = "usernameTextbox";
            usernameTextbox.Size = new Size(325, 23);
            usernameTextbox.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 28);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 4;
            label1.Text = "Username / Email";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 85);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 5;
            label2.Text = "Password";
            // 
            // passwordTextbox
            // 
            passwordTextbox.Location = new Point(27, 103);
            passwordTextbox.Name = "passwordTextbox";
            passwordTextbox.Size = new Size(325, 23);
            passwordTextbox.TabIndex = 6;
            // 
            // loginbutton
            // 
            loginbutton.Location = new Point(277, 155);
            loginbutton.Name = "loginbutton";
            loginbutton.Size = new Size(75, 23);
            loginbutton.TabIndex = 7;
            loginbutton.Text = "Log In";
            loginbutton.UseVisualStyleBackColor = true;
            loginbutton.Click += loginbutton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 42);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(209, 38);
            label4.Name = "label4";
            label4.Size = new Size(100, 21);
            label4.TabIndex = 9;
            label4.Text = "E-Commerce";
            label4.Click += label4_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(usernameTextbox);
            groupBox1.Controls.Add(loginbutton);
            groupBox1.Controls.Add(passwordTextbox);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(69, 203);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(380, 204);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "User Details";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(userbutton);
            groupBox2.Controls.Add(merchantbutton);
            groupBox2.Controls.Add(adminbutton);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(320, 88);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(129, 98);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Log in as:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(69, 88);
            label5.Name = "label5";
            label5.Size = new Size(131, 15);
            label5.TabIndex = 8;
            label5.Text = "Use admin@gmail.com";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(69, 107);
            label6.Name = "label6";
            label6.Size = new Size(130, 15);
            label6.TabIndex = 12;
            label6.Text = "and 'admin' for testing.";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(513, 482);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label4);
            Name = "LoginForm";
            Text = "Welcome to E-Commerce!";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton adminbutton;
        private RadioButton userbutton;
        private RadioButton merchantbutton;
        private TextBox usernameTextbox;
        private Label label1;
        private Label label2;
        private TextBox passwordTextbox;
        private Button loginbutton;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label5;
        private Label label6;
    }
}