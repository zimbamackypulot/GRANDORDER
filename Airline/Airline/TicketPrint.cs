using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;

namespace Airline
{

    public partial class TicketPrint : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=airline;";
        private string pnr;
        public TicketPrint(string pnrNo)
        {
            InitializeComponent();
            this.pnr = pnrNo;
            LoadTicketDetails();
        }

        private void LoadTicketDetails()
        {
            string query = @"SELECT PNR, FirstName, LastName, Class, TravelDate, ReturnDate, TripType, 
                            `From`, `To`, Fare, Passenger, Seat 
                     FROM reservation 
                     WHERE PNR = @pnr";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pnr", pnr);

                    try
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblPNR.Text = reader["PNR"].ToString();
                                lblPassengerName.Text = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                                lblClass.Text = reader["Class"].ToString();
                                lblTravelDate.Text = reader["TravelDate"].ToString();
                                lblTripType.Text = reader["TripType"].ToString();
                                lblReturnDate.Text = reader["ReturnDate"].ToString();
                                lblOrigin.Text = reader["From"].ToString();
                                lblDestination.Text = reader["To"].ToString();
                                lblTotalFare.Text = reader["Fare"].ToString();

                                // 🆕 These are your new labels:
                                lblPassenger.Text = reader["Passenger"].ToString(); // Number of passengers
                                lblSeats.Text = reader["Seat"].ToString();         // Assigned seat numbers

                                lblPNR2.Text = reader["PNR"].ToString();
                                lblPassengerName2.Text = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                                lblClass2.Text = reader["Class"].ToString();
                                lblTravelDate2.Text = reader["TravelDate"].ToString();
                                lblTripType2.Text = reader["TripType"].ToString();
                                lblReturnDate2.Text = reader["ReturnDate"].ToString();
                                lblOrigin2.Text = reader["From"].ToString();
                                lblDestination2.Text = reader["To"].ToString();
                                lblTotalFare2.Text = reader["Fare"].ToString();

                                // 🆕 These are your new labels:
                                lblPassenger2.Text = reader["Passenger"].ToString(); // Number of passengers
                                lblSeats2.Text = reader["Seat"].ToString();         // Assigned seat number
                            }
                            else
                            {
                                MessageBox.Show("Ticket not found.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading ticket: " + ex.Message);
                    }
                }
            }
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TicketPrint_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
