namespace Airline
{
    partial class Sector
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sector));
            btnBack = new Button();
            btnLoad = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnNew = new Button();
            groupBox1 = new GroupBox();
            txtPremiumClassFare = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtEconomyClassFare = new TextBox();
            txtBusinessClassFare = new TextBox();
            txtFirstClassFare = new TextBox();
            cmbWeekdayDisplay = new ComboBox();
            label1 = new Label();
            btnCancel = new Button();
            btnSubmit = new Button();
            txtSectorID = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label8 = new Label();
            label9 = new Label();
            dgvSectors = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            txtOperatingDays = new TextBox();
            cmbOrigin = new ComboBox();
            cmbDestination = new ComboBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSectors).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 224, 192);
            btnBack.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnBack.Location = new Point(1394, 432);
            btnBack.Margin = new Padding(3, 4, 3, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(86, 31);
            btnBack.TabIndex = 17;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(255, 224, 192);
            btnLoad.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnLoad.Location = new Point(1034, 432);
            btnLoad.Margin = new Padding(3, 4, 3, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(86, 31);
            btnLoad.TabIndex = 16;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(255, 224, 192);
            btnUpdate.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnUpdate.Location = new Point(903, 432);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(86, 31);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 224, 192);
            btnDelete.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnDelete.Location = new Point(1280, 432);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(86, 31);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(255, 224, 192);
            btnSave.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnSave.Location = new Point(1156, 432);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(86, 31);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(255, 224, 192);
            btnNew.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnNew.Location = new Point(654, 432);
            btnNew.Margin = new Padding(3, 4, 3, 4);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(86, 31);
            btnNew.TabIndex = 12;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 224, 192);
            groupBox1.Controls.Add(txtPremiumClassFare);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtEconomyClassFare);
            groupBox1.Controls.Add(txtBusinessClassFare);
            groupBox1.Controls.Add(txtFirstClassFare);
            groupBox1.Font = new Font("Candara", 12F, FontStyle.Bold);
            groupBox1.Location = new Point(1102, 124);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(378, 276);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Fares";
            // 
            // txtPremiumClassFare
            // 
            txtPremiumClassFare.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            txtPremiumClassFare.Location = new Point(188, 211);
            txtPremiumClassFare.Margin = new Padding(3, 4, 3, 4);
            txtPremiumClassFare.Name = "txtPremiumClassFare";
            txtPremiumClassFare.Size = new Size(159, 28);
            txtPremiumClassFare.TabIndex = 7;
            txtPremiumClassFare.TextChanged += txtPremiumClassFare_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label7.Location = new Point(28, 217);
            label7.Name = "label7";
            label7.Size = new Size(148, 21);
            label7.TabIndex = 6;
            label7.Text = "Premium Economy";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label6.Location = new Point(30, 169);
            label6.Name = "label6";
            label6.Size = new Size(78, 21);
            label6.TabIndex = 5;
            label6.Text = "Economy";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label5.Location = new Point(28, 101);
            label5.Name = "label5";
            label5.Size = new Size(72, 21);
            label5.TabIndex = 4;
            label5.Text = "Business";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label4.Location = new Point(28, 39);
            label4.Name = "label4";
            label4.Size = new Size(42, 21);
            label4.TabIndex = 3;
            label4.Text = "First";
            // 
            // txtEconomyClassFare
            // 
            txtEconomyClassFare.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            txtEconomyClassFare.Location = new Point(189, 163);
            txtEconomyClassFare.Margin = new Padding(3, 4, 3, 4);
            txtEconomyClassFare.Name = "txtEconomyClassFare";
            txtEconomyClassFare.Size = new Size(158, 28);
            txtEconomyClassFare.TabIndex = 2;
            txtEconomyClassFare.TextChanged += txtEconomyClassFare_TextChanged;
            // 
            // txtBusinessClassFare
            // 
            txtBusinessClassFare.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            txtBusinessClassFare.Location = new Point(188, 95);
            txtBusinessClassFare.Margin = new Padding(3, 4, 3, 4);
            txtBusinessClassFare.Name = "txtBusinessClassFare";
            txtBusinessClassFare.Size = new Size(157, 28);
            txtBusinessClassFare.TabIndex = 1;
            txtBusinessClassFare.TextChanged += txtBusinessClassFare_TextChanged;
            // 
            // txtFirstClassFare
            // 
            txtFirstClassFare.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            txtFirstClassFare.Location = new Point(188, 33);
            txtFirstClassFare.Margin = new Padding(3, 4, 3, 4);
            txtFirstClassFare.Name = "txtFirstClassFare";
            txtFirstClassFare.Size = new Size(157, 28);
            txtFirstClassFare.TabIndex = 0;
            txtFirstClassFare.TextChanged += txtFirstClassFare_TextChanged;
            // 
            // cmbWeekdayDisplay
            // 
            cmbWeekdayDisplay.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWeekdayDisplay.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbWeekdayDisplay.FormattingEnabled = true;
            cmbWeekdayDisplay.Location = new Point(806, 371);
            cmbWeekdayDisplay.Margin = new Padding(3, 4, 3, 4);
            cmbWeekdayDisplay.Name = "cmbWeekdayDisplay";
            cmbWeekdayDisplay.Size = new Size(244, 29);
            cmbWeekdayDisplay.TabIndex = 19;
            cmbWeekdayDisplay.SelectedIndexChanged += cmbWeekdayDisplay_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 224, 192);
            label1.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label1.Location = new Point(651, 131);
            label1.Name = "label1";
            label1.Size = new Size(79, 21);
            label1.TabIndex = 20;
            label1.Text = "Sector ID";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(255, 224, 192);
            btnCancel.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnCancel.Location = new Point(782, 432);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(86, 31);
            btnCancel.TabIndex = 22;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(255, 224, 192);
            btnSubmit.Font = new Font("Candara", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(964, 124);
            btnSubmit.Margin = new Padding(3, 4, 3, 4);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(86, 31);
            btnSubmit.TabIndex = 21;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txtSectorID
            // 
            txtSectorID.Font = new Font("Candara", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSectorID.Location = new Point(759, 124);
            txtSectorID.Margin = new Padding(3, 4, 3, 4);
            txtSectorID.Name = "txtSectorID";
            txtSectorID.Size = new Size(163, 28);
            txtSectorID.TabIndex = 23;
            txtSectorID.TextChanged += txtSectorID_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(255, 224, 192);
            label2.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label2.Location = new Point(651, 204);
            label2.Name = "label2";
            label2.Size = new Size(55, 21);
            label2.TabIndex = 26;
            label2.Text = "Origin";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(255, 224, 192);
            label3.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label3.Location = new Point(654, 319);
            label3.Name = "label3";
            label3.Size = new Size(93, 21);
            label3.TabIndex = 27;
            label3.Text = "Destination";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.FromArgb(255, 224, 192);
            label8.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label8.Location = new Point(654, 377);
            label8.Name = "label8";
            label8.Size = new Size(122, 21);
            label8.TabIndex = 28;
            label8.Text = "Operating Days";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Candara", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(651, 37);
            label9.Name = "label9";
            label9.Size = new Size(159, 49);
            label9.TabIndex = 30;
            label9.Text = "SECTOR";
            // 
            // dgvSectors
            // 
            dgvSectors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSectors.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8 });
            dgvSectors.Location = new Point(594, 502);
            dgvSectors.Margin = new Padding(3, 4, 3, 4);
            dgvSectors.Name = "dgvSectors";
            dgvSectors.RowHeadersWidth = 51;
            dgvSectors.Size = new Size(1010, 188);
            dgvSectors.TabIndex = 31;
            dgvSectors.CellContentClick += dgvSectors_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "SectorID";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Source";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Destination";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "OperatingDays";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "FirstClassSeats";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "BusinessClassSeats";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 125;
            // 
            // Column7
            // 
            Column7.HeaderText = "EconomyClassSeats";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 125;
            // 
            // Column8
            // 
            Column8.HeaderText = "PremiumClassSeats";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.Width = 125;
            // 
            // txtOperatingDays
            // 
            txtOperatingDays.Location = new Point(965, 163);
            txtOperatingDays.Margin = new Padding(3, 4, 3, 4);
            txtOperatingDays.Multiline = true;
            txtOperatingDays.Name = "txtOperatingDays";
            txtOperatingDays.Size = new Size(85, 128);
            txtOperatingDays.TabIndex = 32;
            // 
            // cmbOrigin
            // 
            cmbOrigin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigin.Font = new Font("Candara", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbOrigin.FormattingEnabled = true;
            cmbOrigin.Location = new Point(759, 196);
            cmbOrigin.Margin = new Padding(3, 4, 3, 4);
            cmbOrigin.Name = "cmbOrigin";
            cmbOrigin.Size = new Size(163, 29);
            cmbOrigin.TabIndex = 33;
            cmbOrigin.SelectedIndexChanged += cmbOrigin_SelectedIndexChanged;
            // 
            // cmbDestination
            // 
            cmbDestination.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestination.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbDestination.FormattingEnabled = true;
            cmbDestination.Location = new Point(806, 314);
            cmbDestination.Margin = new Padding(3, 4, 3, 4);
            cmbDestination.Name = "cmbDestination";
            cmbDestination.Size = new Size(244, 29);
            cmbDestination.TabIndex = 34;
            cmbDestination.SelectedIndexChanged += cmbDestination_SelectedIndexChanged;
            // 
            // Sector
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1632, 720);
            Controls.Add(cmbDestination);
            Controls.Add(cmbOrigin);
            Controls.Add(txtOperatingDays);
            Controls.Add(dgvSectors);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtSectorID);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(label1);
            Controls.Add(cmbWeekdayDisplay);
            Controls.Add(groupBox1);
            Controls.Add(btnBack);
            Controls.Add(btnLoad);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(btnNew);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Sector";
            Text = "Sector";
            Load += Sector_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSectors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Button btnLoad;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSave;
        private Button btnNew;
        private GroupBox groupBox1;
        private TextBox txtPremiumClassFare;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtEconomyClassFare;
        private TextBox txtBusinessClassFare;
        private TextBox txtFirstClassFare;
        private ComboBox cmbWeekdayDisplay;
        private Label label1;
        private Button btnCancel;
        private Button btnSubmit;
        private TextBox txtSectorID;
        private Label label2;
        private Label label3;
        private Label label8;
        private Label label9;
        private DataGridView dgvSectors;
        private TextBox txtOperatingDays;
        private ComboBox cmbOrigin;
        private ComboBox cmbDestination;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
    }
}