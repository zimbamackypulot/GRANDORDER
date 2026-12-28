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
        string connectionString = Db.ConnectionString;
        private string pnr;
        public TicketPrint(string pnrNo)
        {
            InitializeComponent();
            this.pnr = pnrNo;
            LoadTicketDetails();
            Modern.Apply(this);
        }

        private void LoadTicketDetails()
        {
            string query = @"SELECT PNR, FirstName, LastName, Class, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS TravelDate, DATE_FORMAT(ReturnDate, '%Y-%m-%d') AS ReturnDate, TripType, 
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
            using var image = new Bitmap(panel1.Width, panel1.Height);
            panel1.DrawToBitmap(image, new Rectangle(Point.Empty, panel1.Size));

            using var document = new System.Drawing.Printing.PrintDocument();
            document.PrintPage += (s, args) =>
            {
                Rectangle page = args.MarginBounds;
                float scale = Math.Min((float)page.Width / image.Width, (float)page.Height / image.Height);
                args.Graphics!.DrawImage(image, page.X, page.Y, image.Width * scale, image.Height * scale);
            };

            using var dialog = new PrintDialog { Document = document, UseEXDialog = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                document.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Print error: " + ex.Message);
            }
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
