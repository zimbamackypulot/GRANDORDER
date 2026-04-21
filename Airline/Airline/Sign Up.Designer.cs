namespace Airline
{
    partial class Sign_Up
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sign_Up));
            panel2 = new Panel();
            chkShowPassword = new CheckBox();
            chkShowPass = new CheckBox();
            txtEmail = new TextBox();
            label1 = new Label();
            btnBack = new Button();
            txtConfirmPassword = new TextBox();
            txtContactNo = new TextBox();
            cmbContactCode = new ComboBox();
            label10 = new Label();
            label2 = new Label();
            cmbGender = new ComboBox();
            btnCancel = new Button();
            txtPassword = new TextBox();
            btnSubmit = new Button();
            txtFullName = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 224, 192);
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(chkShowPassword);
            panel2.Controls.Add(chkShowPass);
            panel2.Controls.Add(txtEmail);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnBack);
            panel2.Controls.Add(txtConfirmPassword);
            panel2.Controls.Add(txtContactNo);
            panel2.Controls.Add(cmbContactCode);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(cmbGender);
            panel2.Controls.Add(btnCancel);
            panel2.Controls.Add(txtPassword);
            panel2.Controls.Add(btnSubmit);
            panel2.Controls.Add(txtFullName);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label7);
            panel2.Location = new Point(27, 65);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(937, 421);
            panel2.TabIndex = 12;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(206, 219);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(18, 17);
            chkShowPassword.TabIndex = 29;
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // chkShowPass
            // 
            chkShowPass.AutoSize = true;
            chkShowPass.Location = new Point(206, 283);
            chkShowPass.Name = "chkShowPass";
            chkShowPass.Size = new Size(18, 17);
            chkShowPass.TabIndex = 28;
            chkShowPass.UseVisualStyleBackColor = true;
            chkShowPass.CheckedChanged += chkShowPass_CheckedChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(582, 71);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(296, 27);
            txtEmail.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(502, 76);
            label1.Name = "label1";
            label1.Size = new Size(81, 17);
            label1.TabIndex = 26;
            label1.Text = "Username";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnBack.Location = new Point(634, 338);
            btnBack.Margin = new Padding(3, 4, 3, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 31);
            btnBack.TabIndex = 25;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(206, 243);
            txtConfirmPassword.Margin = new Padding(3, 4, 3, 4);
            txtConfirmPassword.Multiline = true;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(254, 33);
            txtConfirmPassword.TabIndex = 24;
            // 
            // txtContactNo
            // 
            txtContactNo.Location = new Point(206, 127);
            txtContactNo.Margin = new Padding(3, 4, 3, 4);
            txtContactNo.Multiline = true;
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(254, 29);
            txtContactNo.TabIndex = 23;
            // 
            // cmbContactCode
            // 
            cmbContactCode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContactCode.FormattingEnabled = true;
            cmbContactCode.Location = new Point(144, 128);
            cmbContactCode.Margin = new Padding(3, 4, 3, 4);
            cmbContactCode.Name = "cmbContactCode";
            cmbContactCode.Size = new Size(56, 28);
            cmbContactCode.TabIndex = 21;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label10.ForeColor = SystemColors.ButtonHighlight;
            label10.Location = new Point(37, 139);
            label10.Name = "label10";
            label10.Size = new Size(93, 17);
            label10.TabIndex = 20;
            label10.Text = "Contact No.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(502, 144);
            label2.Name = "label2";
            label2.Size = new Size(62, 17);
            label2.TabIndex = 13;
            label2.Text = "Gender";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(582, 134);
            cmbGender.Margin = new Padding(3, 4, 3, 4);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(138, 28);
            cmbGender.TabIndex = 12;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnCancel.Location = new Point(435, 338);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(146, 31);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Clear";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(206, 175);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(254, 35);
            txtPassword.TabIndex = 6;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.White;
            btnSubmit.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnSubmit.Location = new Point(253, 338);
            btnSubmit.Margin = new Padding(3, 4, 3, 4);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(127, 31);
            btnSubmit.TabIndex = 8;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(144, 65);
            txtFullName.Margin = new Padding(3, 4, 3, 4);
            txtFullName.Multiline = true;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(316, 33);
            txtFullName.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(37, 248);
            label4.Name = "label4";
            label4.Size = new Size(142, 17);
            label4.TabIndex = 3;
            label4.Text = "Confirm Password:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(37, 81);
            label5.Name = "label5";
            label5.Size = new Size(85, 17);
            label5.TabIndex = 0;
            label5.Text = "Full Name:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(37, 193);
            label7.Name = "label7";
            label7.Size = new Size(77, 17);
            label7.TabIndex = 2;
            label7.Text = "Password";
            // 
            // Sign_Up
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(992, 513);
            Controls.Add(panel2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Sign_Up";
            Text = "Sign_Up";
            Load += Sign_Up_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private TextBox txtConfirmPassword;
        private TextBox txtContactNo;
        private ComboBox cmbContactCode;
        private Label label10;
        private Label label2;
        private ComboBox cmbGender;
        private Button btnCancel;
        private TextBox txtPassword;
        private Button btnSubmit;
        private TextBox txtFullName;
        private Label label4;
        private Label label5;
        private Label label7;
        private Button btnBack;
        private TextBox txtEmail;
        private Label label1;
        private CheckBox chkShowPassword;
        private CheckBox chkShowPass;
    }
}