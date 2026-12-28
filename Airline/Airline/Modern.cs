namespace Airline
{
    /// <summary>
    /// Rebuilds each screen's layout. The original inputs and buttons are reused,
    /// so their event handlers and the screen logic keep working.
    /// </summary>
    internal static class Modern
    {
        public static void Apply(Form form)
        {
            // Look up the designer controls before the old layout is cleared.
            var found = new Dictionary<string, Control>();
            Index(form, found);

            form.SuspendLayout();
            Image? photo = form.BackgroundImage;
            form.BackgroundImage = null;
            form.Controls.Clear();
            form.AutoScaleMode = AutoScaleMode.None;
            form.MinimumSize = Size.Empty;
            form.MaximumSize = Size.Empty;
            form.BackColor = Theme.Back;
            form.Font = Theme.Font();

            var ui = new Builder(found);
            switch (form)
            {
                case chkPassword: Login(form, ui, photo); break;
                case Sign_Up: SignUp(form, ui, photo); break;
                case Home: AdminMenu(form, ui, photo); break;
                case User: UserMenu(form, ui, photo); break;
                case Aircraft: AircraftScreen(form, ui); break;
                case Sector: SectorScreen(form, ui); break;
                case ManagePromos_Form: Promos(form, ui); break;
                case dgvReservationMonitoring: Monitoring(form, ui); break;
                case Reserve: Booking(form, ui); break;
                case CheckSeat: Seats(form, ui); break;
                case Passenger: Passengers(form, ui); break;
                case TicketPrint: Ticket(form, ui); break;
                case About_Us: About(form, ui); break;
            }
            form.ResumeLayout();

            // Runs after the screen's own Load code, then makes it resizable.
            form.Load += (s, e) => Responsive.Attach(form);
        }

        private static void Index(Control parent, Dictionary<string, Control> found)
        {
            foreach (Control child in parent.Controls)
            {
                if (child.Name.Length > 0) found.TryAdd(child.Name, child);
                Index(child, found);
            }
        }

        internal class Builder(Dictionary<string, Control> found)
        {
            public T Get<T>(string name) where T : Control => (T)found[name];

            public T Put<T>(Control parent, T control, int x, int y, int w, int h) where T : Control
            {
                control.Dock = DockStyle.None;
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                control.Margin = Padding.Empty;
                if (control is Label or CheckBox or RadioButton) control.AutoSize = false;
                control.SetBounds(x, y, w, h);
                parent.Controls.Add(control);
                return control;
            }

            public Label Text(Control parent, string text, int x, int y, int w, int h,
                              float size = 10f, bool bold = false, Color? color = null,
                              ContentAlignment align = ContentAlignment.MiddleLeft) =>
                Put(parent, new Label
                {
                    Text = text, Font = Theme.Font(size, bold), ForeColor = color ?? Theme.Ink,
                    BackColor = Color.Transparent, TextAlign = align
                }, x, y, w, h);

            /// <summary>Small caption with an existing input under it.</summary>
            public T Field<T>(Control parent, string caption, string name, int x, int y, int w) where T : Control
            {
                Text(parent, caption, x, y, w, 20, 9f, true, Theme.Muted);
                var input = Get<T>(name);
                Theme.Style(input);
                return Put(parent, input, x, y + 22, w, 30);
            }

            public Button Button(Control parent, string name, string text, Theme.Kind kind, int x, int y, int w, int h = 40)
            {
                var button = Get<Button>(name);
                button.Text = text;
                Theme.Style(button, kind);
                return Put(parent, button, x, y, w, h);
            }

            public Theme.Card Card(Control parent, int x, int y, int w, int h) => Put(parent, new Theme.Card(), x, y, w, h);

            public DataGridView Grid(Control parent, string name, int x, int y, int w, int h, bool fill = true)
            {
                var grid = Get<DataGridView>(name);
                Theme.Style(grid, fill);
                return Put(parent, grid, x, y, w, h);
            }

            /// <summary>Dark title bar shown at the top of data screens.</summary>
            public void Header(Form form, string title, string subtitle, string? backButton = null)
            {
                var bar = Put(form, new Panel { BackColor = Theme.Navy }, 0, 0, form.ClientSize.Width, 76);
                Text(bar, title, 28, 8, 700, 38, 18f, true, Color.White);
                Text(bar, subtitle, 30, 46, 700, 22, 9.5f, false, Color.FromArgb(148, 163, 184));
                if (backButton != null)
                    Button(bar, backButton, "← Back", Theme.Kind.Primary, form.ClientSize.Width - 140, 20, 112, 36);
            }
        }

        private static void Setup(Form form, string title, int width, int height)
        {
            form.Text = "Grand Order Airline - " + title;
            form.ClientSize = new Size(width, height);
        }

        private static void Login(Form form, Builder ui, Image? photo)
        {
            Setup(form, "Log In", 1100, 660);
            var side = ui.Put(form, new Theme.Photo(photo, 60), 0, 0, 620, 660);
            ui.Text(side, "GRAND ORDER", 48, 470, 540, 52, 28f, true, Color.White);
            ui.Text(side, "A I R L I N E", 52, 522, 540, 30, 14f, false, Theme.Accent);
            ui.Text(side, "Book your next flight in a few clicks.", 50, 570, 540, 26, 11f, false, Color.White);

            var home = new LinkLabel
            {
                Name = "lnkHome", Text = "← Back to home", Font = Theme.Font(10f, true), LinkColor = Color.White,
                BackColor = Color.Transparent, LinkBehavior = LinkBehavior.HoverUnderline
            };
            home.LinkClicked += (s, e) => { new Landing().Show(); form.Hide(); };
            ui.Put(side, home, 32, 24, 200, 28);

            var card = ui.Card(form, 660, 90, 400, 480);
            ui.Text(card, "Welcome back", 40, 36, 320, 40, 20f, true);
            ui.Text(card, "Log in to continue", 42, 78, 320, 24, 10f, false, Theme.Muted);
            ui.Field<TextBox>(card, "Email", "txt_username", 40, 136, 320);
            ui.Field<TextBox>(card, "Password", "txt_password", 40, 214, 320);
            PasswordEye.Attach(ui.Get<TextBox>("txt_password"));
            var forgot = new LinkLabel
            {
                Name = "lnkForgot", Text = "Forgot password?", Font = Theme.Font(9.5f), LinkColor = Theme.Primary,
                LinkBehavior = LinkBehavior.HoverUnderline, TextAlign = ContentAlignment.MiddleRight
            };
            forgot.LinkClicked += (s, e) => ((chkPassword)form).ForgotPassword();
            ui.Put(card, forgot, 200, 276, 160, 26);
            ui.Button(card, "btnLogin", "Log In", Theme.Kind.Primary, 40, 326, 320, 44);
            ui.Button(card, "btnCreateNewAccount", "Create New Account", Theme.Kind.Dark, 40, 392, 320, 40);
            form.AcceptButton = ui.Get<Button>("btnLogin");
        }

        private static void SignUp(Form form, Builder ui, Image? photo)
        {
            Setup(form, "Create Account", 1100, 660);
            var side = ui.Put(form, new Theme.Photo(photo, 90), 0, 0, 440, 660);
            ui.Text(side, "Join Grand Order", 36, 530, 380, 44, 22f, true, Color.White);
            ui.Text(side, "Create an account to book and track flights.", 38, 578, 390, 26, 10.5f, false, Color.White);

            var card = ui.Card(form, 480, 60, 580, 530);
            ui.Text(card, "Create account", 40, 28, 500, 40, 20f, true);
            ui.Text(card, "All fields are required.", 42, 70, 500, 24, 10f, false, Theme.Muted);
            ui.Field<TextBox>(card, "Full name", "txtFullName", 40, 114, 320);
            ui.Field<ComboBox>(card, "Gender", "cmbGender", 380, 114, 160);
            ui.Field<TextBox>(card, "Gmail address (we will email you a code)", "txtEmail", 40, 182, 500);
            ui.Field<ComboBox>(card, "Code", "cmbContactCode", 40, 250, 100);
            ui.Field<TextBox>(card, "Contact number", "txtContactNo", 160, 250, 380);
            ui.Field<TextBox>(card, "Password", "txtPassword", 40, 318, 240);
            ui.Field<TextBox>(card, "Confirm password", "txtConfirmPassword", 300, 318, 240);
            PasswordEye.Attach(ui.Get<TextBox>("txtPassword"));
            PasswordEye.Attach(ui.Get<TextBox>("txtConfirmPassword"));
            ui.Button(card, "btnSubmit", "Create Account", Theme.Kind.Primary, 40, 400, 500, 44);
            ui.Button(card, "btnBack", "Back to Log In", Theme.Kind.Secondary, 40, 458, 500);
        }

        // ----- menus -----

        private static void Dashboard(Form form, Builder ui, Image? photo, string title, string subtitle,
                                      (string Caption, string Value)[] stats,
                                      (string Text, string Hint, Action Click)[] tiles, Action logout)
        {
            int heroHeight = stats.Length > 0 ? 220 : 330;
            var hero = ui.Put(form, new Theme.Photo(photo, 110), 0, 0, 1100, heroHeight);
            ui.Text(hero, "GRAND ORDER AIRLINE", 48, 24, 500, 28, 11f, true, Theme.Accent);
            ui.Text(hero, title, 44, heroHeight - 118, 900, 62, 28f, true, Color.White);
            ui.Text(hero, subtitle, 50, heroHeight - 52, 900, 30, 12f, false, Color.White);

            var exit = new Button { Text = "Log Out" };
            Theme.Style(exit, Theme.Kind.Danger);
            exit.Click += (s, e) => logout();
            ui.Put(hero, exit, 932, 22, 120, 38);

            const int gap = 20;
            int top = heroHeight + 24;
            if (stats.Length > 0)
            {
                int w = (1004 - gap * (stats.Length - 1)) / stats.Length;
                for (int i = 0; i < stats.Length; i++)
                {
                    var card = ui.Card(form, 48 + i * (w + gap), top, w, 90);
                    ui.Put(card, new Panel { BackColor = Theme.Primary }, 0, 0, 5, 90);
                    ui.Text(card, stats[i].Caption, 18, 12, w - 24, 20, 8f, true, Theme.Muted);
                    ui.Text(card, stats[i].Value, 16, 36, w - 24, 40, stats[i].Value.Length > 9 ? 12f : 20f, true);
                }
                top += 110;
            }
            else
            {
                top += 6;
            }

            int width = (1004 - gap * 2) / 3;
            for (int i = 0; i < tiles.Length; i++)
            {
                var (text, hint, click) = tiles[i];
                var card = ui.Card(form, 48 + i % 3 * (width + gap), top + i / 3 * 140, width, 120);
                ui.Text(card, text, 22, 16, width - 40, 34, 14f, true);
                ui.Text(card, hint, 24, 50, width - 40, 22, 9.5f, false, Theme.Muted);
                var open = new Button { Text = "Open  →" };
                Theme.Style(open, Theme.Kind.Primary, 9f);
                open.Click += (s, e) => click();
                ui.Put(card, open, 24, 80, 100, 28);
            }
        }

        // The hidden menu items still hold the screen's click handlers.
        private static Action Menu(MenuStrip strip, string text) => () => Find(strip.Items, text)!.PerformClick();

        private static ToolStripItem? Find(ToolStripItemCollection items, string text)
        {
            foreach (ToolStripItem item in items)
            {
                if (item.Text == text) return item;
                if (item is ToolStripDropDownItem parent && Find(parent.DropDownItems, text) is { } child) return child;
            }
            return null;
        }

        private static void AdminMenu(Form form, Builder ui, Image? photo)
        {
            Setup(form, "Admin", 1100, 660);
            var menu = ui.Get<MenuStrip>("menuStrip1");
            Dashboard(form, ui, photo, "Admin Dashboard", "Manage airlines, routes, promos and reservations.", Reports.Summary(),
            [
                ("Airlines", "Aircraft types and seat counts", Menu(menu, "Airline")),
                ("Sectors", "Routes, flight days and fares", Menu(menu, "Sector")),
                ("Promos", "Discounts offered to customers", Menu(menu, "ManagePromos Form")),
                ("Reservations", "Search and update bookings", Menu(menu, "ReservationMonitoring")),
                ("Archive", "Cancelled reservations", Menu(menu, "Archive")),
                ("Export Report", "Save all reservations to Excel (CSV)", Reports.Export),
            ], Menu(menu, "Logout"));
        }

        private static void UserMenu(Form form, Builder ui, Image? photo)
        {
            Setup(form, "Welcome", 1100, 660);
            var menu = ui.Get<MenuStrip>("menuStrip1");
            Dashboard(form, ui, photo, "Where to next?", "Welcome to Grand Order Airline.", [],
            [
                ("Book a Flight", "Choose a route, seats and fare", Menu(menu, "Reservation")),
                ("Departures", "Routes, days and prices", Menu(menu, "Departures")),
                ("My Bookings", "Tickets, status and cancellation", () => new MyBookings().Show()),
                ("My Profile", "Your details and password", () => new Profile().ShowDialog(form)),
                ("About Us", "Cabin classes and our team", Menu(menu, "About Us")),
            ], Menu(menu, "Logout"));
        }

        // ----- admin data screens -----

        private static void AircraftScreen(Form form, Builder ui)
        {
            Setup(form, "Airlines", 1100, 660);
            ui.Header(form, "Airlines", "Aircraft types and seats per class", "btnBack");

            var card = ui.Card(form, 24, 96, 400, 540);
            ui.Field<ComboBox>(card, "Airline name", "cmbAirlineName", 24, 20, 352);
            ui.Field<TextBox>(card, "Aircraft type ID", "txtAircraftID", 24, 88, 236);
            ui.Button(card, "btnSubmit", "Find", Theme.Kind.Dark, 276, 108, 100, 32);
            ui.Text(card, "Seats", 24, 160, 200, 26, 12f, true);
            ui.Field<TextBox>(card, "First class", "txtFirstClass", 24, 194, 168);
            ui.Field<TextBox>(card, "Business", "txtBusinessClass", 208, 194, 168);
            ui.Field<TextBox>(card, "Economy", "txtEconomyClass", 24, 262, 168);
            ui.Field<TextBox>(card, "Premium economy", "txtPremiumClass", 208, 262, 168);
            ui.Button(card, "btnSave", "Save", Theme.Kind.Primary, 24, 352, 168);
            ui.Button(card, "btnUpdate", "Update", Theme.Kind.Dark, 208, 352, 168);
            ui.Button(card, "btnNew", "New", Theme.Kind.Secondary, 24, 404, 168);
            ui.Button(card, "btnCancel", "Clear", Theme.Kind.Secondary, 208, 404, 168);
            ui.Button(card, "btnDelete", "Delete", Theme.Kind.Danger, 24, 472, 352);

            var table = ui.Card(form, 444, 96, 632, 540);
            ui.Grid(table, "dgvAirlines", 16, 16, 600, 456);
            ui.Button(table, "btnLoad", "Refresh", Theme.Kind.Secondary, 496, 484, 120, 36);
            string[] headers = ["Type", "Airline", "First", "Business", "Economy", "Premium"];
            var grid = ui.Get<DataGridView>("dgvAirlines");
            for (int i = 0; i < headers.Length; i++) grid.Columns[i].HeaderText = headers[i];
            grid.Columns[1].FillWeight = 220;
        }

        private static void SectorScreen(Form form, Builder ui)
        {
            Setup(form, "Sectors", 1200, 680);
            ui.Header(form, "Sectors", "Routes, operating days and fares", "btnBack");

            var card = ui.Card(form, 24, 96, 420, 560);
            ui.Field<TextBox>(card, "Sector ID", "txtSectorID", 24, 14, 264);
            ui.Button(card, "btnSubmit", "Find", Theme.Kind.Dark, 304, 34, 92, 32);
            ui.Field<ComboBox>(card, "Origin", "cmbOrigin", 24, 76, 180);
            ui.Field<ComboBox>(card, "Destination", "cmbDestination", 216, 76, 180);
            ui.Field<ComboBox>(card, "Add or remove a day", "cmbWeekdayDisplay", 24, 138, 372);
            var days = ui.Field<TextBox>(card, "Operating days", "txtOperatingDays", 24, 200, 372);
            days.Multiline = true;
            days.ReadOnly = true;
            days.Height = 52;
            ui.Text(card, "Fares", 24, 286, 200, 26, 12f, true);
            ui.Field<TextBox>(card, "First class", "txtFirstClassFare", 24, 316, 180);
            ui.Field<TextBox>(card, "Business", "txtBusinessClassFare", 216, 316, 180);
            ui.Field<TextBox>(card, "Economy", "txtEconomyClassFare", 24, 378, 180);
            ui.Field<TextBox>(card, "Premium economy", "txtPremiumClassFare", 216, 378, 180);
            ui.Button(card, "btnSave", "Save", Theme.Kind.Primary, 24, 452, 116);
            ui.Button(card, "btnUpdate", "Update", Theme.Kind.Dark, 152, 452, 116);
            ui.Button(card, "btnDelete", "Delete", Theme.Kind.Danger, 280, 452, 116);
            ui.Button(card, "btnNew", "New", Theme.Kind.Secondary, 24, 502, 180);
            ui.Button(card, "btnCancel", "Clear", Theme.Kind.Secondary, 216, 502, 180);

            var table = ui.Card(form, 464, 96, 712, 560);
            ui.Grid(table, "dgvSectors", 16, 16, 680, 476);
            ui.Button(table, "btnLoad", "Refresh", Theme.Kind.Secondary, 576, 504, 120, 36);
            var grid = ui.Get<DataGridView>("dgvSectors");
            string[] headers = ["ID", "From", "To", "Days", "First", "Business", "Economy", "Premium"];
            for (int i = 0; i < headers.Length; i++) grid.Columns[i].HeaderText = headers[i];
            grid.Columns[3].FillWeight = 220;
        }

        private static void Promos(Form form, Builder ui)
        {
            Setup(form, "Promos", 1000, 600);
            ui.Header(form, "Promos", "Discounts customers can apply when booking", "btnBack");

            var card = ui.Card(form, 24, 96, 360, 480);
            ui.Field<TextBox>(card, "Promo name", "txtPromoName", 24, 24, 312);
            ui.Field<TextBox>(card, "Discount (%)", "txtDiscount", 24, 92, 312);
            ui.Button(card, "btnAdd", "Add Promo", Theme.Kind.Primary, 24, 172, 312, 44);
            ui.Button(card, "btnClear", "Clear", Theme.Kind.Secondary, 24, 228, 312);
            ui.Button(card, "btnDelete", "Delete Selected", Theme.Kind.Danger, 24, 416, 312);

            var table = ui.Card(form, 404, 96, 572, 480);
            ui.Grid(table, "dgvPromos", 16, 16, 540, 448);
        }

        private static void Monitoring(Form form, Builder ui)
        {
            Setup(form, "Reservations", 1200, 680);
            ui.Header(form, "Reservation Monitoring", "Updates automatically every 10 seconds while no filter is applied", "btnBack");

            var card = ui.Card(form, 24, 96, 320, 560);
            ui.Field<TextBox>(card, "Search (PNR, name, contact)", "txtSearch", 20, 16, 280);
            ui.Field<ComboBox>(card, "Class", "cmbPreferredClass", 20, 80, 280);
            ui.Field<ComboBox>(card, "Trip type", "cmbTripType", 20, 144, 280);
            ui.Field<ComboBox>(card, "Origin", "cmbOrigin", 20, 208, 134);
            ui.Field<ComboBox>(card, "Destination", "cmbDestination", 166, 208, 134);
            ui.Field<DateTimePicker>(card, "Flight date (tick to use)", "dtFlightDate", 20, 272, 280);
            ui.Field<ComboBox>(card, "Booking status", "cmbFilterStatus", 20, 336, 280);
            ui.Button(card, "btnFilter", "Apply Filters", Theme.Kind.Primary, 20, 416, 280, 42);
            ui.Button(card, "btnReset", "Reset", Theme.Kind.Secondary, 20, 468, 134);
            ui.Button(card, "btnLoad", "Refresh", Theme.Kind.Secondary, 166, 468, 134);

            var table = ui.Card(form, 364, 96, 812, 560);
            ui.Grid(table, "dgvMonitoring", 16, 16, 780, 450, fill: false);
            ui.Field<ComboBox>(table, "Set status of the selected booking", "cmbStatusUpdate", 16, 482, 280)
              .DropDownStyle = ComboBoxStyle.DropDownList;
            ui.Button(table, "btnUpdate", "Update Status", Theme.Kind.Dark, 312, 500, 170, 36);
        }

        // ----- booking -----

        private static void Booking(Form form, Builder ui)
        {
            Setup(form, "Book a Flight", 1200, 690);
            ui.Header(form, "Book Your Flight", "Fill in the details, pick your seats, then confirm");

            var flight = ui.Card(form, 24, 96, 570, 500);
            ui.Text(flight, "Flight details", 24, 14, 300, 30, 13f, true);
            string[] names = ["btneconomy", "btnPremium", "btnBusiness", "btnFirst"];
            string[] texts = ["Economy", "Premium", "Business", "First"];
            for (int i = 0; i < 4; i++)
                ui.Button(flight, names[i], texts[i], Theme.Kind.Secondary, 24 + i * 132, 54, 126, 42);
            foreach (var (name, text, x) in new[] { ("rdoOneWay", "One way", 24), ("rdoRoundtrip", "Round trip", 160) })
            {
                var radio = ui.Get<RadioButton>(name);
                radio.Text = text;
                Theme.Style(radio, 10f);
                ui.Put(flight, radio, x, 112, 120, 28);
            }
            ui.Get<RadioButton>("rdoOneWay").Checked = true;
            ui.Field<ComboBox>(flight, "From", "cmbFrom", 24, 152, 255).DropDownStyle = ComboBoxStyle.DropDownList;
            ui.Field<ComboBox>(flight, "To", "cmbTo", 291, 152, 255).DropDownStyle = ComboBoxStyle.DropDownList;
            ui.Field<DateTimePicker>(flight, "Travel date", "dtTravelDate", 24, 218, 255);
            var back = ui.Get<Label>("lblReturnDate");
            back.Text = "Return date";
            back.Font = Theme.Font(9f, true);
            back.ForeColor = Theme.Muted;
            back.BackColor = Color.Transparent;
            ui.Put(flight, back, 291, 218, 255, 20);
            var returnDate = ui.Get<DateTimePicker>("dtReturnDate");
            Theme.Style(returnDate);
            ui.Put(flight, returnDate, 291, 240, 255, 30);
            ui.Field<ComboBox>(flight, "Promo", "cmbPromos", 24, 284, 522).DropDownStyle = ComboBoxStyle.DropDownList;
            ui.Field<TextBox>(flight, "Message (optional)", "txtMessage", 24, 350, 522);
            ui.Text(flight, "Total fare (PHP)", 24, 428, 200, 46, 11f, true, Theme.Muted);
            var fare = ui.Get<TextBox>("txtFare");
            Theme.Style(fare, 18f);
            fare.ReadOnly = true;
            fare.TextAlign = HorizontalAlignment.Right;
            fare.Font = Theme.Font(18f, true);
            fare.BackColor = Color.White;
            ui.Put(flight, fare, 291, 432, 255, 40);

            var person = ui.Card(form, 606, 96, 570, 500);
            ui.Text(person, "Passenger details", 24, 14, 300, 30, 13f, true);
            ui.Text(person, "PNR", 396, 18, 50, 24, 9f, true, Theme.Muted, ContentAlignment.MiddleRight);
            var pnr = ui.Get<Label>("lblPNR");
            pnr.Font = Theme.Font(13f, true);
            pnr.ForeColor = Theme.Primary;
            pnr.BackColor = Color.Transparent;
            ui.Put(person, pnr, 450, 14, 100, 30);
            ui.Field<TextBox>(person, "First name", "txtFirstName", 24, 62, 255);
            ui.Field<TextBox>(person, "Last name", "txtLastName", 291, 62, 255);
            ui.Field<ComboBox>(person, "Gender", "cmbGender", 24, 128, 255).DropDownStyle = ComboBoxStyle.DropDownList;
            ui.Field<ComboBox>(person, "Meal preference", "cbMeal", 291, 128, 255);
            ui.Text(person, "1. Set how many are flying", 24, 226, 400, 24, 10f, true);
            ui.Button(person, "btnPassenger", "Passengers", Theme.Kind.Dark, 24, 256, 522, 44);
            ui.Text(person, "2. Pick one seat for each passenger", 24, 322, 400, 24, 10f, true);
            ui.Button(person, "btnSeatAvailability", "Check Seat Availability", Theme.Kind.Dark, 24, 352, 522, 44);
            ui.Text(person, "3. Review the fare, then confirm below.", 24, 420, 500, 24, 10f, false, Theme.Muted);

            ui.Button(form, "btnExit", "← Exit", Theme.Kind.Secondary, 24, 618, 160, 46);
            ui.Button(form, "btnNew", "New Booking", Theme.Kind.Secondary, 196, 618, 180, 46);
            ui.Button(form, "btnOk", "Confirm Booking", Theme.Kind.Primary, 896, 618, 280, 46);
        }

        private static void Seats(Form form, Builder ui)
        {
            Setup(form, "Choose Seats", 900, 690);
            ui.Header(form, "Choose Your Seats", "Only the seats of your class can be picked");

            var map = ui.Card(form, 24, 96, 620, 574);
            string[] prefixes = ["btnFirst", "btnBusiness", "btnPremium", "btnEconomy"];
            string[] titles = ["FIRST CLASS", "BUSINESS", "PREMIUM ECONOMY", "ECONOMY"];
            int[] counts = [16, 21, 18, 18];
            int y = 8;
            for (int c = 0; c < 4; c++)
            {
                ui.Text(map, titles[c], 20, y, 580, 20, 8.5f, true, Theme.Muted, ContentAlignment.MiddleCenter);
                y += 22;
                for (int i = 0; i < counts[c]; i++)
                {
                    // eight seats per row with an aisle in the middle
                    int column = i % 8;
                    var seat = ui.Get<Button>(prefixes[c] + (i + 1));
                    seat.FlatStyle = FlatStyle.Flat;
                    seat.FlatAppearance.BorderSize = 0;
                    seat.Font = Theme.Font(8.5f, true);
                    seat.Cursor = Cursors.Hand;
                    ui.Put(map, seat, 92 + column * 54 + (column >= 4 ? 20 : 0), y + i / 8 * 33, 46, 29);
                    Theme.Round(seat, 6);
                    seat.SizeChanged += (s, e) => Theme.Round(seat, 6);
                }
                y += (counts[c] + 7) / 8 * 33 + 6;
            }

            var side = ui.Card(form, 660, 96, 216, 574);
            ui.Text(side, "Legend", 20, 14, 170, 28, 12f, true);
            var legend = new[] { (Theme.Soft, "Available"), (Theme.Primary, "Selected"), (Theme.Danger, "Booked"), (Color.FromArgb(203, 213, 225), "Other class") };
            for (int i = 0; i < legend.Length; i++)
            {
                ui.Put(side, new Panel { BackColor = legend[i].Item1 }, 22, 56 + i * 34, 22, 22);
                ui.Text(side, legend[i].Item2, 54, 54 + i * 34, 140, 26);
            }
            ui.Button(side, "btnSubmit", "Confirm Seats", Theme.Kind.Primary, 16, 464, 184, 46);
            ui.Button(side, "btnBack", "Back", Theme.Kind.Secondary, 16, 518, 184);
        }

        private static void Passengers(Form form, Builder ui)
        {
            Setup(form, "Passengers", 440, 460);
            var card = ui.Card(form, 20, 20, 400, 420);
            ui.Text(card, "Who is flying?", 30, 20, 340, 40, 18f, true);
            var rows = new[] { ("numericAdults", "Adults", "18 years and older"), ("numericChildren", "Minors", "Under 18"), ("numericInfants", "Infants", "Under 1 year") };
            for (int i = 0; i < rows.Length; i++)
            {
                var (name, title, hint) = rows[i];
                ui.Text(card, title, 30, 80 + i * 72, 200, 26, 12f, true);
                ui.Text(card, hint, 30, 108 + i * 72, 200, 20, 9f, false, Theme.Muted);
                var number = ui.Get<NumericUpDown>(name);
                Theme.Style(number, 14f);
                number.TextAlign = HorizontalAlignment.Center;
                ui.Put(card, number, 260, 90 + i * 72, 110, 34);
            }
            ui.Button(card, "btnDone", "Done", Theme.Kind.Primary, 30, 310, 340, 44);
            ui.Button(card, "btnCancel", "Cancel", Theme.Kind.Secondary, 30, 364, 340, 36);
        }

        private static void Ticket(Form form, Builder ui)
        {
            Setup(form, "Ticket", 760, 660);
            form.BackColor = Theme.Soft;

            // panel1 is what gets printed
            var sheet = ui.Get<Panel>("panel1");
            sheet.Controls.Clear();
            sheet.BackgroundImage = null;
            sheet.BackColor = Color.White;
            ui.Put(form, sheet, 80, 16, 600, 572);

            Stub(ui, sheet, "", 0, "PASSENGER COPY");
            ui.Text(sheet, new string('-', 90), 0, 274, 600, 24, 10f, false, Theme.Muted, ContentAlignment.MiddleCenter);
            Stub(ui, sheet, "2", 298, "AIRLINE COPY");

            ui.Button(form, "btnPrint", "Print Ticket", Theme.Kind.Primary, 380, 602, 300, 44);
            ui.Button(form, "btnClose", "Close", Theme.Kind.Secondary, 80, 602, 160, 44);
        }

        private static void Stub(Builder ui, Control sheet, string suffix, int top, string copy)
        {
            var bar = ui.Put(sheet, new Panel { BackColor = Theme.Navy }, 0, top, 600, 58);
            ui.Text(bar, "GRAND ORDER AIRLINES", 20, 6, 360, 26, 13f, true, Color.White);
            ui.Text(bar, copy, 20, 32, 300, 20, 8.5f, true, Theme.Accent);
            ui.Text(bar, "PNR", 390, 16, 60, 26, 9f, true, Color.White, ContentAlignment.MiddleRight);
            Value(ui, bar, "lblPNR" + suffix, 456, 14, 130, 30, 15f, Color.White);

            var fields = new (string Caption, string Label, int X, int Y, int W)[]
            {
                ("PASSENGER NAME", "lblPassengerName", 20, 68, 260), ("CLASS", "lblClass", 300, 68, 130), ("TRIP", "lblTripType", 450, 68, 130),
                ("FROM", "lblOrigin", 20, 118, 260), ("TO", "lblDestination", 300, 118, 260),
                ("TRAVEL DATE", "lblTravelDate", 20, 168, 130), ("RETURN DATE", "lblReturnDate", 160, 168, 130),
                ("PASSENGERS", "lblPassenger", 300, 168, 100), ("SEATS", "lblSeats", 420, 168, 170),
                ("TOTAL FARE (PHP)", "lblTotalFare", 20, 218, 260),
            };
            foreach (var f in fields)
            {
                ui.Text(sheet, f.Caption, f.X, top + f.Y, f.W, 18, 8f, true, Theme.Muted);
                Value(ui, sheet, f.Label + suffix, f.X, top + f.Y + 18, f.W, 26, 11.5f, Theme.Ink);
            }
            ui.Text(sheet, "Have a happy journey!", 300, top + 236, 280, 26, 10f, true, Theme.Primary, ContentAlignment.MiddleRight);
        }

        private static void Value(Builder ui, Control parent, string name, int x, int y, int w, int h, float size, Color color)
        {
            var label = ui.Get<Label>(name);
            label.Font = Theme.Font(size, true);
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.TextAlign = ContentAlignment.MiddleLeft;
            ui.Put(parent, label, x, y, w, h);
        }

        // ----- about -----

        private static void About(Form form, Builder ui)
        {
            Setup(form, "About Us", 1000, 640);
            string team = ui.Get<Label>("label1").Text;
            string version = ui.Get<Label>("label2").Text;
            ui.Header(form, "About Us", "Our cabin classes and the team behind Grand Order");

            string[] classes = ["First Class", "Business Class", "Economy", "Premium Economy"];
            for (int i = 0; i < 4; i++)
            {
                var card = ui.Card(form, 24 + i * 242, 96, 226, 250);
                var picture = ui.Get<PictureBox>("pictureBox" + (i + 1));
                picture.BackgroundImageLayout = ImageLayout.Stretch;
                ui.Put(card, picture, 10, 10, 206, 192);
                ui.Text(card, classes[i], 10, 208, 206, 32, 11.5f, true, null, ContentAlignment.MiddleCenter);
            }
            var members = ui.Card(form, 24, 366, 330, 254);
            ui.Text(members, "Developed by", 24, 16, 280, 30, 13f, true);
            ui.Text(members, team, 24, 54, 290, 184, 11f, false, null, ContentAlignment.TopLeft);
            var about = ui.Card(form, 370, 366, 606, 254);
            ui.Text(about, "Version", 24, 12, 400, 28, 13f, true);
            ui.Text(about, version, 24, 42, 566, 206, 9f, false, Theme.Muted, ContentAlignment.TopLeft);
        }
    }
}
