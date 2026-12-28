using MySql.Data.MySqlClient;

namespace Airline
{
    /// <summary>First screen: public flight search, destinations and promos.</summary>
    internal class Landing : Form
    {
        private readonly Modern.Builder ui = new(new Dictionary<string, Control>());
        private readonly ComboBox from = new() { Name = "cmbSearchFrom", DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox to = new() { Name = "cmbSearchTo", DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label result;

        public Landing()
        {
            Name = "Landing";
            Text = "Grand Order Airline";
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1200, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Back;
            Font = Theme.Font();

            // navigation bar
            var nav = ui.Put(this, new Panel { BackColor = Theme.Navy }, 0, 0, 1200, 64);
            ui.Text(nav, "✈  GRAND ORDER", 32, 14, 320, 36, 15f, true, Color.White);
            NavButton(nav, "btnAbout", "About Us", Theme.Kind.Dark, 800, () => new About_Us().Show());
            NavButton(nav, "btnLogIn", "Log In", Theme.Kind.Secondary, 930, () => Go(new chkPassword()));
            NavButton(nav, "btnSignUp", "Sign Up", Theme.Kind.Primary, 1060, () => Go(new Sign_Up()));

            // hero
            var hero = ui.Put(this, new Theme.Photo(Properties.Resources.Firefly_20250328120316, 100), 0, 64, 1200, 280);
            ui.Text(hero, "Fly the Philippines", 48, 34, 640, 64, 34f, true, Color.White);
            ui.Text(hero, "with Grand Order Airline", 50, 100, 640, 40, 18f, false, Theme.Accent);
            ui.Text(hero, "Search a route, pick your seat and print your ticket.", 52, 148, 620, 30, 12f, false, Color.White);
            var book = new Button { Name = "btnBookNow", Text = "Book a Flight  →" };
            Theme.Style(book, Theme.Kind.Primary, 11f);
            book.Click += (s, e) => Go(new chkPassword());
            ui.Put(hero, book, 52, 200, 200, 46);

            // flight search
            var search = ui.Card(hero, 740, 24, 420, 232);
            ui.Text(search, "Find a flight", 24, 12, 300, 32, 14f, true);
            ui.Text(search, "From", 24, 48, 180, 20, 9f, true, Theme.Muted);
            ui.Text(search, "To", 216, 48, 180, 20, 9f, true, Theme.Muted);
            Theme.Style(from);
            Theme.Style(to);
            ui.Put(search, from, 24, 70, 180, 30);
            ui.Put(search, to, 216, 70, 180, 30);
            result = ui.Text(search, "Choose where you are going to see days and fares.", 24, 112, 372, 104,
                             9.5f, false, Theme.Muted, ContentAlignment.TopLeft);
            result.Name = "lblResult";

            // destinations
            ui.Text(this, "Places to discover", 40, 360, 500, 34, 15f, true);
            var spots = new (string File, string Title, string Hint)[]
            {
                ("terraces", "Rice Terraces", "Mountain views of the north"),
                ("baguio", "Baguio", "Cool weather and Burnham Park"),
                ("vigan", "Vigan", "Old streets of Ilocos Sur"),
                ("laguna", "Laguna", "Riverside camping and nature"),
            };
            for (int i = 0; i < spots.Length; i++)
            {
                var card = ui.Card(this, 40 + i * 284, 402, 268, 210);
                ui.Put(card, new Theme.Photo(Spot(spots[i].File)), 0, 0, 268, 148);
                ui.Text(card, spots[i].Title, 14, 154, 240, 28, 12f, true);
                ui.Text(card, spots[i].Hint, 15, 182, 240, 20, 9f, false, Theme.Muted);
            }

            var promo = ui.Put(this, new Panel { BackColor = Theme.Navy }, 0, 632, 1200, 68);
            ui.Text(promo, "PROMOS", 40, 20, 100, 30, 11f, true, Theme.Accent);
            var promoText = ui.Text(promo, "", 148, 20, 1000, 30, 11f, false, Color.White);

            from.SelectedIndexChanged += (s, e) => LoadDestinations();
            to.SelectedIndexChanged += (s, e) => ShowFlight();
            Load += (s, e) =>
            {
                Responsive.Attach(this);
                LoadData(promoText);
            };
        }

        private void NavButton(Control nav, string name, string text, Theme.Kind kind, int x, Action click)
        {
            var button = new Button { Name = name, Text = text };
            Theme.Style(button, kind);
            button.Click += (s, e) => click();
            ui.Put(nav, button, x, 13, 116, 38);
        }

        private void Go(Form next)
        {
            next.Show();
            Hide();
        }

        private static Image Spot(string name)
        {
            using var stream = typeof(Landing).Assembly.GetManifestResourceStream($"Airline.{name}.jpg")!;
            using var loaded = Image.FromStream(stream);
            return new Bitmap(loaded);
        }

        private static List<string[]> Query(string sql, params MySqlParameter[] parameters)
        {
            using var conn = new MySqlConnection(Db.ConnectionString);
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            using var reader = cmd.ExecuteReader();
            var rows = new List<string[]>();
            while (reader.Read())
                rows.Add(Enumerable.Range(0, reader.FieldCount).Select(i => reader.GetValue(i).ToString()!).ToArray());
            return rows;
        }

        private void LoadData(Label promoText)
        {
            try
            {
                from.Items.AddRange(Query("SELECT DISTINCT Source FROM sector ORDER BY Source").Select(r => (object)r[0]).ToArray());
                var promos = Query("SELECT promo_name, discount FROM promos ORDER BY discount DESC LIMIT 4");
                promoText.Text = promos.Count == 0
                    ? "No promos right now. Check back soon."
                    : string.Join("      •      ", promos.Select(p => $"{p[0]}: {p[1]}% off"));
            }
            catch (Exception ex)
            {
                result.Text = "Flights cannot be loaded: " + ex.Message;
            }
        }

        private void LoadDestinations()
        {
            to.Items.Clear();
            result.Text = "Now choose a destination.";
            try
            {
                to.Items.AddRange(Query("SELECT DISTINCT Destination FROM sector WHERE Source = @from ORDER BY Destination",
                    new MySqlParameter("@from", from.Text)).Select(r => (object)r[0]).ToArray());
            }
            catch (Exception ex)
            {
                result.Text = "Flights cannot be loaded: " + ex.Message;
            }
        }

        private void ShowFlight()
        {
            if (to.SelectedIndex < 0) return;
            try
            {
                var rows = Query("SELECT Weekday, EconomyClassFare, PremiumClassFare, BusinessClassFare, FirstClassFare " +
                                 "FROM sector WHERE Source = @from AND Destination = @to LIMIT 1",
                    new MySqlParameter("@from", from.Text), new MySqlParameter("@to", to.Text));
                if (rows.Count == 0) return;
                var r = rows[0];
                result.ForeColor = Theme.Ink;
                result.Text = $"Flies: {r[0]}\r\n\r\nEconomy  PHP {r[1]}     Premium  PHP {r[2]}\r\nBusiness  PHP {r[3]}     First  PHP {r[4]}";
            }
            catch (Exception ex)
            {
                result.Text = "Flights cannot be loaded: " + ex.Message;
            }
        }
    }
}
