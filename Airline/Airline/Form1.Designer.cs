namespace Airline
{
    partial class chkPassword
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnCreateNewAccount = new Button();
            btnClear = new Button();
            chkShowPassword = new CheckBox();
            cmbRole = new ComboBox();
            btnLogin = new Button();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            txt_password = new TextBox();
            txt_username = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnCreateNewAccount);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(chkShowPassword);
            panel1.Controls.Add(cmbRole);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txt_password);
            panel1.Controls.Add(txt_username);
            panel1.Location = new Point(312, 75);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(494, 499);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // btnCreateNewAccount
            // 
            btnCreateNewAccount.BackColor = Color.Gray;
            btnCreateNewAccount.Font = new Font("Candara", 9.75F, FontStyle.Bold);
            btnCreateNewAccount.ForeColor = Color.Transparent;
            btnCreateNewAccount.Location = new Point(153, 431);
            btnCreateNewAccount.Margin = new Padding(3, 4, 3, 4);
            btnCreateNewAccount.Name = "btnCreateNewAccount";
            btnCreateNewAccount.Size = new Size(182, 31);
            btnCreateNewAccount.TabIndex = 16;
            btnCreateNewAccount.Text = "Create New Account";
            btnCreateNewAccount.UseVisualStyleBackColor = false;
            btnCreateNewAccount.Click += btnCreateNewAccount_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gray;
            btnClear.Font = new Font("Candara", 9.75F, FontStyle.Bold);
            btnClear.ForeColor = Color.Transparent;
            btnClear.Location = new Point(278, 341);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 31);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Candara", 9.75F, FontStyle.Bold);
            chkShowPassword.ForeColor = Color.Transparent;
            chkShowPassword.Location = new Point(119, 292);
            chkShowPassword.Margin = new Padding(3, 4, 3, 4);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(147, 25);
            chkShowPassword.TabIndex = 14;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Candara", 9.75F, FontStyle.Bold);
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(119, 99);
            cmbRole.Margin = new Padding(3, 4, 3, 4);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(268, 27);
            cmbRole.TabIndex = 11;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Gray;
            btnLogin.Font = new Font("Candara", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.Transparent;
            btnLogin.Location = new Point(119, 341);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(104, 31);
            btnLogin.TabIndex = 10;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Candara", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(198, 19);
            label1.Name = "label1";
            label1.Size = new Size(117, 45);
            label1.TabIndex = 0;
            label1.Text = "Log In";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Candara", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(119, 229);
            label3.Name = "label3";
            label3.Size = new Size(80, 21);
            label3.TabIndex = 9;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Candara", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(119, 160);
            label2.Name = "label2";
            label2.Size = new Size(84, 21);
            label2.TabIndex = 8;
            label2.Text = "Username";
            // 
            // txt_password
            // 
            txt_password.Font = new Font("Candara", 9.75F, FontStyle.Bold);
            txt_password.Location = new Point(119, 253);
            txt_password.Margin = new Padding(3, 4, 3, 4);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(268, 27);
            txt_password.TabIndex = 7;
            txt_password.TextChanged += txt_password_TextChanged;
            // 
            // txt_username
            // 
            txt_username.Font = new Font("Candara", 9.75F, FontStyle.Bold);
            txt_username.Location = new Point(119, 184);
            txt_username.Margin = new Padding(3, 4, 3, 4);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(268, 27);
            txt_username.TabIndex = 6;
            // 
            // chkPassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Firefly_20250328120316;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1114, 825);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(1132, 872);
            MinimumSize = new Size(1132, 872);
            Name = "chkPassword";
            Text = "Grand Order Airline - Log In";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnLogin;
        private Label label1;
        private Label label3;
        private Label label2;
        private TextBox txt_password;
        private TextBox txt_username;
        private ComboBox cmbRole;
        private CheckBox chkShowPassword;
        private Button btnClear;
        private Button btnCreateNewAccount;
    }
}
