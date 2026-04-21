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

        }

        public static void SetUserInfo(string email, string contact)
        {
            userEmail = email;
            userContact = contact;
        }
        public static string GetUserEmail() => userEmail;
        public static string GetUserContact() => userContact;

        private void departuresToolStripMenuItem_Click(object sender, EventArgs e)
        {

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
            chkPassword form1 = new chkPassword();
            form1.Show();
            this.Hide();

        }

        

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ticketStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void User_Load(object sender, EventArgs e)
        {

        }
    }
}
