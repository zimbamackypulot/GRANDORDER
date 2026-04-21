namespace Airline
{
    partial class Reserve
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reserve));
            btneconomy = new Button();
            panel2 = new Panel();
            lblPNR = new Label();
            btnSeatAvailability = new Button();
            btnPassenger = new Button();
            label29 = new Label();
            groupBox7 = new GroupBox();
            cbMeal = new ComboBox();
            label31 = new Label();
            cmbGender = new ComboBox();
            label33 = new Label();
            label35 = new Label();
            label36 = new Label();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            groupBox8 = new GroupBox();
            cmbPromos = new ComboBox();
            lblTotslPassenger = new Label();
            label41 = new Label();
            txtMessage = new TextBox();
            label42 = new Label();
            txtFare = new TextBox();
            lblReturnDate = new Label();
            label44 = new Label();
            btnBusiness = new Button();
            btnFirst = new Button();
            btnPremium = new Button();
            rdoRoundtrip = new RadioButton();
            rdoOneWay = new RadioButton();
            label45 = new Label();
            label46 = new Label();
            cmbTo = new ComboBox();
            dtReturnDate = new DateTimePicker();
            dtTravelDate = new DateTimePicker();
            label47 = new Label();
            label48 = new Label();
            cmbFrom = new ComboBox();
            btnExit = new Button();
            btnOk = new Button();
            btnNew = new Button();
            label1 = new Label();
            panel2.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            SuspendLayout();
            // 
            // btneconomy
            // 
            btneconomy.BackColor = Color.White;
            btneconomy.BackgroundImageLayout = ImageLayout.None;
            btneconomy.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btneconomy.Location = new Point(14, 54);
            btneconomy.Margin = new Padding(3, 4, 3, 4);
            btneconomy.Name = "btneconomy";
            btneconomy.Size = new Size(267, 51);
            btneconomy.TabIndex = 90;
            btneconomy.Text = "Economy";
            btneconomy.UseVisualStyleBackColor = false;
            btneconomy.Click += btnEconomy_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblPNR);
            panel2.Controls.Add(btnSeatAvailability);
            panel2.Controls.Add(btnPassenger);
            panel2.Controls.Add(label29);
            panel2.Controls.Add(groupBox7);
            panel2.Controls.Add(groupBox8);
            panel2.Controls.Add(btnExit);
            panel2.Controls.Add(btnOk);
            panel2.Controls.Add(btnNew);
            panel2.Location = new Point(41, 173);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1415, 823);
            panel2.TabIndex = 16;
            panel2.Paint += panel2_Paint;
            // 
            // lblPNR
            // 
            lblPNR.AutoSize = true;
            lblPNR.BackColor = Color.Transparent;
            lblPNR.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPNR.ForeColor = Color.Red;
            lblPNR.Location = new Point(102, 12);
            lblPNR.Name = "lblPNR";
            lblPNR.Size = new Size(0, 23);
            lblPNR.TabIndex = 6;
            lblPNR.Click += lblPNR_Click;
            // 
            // btnSeatAvailability
            // 
            btnSeatAvailability.BackColor = Color.Transparent;
            btnSeatAvailability.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnSeatAvailability.Location = new Point(458, 755);
            btnSeatAvailability.Margin = new Padding(3, 4, 3, 4);
            btnSeatAvailability.Name = "btnSeatAvailability";
            btnSeatAvailability.Size = new Size(280, 31);
            btnSeatAvailability.TabIndex = 19;
            btnSeatAvailability.Text = "Check Seat Availability";
            btnSeatAvailability.UseVisualStyleBackColor = false;
            btnSeatAvailability.Click += btnSeatAvailability_Click;
            // 
            // btnPassenger
            // 
            btnPassenger.BackColor = Color.White;
            btnPassenger.Location = new Point(44, 602);
            btnPassenger.Margin = new Padding(3, 4, 3, 4);
            btnPassenger.Name = "btnPassenger";
            btnPassenger.Size = new Size(566, 39);
            btnPassenger.TabIndex = 108;
            btnPassenger.Text = "Passenger";
            btnPassenger.UseVisualStyleBackColor = false;
            btnPassenger.Click += btnPassenger_Click;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.BackColor = Color.Transparent;
            label29.Font = new Font("Candara", 12F, FontStyle.Bold);
            label29.ForeColor = Color.Red;
            label29.Location = new Point(20, 11);
            label29.Name = "label29";
            label29.Size = new Size(82, 24);
            label29.TabIndex = 5;
            label29.Text = "PNR NO.";
            // 
            // groupBox7
            // 
            groupBox7.BackColor = Color.Transparent;
            groupBox7.Controls.Add(cbMeal);
            groupBox7.Controls.Add(label31);
            groupBox7.Controls.Add(cmbGender);
            groupBox7.Controls.Add(label33);
            groupBox7.Controls.Add(label35);
            groupBox7.Controls.Add(label36);
            groupBox7.Controls.Add(txtLastName);
            groupBox7.Controls.Add(txtFirstName);
            groupBox7.Font = new Font("Candara", 12F, FontStyle.Bold);
            groupBox7.Location = new Point(671, 39);
            groupBox7.Margin = new Padding(3, 4, 3, 4);
            groupBox7.Name = "groupBox7";
            groupBox7.Padding = new Padding(3, 4, 3, 4);
            groupBox7.Size = new Size(608, 273);
            groupBox7.TabIndex = 16;
            groupBox7.TabStop = false;
            groupBox7.Text = "Passenger Details";
            // 
            // cbMeal
            // 
            cbMeal.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMeal.Font = new Font("Candara", 12F, FontStyle.Bold);
            cbMeal.FormattingEnabled = true;
            cbMeal.Items.AddRange(new object[] { "Veggie", "Non- Veggie" });
            cbMeal.Location = new Point(166, 192);
            cbMeal.Margin = new Padding(3, 4, 3, 4);
            cbMeal.Name = "cbMeal";
            cbMeal.Size = new Size(151, 32);
            cbMeal.TabIndex = 26;
            cbMeal.SelectedIndexChanged += comboBox7_SelectedIndexChanged;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Font = new Font("Candara", 12F, FontStyle.Bold);
            label31.Location = new Point(10, 195);
            label31.Name = "label31";
            label31.Size = new Size(150, 24);
            label31.TabIndex = 22;
            label31.Text = "Meal Preference";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Font = new Font("Candara", 12F, FontStyle.Bold);
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(166, 131);
            cmbGender.Margin = new Padding(3, 4, 3, 4);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(151, 32);
            cmbGender.TabIndex = 13;
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Font = new Font("Candara", 12F, FontStyle.Bold);
            label33.Location = new Point(83, 136);
            label33.Name = "label33";
            label33.Size = new Size(72, 24);
            label33.TabIndex = 12;
            label33.Text = "Gender";
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Font = new Font("Candara", 12F, FontStyle.Bold);
            label35.Location = new Point(98, 46);
            label35.Name = "label35";
            label35.Size = new Size(102, 24);
            label35.TabIndex = 8;
            label35.Text = "First Name";
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Font = new Font("Candara", 12F, FontStyle.Bold);
            label36.Location = new Point(383, 46);
            label36.Name = "label36";
            label36.Size = new Size(99, 24);
            label36.TabIndex = 7;
            label36.Text = "Last Name";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Candara", 12F, FontStyle.Bold);
            txtLastName.Location = new Point(312, 74);
            txtLastName.Margin = new Padding(3, 4, 3, 4);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(264, 32);
            txtLastName.TabIndex = 5;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Candara", 12F, FontStyle.Bold);
            txtFirstName.Location = new Point(35, 74);
            txtFirstName.Margin = new Padding(3, 4, 3, 4);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(253, 32);
            txtFirstName.TabIndex = 4;
            // 
            // groupBox8
            // 
            groupBox8.BackColor = Color.Transparent;
            groupBox8.Controls.Add(cmbPromos);
            groupBox8.Controls.Add(lblTotslPassenger);
            groupBox8.Controls.Add(label41);
            groupBox8.Controls.Add(txtMessage);
            groupBox8.Controls.Add(label42);
            groupBox8.Controls.Add(txtFare);
            groupBox8.Controls.Add(lblReturnDate);
            groupBox8.Controls.Add(label44);
            groupBox8.Controls.Add(btnBusiness);
            groupBox8.Controls.Add(btnFirst);
            groupBox8.Controls.Add(btnPremium);
            groupBox8.Controls.Add(rdoRoundtrip);
            groupBox8.Controls.Add(rdoOneWay);
            groupBox8.Controls.Add(label45);
            groupBox8.Controls.Add(label46);
            groupBox8.Controls.Add(cmbTo);
            groupBox8.Controls.Add(btneconomy);
            groupBox8.Controls.Add(dtReturnDate);
            groupBox8.Controls.Add(dtTravelDate);
            groupBox8.Controls.Add(label47);
            groupBox8.Controls.Add(label48);
            groupBox8.Controls.Add(cmbFrom);
            groupBox8.Font = new Font("Candara", 12F, FontStyle.Bold);
            groupBox8.Location = new Point(38, 39);
            groupBox8.Margin = new Padding(3, 4, 3, 4);
            groupBox8.Name = "groupBox8";
            groupBox8.Padding = new Padding(3, 4, 3, 4);
            groupBox8.Size = new Size(614, 632);
            groupBox8.TabIndex = 15;
            groupBox8.TabStop = false;
            groupBox8.Text = "Flight Details";
            groupBox8.Enter += groupBox8_Enter;
            // 
            // cmbPromos
            // 
            cmbPromos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPromos.FormattingEnabled = true;
            cmbPromos.Location = new Point(123, 411);
            cmbPromos.Name = "cmbPromos";
            cmbPromos.Size = new Size(459, 32);
            cmbPromos.TabIndex = 114;
            cmbPromos.SelectedIndexChanged += cmbPromos_SelectedIndexChanged;
            // 
            // lblTotslPassenger
            // 
            lblTotslPassenger.AutoSize = true;
            lblTotslPassenger.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            lblTotslPassenger.Location = new Point(136, 537);
            lblTotslPassenger.Name = "lblTotslPassenger";
            lblTotslPassenger.Size = new Size(0, 21);
            lblTotslPassenger.TabIndex = 112;
            // 
            // label41
            // 
            label41.AutoSize = true;
            label41.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label41.Location = new Point(16, 455);
            label41.Name = "label41";
            label41.Size = new Size(106, 21);
            label41.TabIndex = 107;
            label41.Text = "Any Message";
            // 
            // txtMessage
            // 
            txtMessage.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            txtMessage.Location = new Point(128, 452);
            txtMessage.Margin = new Padding(3, 4, 3, 4);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(454, 28);
            txtMessage.TabIndex = 106;
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label42.Location = new Point(67, 491);
            label42.Name = "label42";
            label42.Size = new Size(42, 21);
            label42.TabIndex = 103;
            label42.Text = "Fare";
            // 
            // txtFare
            // 
            txtFare.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            txtFare.Location = new Point(128, 488);
            txtFare.Margin = new Padding(3, 4, 3, 4);
            txtFare.Name = "txtFare";
            txtFare.ReadOnly = true;
            txtFare.Size = new Size(454, 28);
            txtFare.TabIndex = 102;
            txtFare.TextChanged += txtFare_TextChanged;
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.BackColor = Color.Transparent;
            lblReturnDate.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            lblReturnDate.Location = new Point(300, 311);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(98, 21);
            lblReturnDate.TabIndex = 101;
            lblReturnDate.Text = "Reutrn Date";
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.BackColor = Color.Transparent;
            label44.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label44.Location = new Point(15, 311);
            label44.Name = "label44";
            label44.Size = new Size(92, 21);
            label44.TabIndex = 100;
            label44.Text = "Travel Date";
            // 
            // btnBusiness
            // 
            btnBusiness.BackColor = Color.White;
            btnBusiness.BackgroundImageLayout = ImageLayout.None;
            btnBusiness.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnBusiness.Location = new Point(14, 109);
            btnBusiness.Margin = new Padding(3, 4, 3, 4);
            btnBusiness.Name = "btnBusiness";
            btnBusiness.Size = new Size(267, 51);
            btnBusiness.TabIndex = 99;
            btnBusiness.Text = "Business";
            btnBusiness.UseVisualStyleBackColor = false;
            btnBusiness.Click += btnBusiness_Click;
            // 
            // btnFirst
            // 
            btnFirst.BackColor = Color.White;
            btnFirst.BackgroundImageLayout = ImageLayout.None;
            btnFirst.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnFirst.Location = new Point(287, 113);
            btnFirst.Margin = new Padding(3, 4, 3, 4);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(295, 51);
            btnFirst.TabIndex = 98;
            btnFirst.Text = "First Class";
            btnFirst.UseVisualStyleBackColor = false;
            btnFirst.Click += btnFirst_Click;
            // 
            // btnPremium
            // 
            btnPremium.BackColor = Color.White;
            btnPremium.BackgroundImageLayout = ImageLayout.None;
            btnPremium.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnPremium.Location = new Point(287, 54);
            btnPremium.Margin = new Padding(3, 4, 3, 4);
            btnPremium.Name = "btnPremium";
            btnPremium.Size = new Size(295, 51);
            btnPremium.TabIndex = 97;
            btnPremium.Text = "Premium Economy";
            btnPremium.UseVisualStyleBackColor = false;
            btnPremium.Click += btnPremium_Click;
            // 
            // rdoRoundtrip
            // 
            rdoRoundtrip.AutoSize = true;
            rdoRoundtrip.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            rdoRoundtrip.Location = new Point(348, 179);
            rdoRoundtrip.Margin = new Padding(3, 4, 3, 4);
            rdoRoundtrip.Name = "rdoRoundtrip";
            rdoRoundtrip.Size = new Size(111, 25);
            rdoRoundtrip.TabIndex = 96;
            rdoRoundtrip.TabStop = true;
            rdoRoundtrip.Text = "Round Trip";
            rdoRoundtrip.UseVisualStyleBackColor = true;
            rdoRoundtrip.CheckedChanged += rdoRoundtrip_CheckedChanged;
            // 
            // rdoOneWay
            // 
            rdoOneWay.AutoSize = true;
            rdoOneWay.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            rdoOneWay.Location = new Point(104, 179);
            rdoOneWay.Margin = new Padding(3, 4, 3, 4);
            rdoOneWay.Name = "rdoOneWay";
            rdoOneWay.Size = new Size(130, 25);
            rdoOneWay.TabIndex = 95;
            rdoOneWay.TabStop = true;
            rdoOneWay.Text = "One Way Trip";
            rdoOneWay.UseVisualStyleBackColor = true;
            rdoOneWay.CheckedChanged += rdoOneWay_CheckedChanged;
            // 
            // label45
            // 
            label45.AutoSize = true;
            label45.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label45.Location = new Point(14, 181);
            label45.Name = "label45";
            label45.Size = new Size(78, 21);
            label45.TabIndex = 94;
            label45.Text = "Trip Type";
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.BackColor = Color.Transparent;
            label46.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label46.Location = new Point(294, 218);
            label46.Name = "label46";
            label46.Size = new Size(28, 21);
            label46.TabIndex = 93;
            label46.Text = "To";
            // 
            // cmbTo
            // 
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTo.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(300, 243);
            cmbTo.Margin = new Padding(3, 4, 3, 4);
            cmbTo.Name = "cmbTo";
            cmbTo.Size = new Size(282, 29);
            cmbTo.TabIndex = 92;
            cmbTo.SelectedIndexChanged += cmbTo_SelectedIndexChanged;
            // 
            // dtReturnDate
            // 
            dtReturnDate.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            dtReturnDate.Format = DateTimePickerFormat.Short;
            dtReturnDate.Location = new Point(300, 336);
            dtReturnDate.Margin = new Padding(3, 4, 3, 4);
            dtReturnDate.Name = "dtReturnDate";
            dtReturnDate.Size = new Size(282, 28);
            dtReturnDate.TabIndex = 88;
            // 
            // dtTravelDate
            // 
            dtTravelDate.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            dtTravelDate.Format = DateTimePickerFormat.Short;
            dtTravelDate.Location = new Point(16, 336);
            dtTravelDate.Margin = new Padding(3, 4, 3, 4);
            dtTravelDate.Name = "dtTravelDate";
            dtTravelDate.Size = new Size(278, 28);
            dtTravelDate.TabIndex = 87;
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label47.Location = new Point(41, 417);
            label47.Name = "label47";
            label47.Size = new Size(68, 21);
            label47.TabIndex = 85;
            label47.Text = "PROMO";
            // 
            // label48
            // 
            label48.AutoSize = true;
            label48.BackColor = Color.Transparent;
            label48.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label48.Location = new Point(15, 219);
            label48.Name = "label48";
            label48.Size = new Size(49, 21);
            label48.TabIndex = 84;
            label48.Text = "From";
            // 
            // cmbFrom
            // 
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrom.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(15, 243);
            cmbFrom.Margin = new Padding(3, 4, 3, 4);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Size = new Size(279, 29);
            cmbFrom.TabIndex = 83;
            cmbFrom.SelectedIndexChanged += cmbFrom_SelectedIndexChanged;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Transparent;
            btnExit.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnExit.Location = new Point(1065, 755);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(232, 31);
            btnExit.TabIndex = 14;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.Transparent;
            btnOk.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnOk.Location = new Point(794, 755);
            btnOk.Margin = new Padding(3, 4, 3, 4);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(213, 31);
            btnOk.TabIndex = 12;
            btnOk.Text = "Submit";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.Transparent;
            btnNew.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnNew.Location = new Point(128, 755);
            btnNew.Margin = new Padding(3, 4, 3, 4);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(236, 31);
            btnNew.TabIndex = 10;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Candara", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(398, 49);
            label1.Name = "label1";
            label1.Size = new Size(712, 73);
            label1.TabIndex = 17;
            label1.Text = "BOOK YOUR FLIGHT NOW!";
            // 
            // Reserve
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1507, 1055);
            Controls.Add(label1);
            Controls.Add(panel2);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Reserve";
            Text = "Reserve";
            Load += Reserve_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btneconomy;
        private Panel panel2;
        private Button btnSeatAvailability;
        private GroupBox groupBox7;
        private ComboBox cbMeal;
        private Label label31;
        private ComboBox cmbGender;
        private Label label33;
        private Label label35;
        private Label label36;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private GroupBox groupBox8;
        private Label label39;
        private Button btnPassenger;
        private Label label41;
        private TextBox txtMessage;
        private Label label42;
        private TextBox txtFare;
        private Label lblReturnDate;
        private Label label44;
        private Button btnBusiness;
        private Button btnFirst;
        private Button btnPremium;
        private RadioButton rdoRoundtrip;
        private RadioButton rdoOneWay;
        private Label label45;
        private Label label46;
        private ComboBox cmbTo;
        private DateTimePicker dtReturnDate;
        private DateTimePicker dtTravelDate;
        private Label label47;
        private Label label48;
        private ComboBox cmbFrom;
        private Button btnExit;
        private Button btnOk;
        private Button btnNew;
        private Label label1;
        private Label lblTotslPassenger;
        private ComboBox cmbPromos;
        private Label label29;
        private Label lblPNR;
    }
}