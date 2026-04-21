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
    public partial class Passenger : Form
    {
        private string connectionString = "server=localhost;user id=root;password=;database=airline;";
        private string selectedClass = "";
        private PassengerInfo info = new PassengerInfo();
        public PassengerInfo Info => info;
        public Passenger(PassengerInfo existingInfo = null)
        {
            InitializeComponent();
            info = existingInfo ?? new PassengerInfo();
            InitializePassengerFields();
            LoadPassengerFieldsFromInfo(); // Load existing values
        }

        private void InitializePassengerFields()
        {
            numericAdults.Minimum = 0;
            numericAdults.Maximum = 10;
            numericChildren.Minimum = 0;
            numericChildren.Maximum = 10;
            numericInfants.Minimum = 0;
            numericInfants.Maximum = 10;

            // Default Values
            numericAdults.Value = 1; // at least 1 adult
            numericChildren.Value = 0;
            numericInfants.Value = 0;
        }

        private void LoadPassengerFieldsFromInfo()
        {
            numericAdults.Value = info.TotalAdults > 0 ? info.TotalAdults : 1;
            numericChildren.Value = info.TotalChildren;
            numericInfants.Value = info.TotalInfants;
        }

        public PassengerInfo GetPassengerInfo()
        {
            return info;
        }

        public class PassengerInfo
        {
            public int TotalAdults { get; set; }
            public int TotalChildren { get; set; }
            public int TotalInfants { get; set; }
            public int TotalPassengers { get; set; }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            info.TotalAdults = (int)numericAdults.Value;
            info.TotalChildren = (int)numericChildren.Value;
            info.TotalInfants = (int)numericInfants.Value;

            info.TotalPassengers = info.TotalAdults + info.TotalChildren + info.TotalInfants;

            // Close the form
            this.DialogResult = DialogResult.OK;
            this.Hide();
        }

        public void SetPassengerValues(PassengerInfo existing)
        {
            numericAdults.Value = existing.TotalAdults > 0 ? existing.TotalAdults : 1;
            numericChildren.Value = existing.TotalChildren;
            numericInfants.Value = existing.TotalInfants;
        }

        private void Passenger_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(128, 169, 169, 169);
            panel1.Visible = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
