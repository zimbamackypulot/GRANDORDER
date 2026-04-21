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

namespace Airline
{
    public partial class CheckSeat : Form
    {
        private int totalPassengerCount = 1;
        private string selectedClass;
        private List<Button> selectedSeats = new List<Button>();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> SelectedSeatNames { get; set; } = new List<string>();
        private List<string> preSelectedSeatNames = new List<string>();
        private Dictionary<Button, string> seatMap = new Dictionary<Button, string>();
        public CheckSeat(int passengerCount, string selectedClass)
        {
            InitializeComponent();
            this.selectedClass = selectedClass;
            SetPassengerCount(passengerCount);

            InitializeSeatButtons();
        }


        public void SetPassengerCount(int count)
        {
            totalPassengerCount = count > 0 ? count : 1;  // Default to 1 if count is 0 or less
        }

        private void InitializeSeatButtons()
        {
            seatMap = new Dictionary<Button, string>
{
    // First Class
    { btnFirst1, "A1" }, { btnFirst2, "A2" }, { btnFirst3, "A3" }, { btnFirst4, "A4" }, { btnFirst5, "A5" },
    { btnFirst6, "B1" }, { btnFirst7, "B2" }, { btnFirst8, "B3" }, { btnFirst9, "B4" }, { btnFirst10, "B5" },
    { btnFirst11, "C1" }, { btnFirst12, "C2" }, { btnFirst13, "C3" }, { btnFirst14, "C4" }, { btnFirst15, "C5" },
    { btnFirst16, "C6" },

    // Business Class
    { btnBusiness1, "D1" }, { btnBusiness2, "D2" }, { btnBusiness3, "D3" }, { btnBusiness4, "D4" }, { btnBusiness5, "D5" },
    { btnBusiness6, "E1" }, { btnBusiness7, "E2" }, { btnBusiness8, "E3" }, { btnBusiness9, "E4" }, { btnBusiness10, "E5" },
    { btnBusiness11, "F1" }, { btnBusiness12, "F2" }, { btnBusiness13, "F3" }, { btnBusiness14, "F4" }, { btnBusiness15, "F5" },
    { btnBusiness16, "F6" }, { btnBusiness17, "F7" }, { btnBusiness18, "F8" }, { btnBusiness19, "F9" }, { btnBusiness20, "F10" }, { btnBusiness21, "F11" },

    // Premium Economy
    { btnPremium1, "G1" }, { btnPremium2, "G2" }, { btnPremium3, "G3" }, { btnPremium4, "G4" }, { btnPremium5, "G5" },
    { btnPremium6, "H1" }, { btnPremium7, "H2" }, { btnPremium8, "H3" }, { btnPremium9, "H4" }, { btnPremium10, "H5" },
    { btnPremium11, "I1" }, { btnPremium12, "I2" }, { btnPremium13, "I3" }, { btnPremium14, "I4" }, { btnPremium15, "I5" },
    { btnPremium16, "I6" }, { btnPremium17, "I7" }, { btnPremium18, "I8" },

    // Economy
    { btnEconomy1, "J1" }, { btnEconomy2, "J2" }, { btnEconomy3, "J3" }, { btnEconomy4, "J4" }, { btnEconomy5, "J5" },
    { btnEconomy6, "K1" }, { btnEconomy7, "K2" }, { btnEconomy8, "K3" }, { btnEconomy9, "K4" }, { btnEconomy10, "K5" },
    { btnEconomy11, "L1" }, { btnEconomy12, "L2" }, { btnEconomy13, "L3" }, { btnEconomy14, "L4" }, { btnEconomy15, "L5" },
    { btnEconomy16, "L6" }, { btnEconomy17, "L7" }, { btnEconomy18, "L8" }
};

            foreach (var pair in seatMap)
            {
                pair.Key.Click += Seat_Click;
            }

            var selectedClassNormalized = selectedClass.Trim().ToLower();
            var allClasses = new Dictionary<string, List<Button>>
{
    { "first", GetSeatButtonsByPrefix("First Class") },
    { "business", GetSeatButtonsByPrefix("Business Class") },
    { "premium", GetSeatButtonsByPrefix("Premium Economy") },
    { "economy", GetSeatButtonsByPrefix("Economy") }
};

            foreach (var classEntry in allClasses)
            {
                bool isSelected = classEntry.Key == selectedClassNormalized;
                DisableSeatGroup(classEntry.Value, !isSelected);
            }

            // Highlight pre-selected seats
            foreach (var btn in this.Controls.OfType<Button>())
            {
                if (btn.Enabled && preSelectedSeatNames.Contains(btn.Text))
                {
                    if (!selectedSeats.Contains(btn))
                    {
                        selectedSeats.Add(btn);
                        btn.BackColor = Color.Violet;
                    }
                }
            }

            SelectedSeatNames = selectedSeats.Select(b => b.Text).ToList();
            RestorePreSelectedSeats();
        }

        private List<Button> GetSeatButtonsByPrefix(string className)
        {
            switch (className)
            {
                case "First Class":
                    return new List<Button>
                    {
                        btnFirst1, btnFirst2, btnFirst3, btnFirst4, btnFirst5, btnFirst6,
                        btnFirst7, btnFirst8, btnFirst9, btnFirst10, btnFirst11, btnFirst12,
                        btnFirst13, btnFirst14, btnFirst15, btnFirst16
                    };
                case "Business Class":
                    return new List<Button>
                    {
                        btnBusiness1, btnBusiness2, btnBusiness3, btnBusiness4, btnBusiness5,
                        btnBusiness6, btnBusiness7, btnBusiness8, btnBusiness9, btnBusiness10,
                        btnBusiness11, btnBusiness12, btnBusiness13, btnBusiness14, btnBusiness15,
                        btnBusiness16, btnBusiness17, btnBusiness18, btnBusiness19, btnBusiness20,
                        btnBusiness21
                    };
                case "Premium Economy":
                    return new List<Button>
                    {
                        btnPremium1, btnPremium2, btnPremium3, btnPremium4, btnPremium5,
                        btnPremium6, btnPremium7, btnPremium8, btnPremium9, btnPremium10,
                        btnPremium11, btnPremium12, btnPremium13, btnPremium14, btnPremium15,
                        btnPremium16, btnPremium17, btnPremium18
                    };
                case "Economy":
                    return new List<Button>
                    {
                        btnEconomy1, btnEconomy2, btnEconomy3, btnEconomy4, btnEconomy5,
                        btnEconomy6, btnEconomy7, btnEconomy8, btnEconomy9, btnEconomy10,
                        btnEconomy11, btnEconomy12, btnEconomy13, btnEconomy14, btnEconomy15,
                        btnEconomy16, btnEconomy17, btnEconomy18
                    };
                default:
                    return new List<Button>();
            }
        }

        private void DisableSeatGroup(List<Button> buttons, bool disable)
        {
            foreach (var btn in buttons)
            {
                if (disable)
                {
                    btn.Enabled = false;
                    btn.BackColor = Color.DarkGray;
                    btn.ForeColor = Color.DarkGray;
                }
                else
                {
                    // Enable the button and set default color
                    btn.Enabled = true;
                    btn.BackColor = SystemColors.Control;
                    btn.ForeColor = SystemColors.ControlText;
                }
            }
        }

        private void Seat_Click(object sender, EventArgs e)
        {

            Button clicked = sender as Button;

            if (clicked == null || !clicked.Enabled)
                return;

            if (selectedSeats.Contains(clicked))
            {
                selectedSeats.Remove(clicked);
                clicked.BackColor = DefaultBackColor;
            }
            else
            {
                if (selectedSeats.Count >= totalPassengerCount)
                {
                    Button toRemove = selectedSeats[0];
                    toRemove.BackColor = DefaultBackColor;
                    selectedSeats.RemoveAt(0);
                }

                selectedSeats.Add(clicked);
                clicked.BackColor = Color.Black;
                clicked.ForeColor = Color.White;
            }

            SelectedSeatNames = selectedSeats
     .Where(b => seatMap.ContainsKey(b))
     .Select(b => seatMap[b])
     .ToList();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SelectedSeatNames = selectedSeats.Select(b => b.Text).ToList();
            SelectedSeatNames = selectedSeats
         .Where(b => seatMap.ContainsKey(b))
         .Select(b => seatMap[b])
         .ToList();

            if (SelectedSeatNames.Count == 0)
            {
                MessageBox.Show("Please select at least one seat before submitting.", "No Seat Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close(); // Use Close instead of Hide for modal dialogs
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void CheckSeat_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(128, 169, 169, 169);
            panel1.Visible = true;

            RestorePreSelectedSeats();

        }

        public void SetPreSelectedSeats(List<string> seatNames)
        {
            preSelectedSeatNames = seatNames ?? new List<string>();

        }

        private void RestorePreSelectedSeats()
        {
            foreach (var btn in this.Controls.OfType<Button>())
            {
                if (btn.Enabled && preSelectedSeatNames.Contains(btn.Text))
                {
                    btn.BackColor = Color.Violet; // Same color as used in Initialize
                    if (!selectedSeats.Contains(btn))
                        selectedSeats.Add(btn);
                }
            }

            SelectedSeatNames = selectedSeats.Select(b => b.Text).ToList();
        }

        private void btnEconomy15_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }


}

    
