namespace Airline
{
    partial class Home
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
            menuStrip1 = new MenuStrip();
            addAirlineDetailToolStripMenuItem = new ToolStripMenuItem();
            aircraftToolStripMenuItem = new ToolStripMenuItem();
            sectorToolStripMenuItem = new ToolStripMenuItem();
            managePromosFormToolStripMenuItem = new ToolStripMenuItem();
            archiveFormToolStripMenuItem = new ToolStripMenuItem();
            reservationMonitoringToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { addAirlineDetailToolStripMenuItem, managePromosFormToolStripMenuItem, archiveFormToolStripMenuItem, reservationMonitoringToolStripMenuItem, logoutToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(1114, 34);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // addAirlineDetailToolStripMenuItem
            // 
            addAirlineDetailToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aircraftToolStripMenuItem, sectorToolStripMenuItem });
            addAirlineDetailToolStripMenuItem.Font = new Font("Candara", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addAirlineDetailToolStripMenuItem.Name = "addAirlineDetailToolStripMenuItem";
            addAirlineDetailToolStripMenuItem.Size = new Size(166, 28);
            addAirlineDetailToolStripMenuItem.Text = "Add Airline Detail";
            // 
            // aircraftToolStripMenuItem
            // 
            aircraftToolStripMenuItem.Name = "aircraftToolStripMenuItem";
            aircraftToolStripMenuItem.Size = new Size(224, 28);
            aircraftToolStripMenuItem.Text = "Airline";
            aircraftToolStripMenuItem.Click += aircraftToolStripMenuItem_Click;
            // 
            // sectorToolStripMenuItem
            // 
            sectorToolStripMenuItem.Name = "sectorToolStripMenuItem";
            sectorToolStripMenuItem.Size = new Size(224, 28);
            sectorToolStripMenuItem.Text = "Sector";
            sectorToolStripMenuItem.Click += sectorToolStripMenuItem_Click;
            // 
            // managePromosFormToolStripMenuItem
            // 
            managePromosFormToolStripMenuItem.Font = new Font("Candara", 11.25F, FontStyle.Bold);
            managePromosFormToolStripMenuItem.Name = "managePromosFormToolStripMenuItem";
            managePromosFormToolStripMenuItem.Size = new Size(199, 28);
            managePromosFormToolStripMenuItem.Text = "ManagePromos Form";
            managePromosFormToolStripMenuItem.Click += managePromosFormToolStripMenuItem_Click;
            // 
            // archiveFormToolStripMenuItem
            // 
            archiveFormToolStripMenuItem.Name = "archiveFormToolStripMenuItem";
            archiveFormToolStripMenuItem.Size = new Size(14, 28);
            // 
            // reservationMonitoringToolStripMenuItem
            // 
            reservationMonitoringToolStripMenuItem.Font = new Font("Candara", 12F, FontStyle.Bold);
            reservationMonitoringToolStripMenuItem.Name = "reservationMonitoringToolStripMenuItem";
            reservationMonitoringToolStripMenuItem.Size = new Size(223, 28);
            reservationMonitoringToolStripMenuItem.Text = "ReservationMonitoring";
            reservationMonitoringToolStripMenuItem.Click += reservationMonitoringToolStripMenuItem_Click;
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Font = new Font("Candara", 11.25F, FontStyle.Bold);
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(82, 28);
            logoutToolStripMenuItem.Text = "Logout";
            logoutToolStripMenuItem.Click += logoutToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(47, 101);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1029, 528);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Candara", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(461, 13);
            label1.Name = "label1";
            label1.Size = new Size(218, 73);
            label1.TabIndex = 7;
            label1.Text = "ADMIN";
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Firefly_20250328120316;
            ClientSize = new Size(1114, 825);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(1132, 872);
            MinimumSize = new Size(1132, 872);
            Name = "Home";
            Text = "Home";
            Load += Home_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem addAirlineDetailToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private Panel panel1;
        private Label label1;
        private ToolStripMenuItem aircraftToolStripMenuItem;
        private ToolStripMenuItem sectorToolStripMenuItem;
        private ToolStripMenuItem managePromosFormToolStripMenuItem;
        private ToolStripMenuItem archiveFormToolStripMenuItem;
        private ToolStripMenuItem reservationMonitoringToolStripMenuItem;
    }
}