using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Airline
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            var archive = new ToolStripMenuItem("Archive") { Font = logoutToolStripMenuItem.Font };
            archive.Click += archiveFormToolStripMenuItem1_Click!;
            menuStrip1.Items.Insert(menuStrip1.Items.IndexOf(logoutToolStripMenuItem), archive);
            Modern.Apply(this);
        }

        private void aircraftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Aircraft aircraft = new Aircraft();
            aircraft.Show();
            this.Hide();
        }

        private void sectorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sector sector = new Sector();
            sector.Show();
            this.Hide();
        }

       




        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Landing().Show();
            this.Hide();
        }

        private void managePromosFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagePromos_Form managePromos_Form = new ManagePromos_Form();
            managePromos_Form.Show();
            this.Hide();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(128, 169, 169, 169);
            panel1.Visible = true;
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void reservationMonitoringToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvReservationMonitoring reservationMonitoring = new dgvReservationMonitoring();
            reservationMonitoring.Show();
            this.Hide();
        }

        private void archiveFormToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new ListForm("Archive - Cancelled Reservations",
                "SELECT * FROM reservation WHERE BookingStatus = 'Cancelled' ORDER BY TravelDate DESC",
                null).Show();
        }
    }
}
