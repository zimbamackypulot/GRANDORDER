namespace Airline
{
    partial class dgvReservationMonitoring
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dgvReservationMonitoring));
            cmbStatus = new Panel();
            label3 = new Label();
            cmbFilterStatus = new ComboBox();
            btnFilter = new Button();
            btnUpdate = new Button();
            btnReset = new Button();
            label10 = new Label();
            label9 = new Label();
            cmbTripType = new ComboBox();
            label8 = new Label();
            cmbStatusUpdate = new ComboBox();
            label5 = new Label();
            cmbPreferredClass = new ComboBox();
            label7 = new Label();
            cmbDestination = new ComboBox();
            label6 = new Label();
            cmbOrigin = new ComboBox();
            label4 = new Label();
            dtFlightDate = new DateTimePicker();
            label2 = new Label();
            txtSearch = new TextBox();
            dgvMonitoring = new DataGridView();
            btnLoad = new Button();
            btnBack = new Button();
            label1 = new Label();
            cmbStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonitoring).BeginInit();
            SuspendLayout();
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.Transparent;
            cmbStatus.Controls.Add(label3);
            cmbStatus.Controls.Add(cmbFilterStatus);
            cmbStatus.Controls.Add(btnFilter);
            cmbStatus.Controls.Add(btnUpdate);
            cmbStatus.Controls.Add(btnReset);
            cmbStatus.Controls.Add(label10);
            cmbStatus.Controls.Add(label9);
            cmbStatus.Controls.Add(cmbTripType);
            cmbStatus.Controls.Add(label8);
            cmbStatus.Controls.Add(cmbStatusUpdate);
            cmbStatus.Controls.Add(label5);
            cmbStatus.Controls.Add(cmbPreferredClass);
            cmbStatus.Controls.Add(label7);
            cmbStatus.Controls.Add(cmbDestination);
            cmbStatus.Controls.Add(label6);
            cmbStatus.Controls.Add(cmbOrigin);
            cmbStatus.Controls.Add(label4);
            cmbStatus.Controls.Add(dtFlightDate);
            cmbStatus.Controls.Add(label2);
            cmbStatus.Controls.Add(txtSearch);
            cmbStatus.Controls.Add(dgvMonitoring);
            cmbStatus.Controls.Add(btnLoad);
            cmbStatus.Controls.Add(btnBack);
            cmbStatus.Location = new Point(43, 87);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(1142, 655);
            cmbStatus.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label3.Location = new Point(39, 425);
            label3.Name = "label3";
            label3.Size = new Size(82, 21);
            label3.TabIndex = 28;
            label3.Text = "Trip Type:";
            // 
            // cmbFilterStatus
            // 
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterStatus.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbFilterStatus.FormattingEnabled = true;
            cmbFilterStatus.Location = new Point(39, 448);
            cmbFilterStatus.Name = "cmbFilterStatus";
            cmbFilterStatus.Size = new Size(161, 29);
            cmbFilterStatus.TabIndex = 27;
            // 
            // btnFilter
            // 
            btnFilter.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnFilter.Location = new Point(328, 97);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(94, 29);
            btnFilter.TabIndex = 26;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnUpdate.Location = new Point(553, 603);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 24;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnReset.Location = new Point(884, 603);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 23;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label10.Location = new Point(39, 71);
            label10.Name = "label10";
            label10.Size = new Size(113, 21);
            label10.TabIndex = 22;
            label10.Text = "Search Query:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label9.Location = new Point(39, 195);
            label9.Name = "label9";
            label9.Size = new Size(82, 21);
            label9.TabIndex = 21;
            label9.Text = "Trip Type:";
            // 
            // cmbTripType
            // 
            cmbTripType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTripType.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbTripType.FormattingEnabled = true;
            cmbTripType.Location = new Point(39, 218);
            cmbTripType.Name = "cmbTripType";
            cmbTripType.Size = new Size(283, 29);
            cmbTripType.TabIndex = 20;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label8.Location = new Point(671, 71);
            label8.Name = "label8";
            label8.Size = new Size(59, 21);
            label8.TabIndex = 19;
            label8.Text = "Status:";
            // 
            // cmbStatusUpdate
            // 
            cmbStatusUpdate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusUpdate.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbStatusUpdate.FormattingEnabled = true;
            cmbStatusUpdate.Location = new Point(738, 68);
            cmbStatusUpdate.Name = "cmbStatusUpdate";
            cmbStatusUpdate.Size = new Size(151, 29);
            cmbStatusUpdate.TabIndex = 18;
            cmbStatusUpdate.SelectedIndexChanged += cmbStatusUpdate_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label5.Location = new Point(39, 138);
            label5.Name = "label5";
            label5.Size = new Size(125, 21);
            label5.TabIndex = 17;
            label5.Text = "Preferred Class:";
            // 
            // cmbPreferredClass
            // 
            cmbPreferredClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPreferredClass.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbPreferredClass.FormattingEnabled = true;
            cmbPreferredClass.Location = new Point(39, 161);
            cmbPreferredClass.Name = "cmbPreferredClass";
            cmbPreferredClass.Size = new Size(283, 29);
            cmbPreferredClass.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label7.Location = new Point(192, 270);
            label7.Name = "label7";
            label7.Size = new Size(101, 21);
            label7.TabIndex = 15;
            label7.Text = "Destinatiion:";
            // 
            // cmbDestination
            // 
            cmbDestination.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestination.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbDestination.FormattingEnabled = true;
            cmbDestination.Location = new Point(192, 293);
            cmbDestination.Name = "cmbDestination";
            cmbDestination.Size = new Size(130, 29);
            cmbDestination.TabIndex = 14;
            cmbDestination.SelectedIndexChanged += cmbDestination_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label6.Location = new Point(39, 270);
            label6.Name = "label6";
            label6.Size = new Size(59, 21);
            label6.TabIndex = 13;
            label6.Text = "Origin:";
            // 
            // cmbOrigin
            // 
            cmbOrigin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigin.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            cmbOrigin.FormattingEnabled = true;
            cmbOrigin.Location = new Point(39, 293);
            cmbOrigin.Name = "cmbOrigin";
            cmbOrigin.Size = new Size(130, 29);
            cmbOrigin.TabIndex = 12;
            cmbOrigin.SelectedIndexChanged += cmbOrigin_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            label4.Location = new Point(39, 351);
            label4.Name = "label4";
            label4.Size = new Size(92, 21);
            label4.TabIndex = 9;
            label4.Text = "Flight Date:";
            // 
            // dtFlightDate
            // 
            dtFlightDate.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            dtFlightDate.Location = new Point(39, 384);
            dtFlightDate.Name = "dtFlightDate";
            dtFlightDate.Size = new Size(283, 28);
            dtFlightDate.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(134, 22);
            label2.Name = "label2";
            label2.Size = new Size(80, 28);
            label2.TabIndex = 5;
            label2.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            txtSearch.Location = new Point(39, 97);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(283, 28);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvMonitoring
            // 
            dgvMonitoring.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonitoring.Location = new Point(514, 138);
            dgvMonitoring.Name = "dgvMonitoring";
            dgvMonitoring.RowHeadersWidth = 51;
            dgvMonitoring.Size = new Size(544, 431);
            dgvMonitoring.TabIndex = 3;
            dgvMonitoring.CellContentClick += dgvMonitoring_CellContentClick_1;
            // 
            // btnLoad
            // 
            btnLoad.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnLoad.Location = new Point(39, 540);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 29);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Candara", 10.2F, FontStyle.Bold);
            btnBack.Location = new Point(228, 540);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 1;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Candara", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(347, 21);
            label1.Name = "label1";
            label1.Size = new Size(512, 49);
            label1.TabIndex = 3;
            label1.Text = "RESERVATION MONITORING";
            label1.Click += label1_Click;
            // 
            // dgvReservationMonitoring
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1241, 781);
            Controls.Add(cmbStatus);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "dgvReservationMonitoring";
            Text = "ReservationMonitoring";
            Load += ReservationMonitoring_Load;
            cmbStatus.ResumeLayout(false);
            cmbStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonitoring).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel cmbStatus;
        private Button btnBack;
        private Label label1;
        private Button btnLoad;
        private DataGridView dgvMonitoring;
        private TextBox txtSearch;
        private Label label2;
        private Label label4;
        private DateTimePicker dtFlightDate;
        private Label label5;
        private ComboBox cmbPreferredClass;
        private Label label7;
        private ComboBox cmbDestination;
        private Label label6;
        private ComboBox cmbOrigin;
        private Label label8;
        private ComboBox cmbStatusUpdate;
        private Label label9;
        private ComboBox cmbTripType;
        private Label label10;
        private Button btnUpdate;
        private Button btnReset;
        private Button btnFilter;
        private Label label3;
        private ComboBox cmbFilterStatus;
    }
}