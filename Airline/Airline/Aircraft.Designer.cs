namespace Airline
{
    partial class Aircraft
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Aircraft));
            groupBox1 = new GroupBox();
            txtPremiumClass = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtEconomyClass = new TextBox();
            txtBusinessClass = new TextBox();
            txtFirstClass = new TextBox();
            dgvAirlines = new DataGridView();
            AircraftTypeid = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            btnNew = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnLoad = new Button();
            btnBack = new Button();
            btnSubmit = new Button();
            btnCancel = new Button();
            label2 = new Label();
            label3 = new Label();
            label9 = new Label();
            cmbAirlineName = new ComboBox();
            txtAircraftID = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAirlines).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtPremiumClass);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtEconomyClass);
            groupBox1.Controls.Add(txtBusinessClass);
            groupBox1.Controls.Add(txtFirstClass);
            groupBox1.Font = new Font("Candara", 12F, FontStyle.Bold);
            groupBox1.Location = new Point(471, 284);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(410, 304);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seats";
            // 
            // txtPremiumClass
            // 
            txtPremiumClass.Location = new Point(217, 232);
            txtPremiumClass.Margin = new Padding(3, 4, 3, 4);
            txtPremiumClass.Name = "txtPremiumClass";
            txtPremiumClass.Size = new Size(161, 32);
            txtPremiumClass.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(32, 243);
            label7.Name = "label7";
            label7.Size = new Size(173, 24);
            label7.TabIndex = 6;
            label7.Text = "Premium Economy";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(34, 188);
            label6.Name = "label6";
            label6.Size = new Size(90, 24);
            label6.TabIndex = 5;
            label6.Text = "Economy";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 121);
            label5.Name = "label5";
            label5.Size = new Size(83, 24);
            label5.TabIndex = 4;
            label5.Text = "Business";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 59);
            label4.Name = "label4";
            label4.Size = new Size(48, 24);
            label4.TabIndex = 3;
            label4.Text = "First";
            // 
            // txtEconomyClass
            // 
            txtEconomyClass.Location = new Point(217, 184);
            txtEconomyClass.Margin = new Padding(3, 4, 3, 4);
            txtEconomyClass.Name = "txtEconomyClass";
            txtEconomyClass.Size = new Size(161, 32);
            txtEconomyClass.TabIndex = 2;
            // 
            // txtBusinessClass
            // 
            txtBusinessClass.Location = new Point(217, 121);
            txtBusinessClass.Margin = new Padding(3, 4, 3, 4);
            txtBusinessClass.Name = "txtBusinessClass";
            txtBusinessClass.Size = new Size(161, 32);
            txtBusinessClass.TabIndex = 1;
            // 
            // txtFirstClass
            // 
            txtFirstClass.Location = new Point(217, 59);
            txtFirstClass.Margin = new Padding(3, 4, 3, 4);
            txtFirstClass.Name = "txtFirstClass";
            txtFirstClass.Size = new Size(161, 32);
            txtFirstClass.TabIndex = 0;
            // 
            // dgvAirlines
            // 
            dgvAirlines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAirlines.Columns.AddRange(new DataGridViewColumn[] { AircraftTypeid, Column1, Column2, Column3, Column4, Column5 });
            dgvAirlines.Location = new Point(450, 771);
            dgvAirlines.Margin = new Padding(3, 4, 3, 4);
            dgvAirlines.Name = "dgvAirlines";
            dgvAirlines.RowHeadersWidth = 51;
            dgvAirlines.Size = new Size(735, 161);
            dgvAirlines.TabIndex = 3;
            dgvAirlines.CellContentClick += dgvAirlines_CellContentClick;
            // 
            // AircraftTypeid
            // 
            AircraftTypeid.HeaderText = "AircraftTypeid";
            AircraftTypeid.MinimumWidth = 6;
            AircraftTypeid.Name = "AircraftTypeid";
            AircraftTypeid.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "AirlineName";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "FirstClassSeats";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "BusinessClassSeats";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "EconomyClassSeats";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "PremiumClassSeats";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // btnNew
            // 
            btnNew.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnNew.Location = new Point(990, 144);
            btnNew.Margin = new Padding(3, 4, 3, 4);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(86, 31);
            btnNew.TabIndex = 6;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnSave.Location = new Point(990, 221);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(86, 31);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnDelete.Location = new Point(990, 299);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(86, 31);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnUpdate.Location = new Point(990, 364);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(86, 31);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnLoad
            // 
            btnLoad.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnLoad.Location = new Point(990, 448);
            btnLoad.Margin = new Padding(3, 4, 3, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(86, 31);
            btnLoad.TabIndex = 10;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnBack.Location = new Point(990, 521);
            btnBack.Margin = new Padding(3, 4, 3, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(86, 31);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnSubmit.Location = new Point(795, 152);
            btnSubmit.Margin = new Padding(3, 4, 3, 4);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(86, 31);
            btnSubmit.TabIndex = 12;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Candara", 12F, FontStyle.Bold);
            btnCancel.Location = new Point(795, 221);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(86, 31);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Candara", 12F, FontStyle.Bold);
            label2.Location = new Point(471, 151);
            label2.Name = "label2";
            label2.Size = new Size(145, 24);
            label2.TabIndex = 14;
            label2.Text = "Aircraft Type ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Candara", 12F, FontStyle.Bold);
            label3.Location = new Point(471, 225);
            label3.Name = "label3";
            label3.Size = new Size(121, 24);
            label3.TabIndex = 15;
            label3.Text = "Airline Name";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Candara", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(471, 41);
            label9.Name = "label9";
            label9.Size = new Size(184, 54);
            label9.TabIndex = 31;
            label9.Text = " AIRLINE";
            // 
            // cmbAirlineName
            // 
            cmbAirlineName.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAirlineName.Font = new Font("Candara", 12F, FontStyle.Bold);
            cmbAirlineName.FormattingEnabled = true;
            cmbAirlineName.Location = new Point(630, 221);
            cmbAirlineName.Margin = new Padding(3, 4, 3, 4);
            cmbAirlineName.Name = "cmbAirlineName";
            cmbAirlineName.Size = new Size(148, 32);
            cmbAirlineName.TabIndex = 33;
            cmbAirlineName.SelectedIndexChanged += cmbAirlineName_SelectedIndexChanged;
            // 
            // txtAircraftID
            // 
            txtAircraftID.Font = new Font("Candara", 12F, FontStyle.Bold);
            txtAircraftID.Location = new Point(630, 147);
            txtAircraftID.Margin = new Padding(3, 4, 3, 4);
            txtAircraftID.Name = "txtAircraftID";
            txtAircraftID.Size = new Size(148, 32);
            txtAircraftID.TabIndex = 34;
            // 
            // Aircraft
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1197, 937);
            Controls.Add(txtAircraftID);
            Controls.Add(cmbAirlineName);
            Controls.Add(label9);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(btnBack);
            Controls.Add(btnLoad);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(btnNew);
            Controls.Add(dgvAirlines);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(1215, 984);
            MinimumSize = new Size(1215, 952);
            Name = "Aircraft";
            Text = "Airline";
            Load += Aircraft_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAirlines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox1;
        private TextBox txtBusinessClass;
        private TextBox txtFirstClass;
        private Label label5;
        private Label label4;
        private TextBox txtEconomyClass;
        private DataGridView dgvAirlines;
        private Button btnNew;
        private Button btnSave;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnLoad;
        private Button btnBack;
        private Button btnSubmit;
        private Button btnCancel;
        private Label label2;
        private Label label3;
        private TextBox txtPremiumClass;
        private Label label7;
        private Label label6;
        private DataGridViewTextBoxColumn AircraftTypeid;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Label label9;
        private ComboBox cmbAirlineName;
        private TextBox txtAircraftID;
    }
}