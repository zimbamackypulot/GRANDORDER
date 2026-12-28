using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Airline
{
    public partial class User : Form
    {
        private static string userEmail;
        private static string userContact;

        public User()
        {
            InitializeComponent();

            var departures = new ToolStripMenuItem("Departures") { Font = airlineTicketToolStripMenuItem.Font };
            departures.Click += departuresToolStripMenuItem_Click;
            var status = new ToolStripMenuItem("Ticket Status") { Font = airlineTicketToolStripMenuItem.Font };
            status.Click += ticketStatusToolStripMenuItem_Click;
            menuStrip1.Items.Insert(1, departures);
            menuStrip1.Items.Insert(2, status);
            Modern.Apply(this);
        }

        public static void SetUserInfo(string email, string contact)
        {
            userEmail = email;
            userContact = contact;
        }
        public static string GetUserEmail() => userEmail;
        public static string GetUserContact() => userContact;

        private void departuresToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            new ListForm("Departures",
                "SELECT Source, Destination, Weekday AS Days, EconomyClassFare, PremiumClassFare, BusinessClassFare, FirstClassFare FROM sector ORDER BY Source, Destination",
                null).Show();
        }



        private void airlineTicketToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string email = GetUserEmail();      // Get stored email
            string contact = GetUserContact();  // Get stored contact
            Reserve reserve = new Reserve(email, contact);
            reserve.Show();
            this.Hide();
        }



        private void aboutUsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About_Us about_Us = new About_Us();
            about_Us.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Landing().Show();
            this.Hide();

        }

        

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ticketStatusToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // Reservations are tied to the signed-in user's contact number.
            new ListForm("Ticket Status",
                "SELECT PNR, FirstName, LastName, `From`, `To`, TravelDate, Class, Seat, Fare, BookingStatus FROM reservation WHERE Contact = @contact ORDER BY TravelDate DESC",
                pnr => new TicketPrint(pnr).ShowDialog(),
                new MySql.Data.MySqlClient.MySqlParameter("@contact", GetUserContact())).Show();
        }

        private void User_Load(object sender, EventArgs e)
        {

        }
    }
}
