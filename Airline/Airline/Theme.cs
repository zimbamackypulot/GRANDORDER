using System.Drawing.Drawing2D;

namespace Airline
{
    /// <summary>Colors, fonts and styled building blocks shared by every screen.</summary>
    internal static class Theme
    {
        public static readonly Color Navy = Color.FromArgb(15, 23, 42);
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Back = Color.FromArgb(241, 245, 249);
        public static readonly Color Soft = Color.FromArgb(226, 232, 240);
        public static readonly Color Ink = Color.FromArgb(30, 41, 59);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Accent = Color.FromArgb(245, 158, 11);

        public static Font Font(float size = 10f, bool bold = false) =>
            new("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);

        public enum Kind { Primary, Secondary, Danger, Dark }

        public static Button Style(Button button, Kind kind, float size = 10f)
        {
            (Color back, Color fore) = kind switch
            {
                Kind.Primary => (Primary, Color.White),
                Kind.Danger => (Danger, Color.White),
                Kind.Dark => (Navy, Color.White),
                _ => (Soft, Ink)
            };
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;
            button.BackgroundImage = null;
            button.BackColor = back;
            button.ForeColor = fore;
            button.Font = Font(size, true);
            button.Cursor = Cursors.Hand;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.SizeChanged += (s, e) => Round(button, 8);
            Round(button, 8);
            return button;
        }

        /// <summary>Highlights the chosen option in a group of buttons.</summary>
        public static void Choose(Button button, bool chosen)
        {
            button.BackColor = chosen ? Primary : Soft;
            button.ForeColor = chosen ? Color.White : Ink;
        }

        public static void Style(Control input, float size = 11f)
        {
            input.Font = Font(size);
            input.ForeColor = Ink;
            switch (input)
            {
                case TextBox box:
                    box.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ComboBox combo:
                    combo.FlatStyle = FlatStyle.Standard;
                    combo.BackColor = Color.White;
                    break;
                case NumericUpDown number:
                    number.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case CheckBox or RadioButton:
                    input.BackColor = Color.Transparent;
                    input.AutoSize = false;
                    break;
            }
        }

        public static void Style(DataGridView grid, bool fill = true)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Soft;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Navy, ForeColor = Color.White, SelectionBackColor = Navy,
                Font = Font(9.5f, true), WrapMode = DataGridViewTriState.False
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White, ForeColor = Ink, Font = Font(9.5f),
                SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Ink
            };
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 30;
            foreach (DataGridViewRow row in grid.Rows) row.Height = 30;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = fill ? DataGridViewAutoSizeColumnsMode.Fill : DataGridViewAutoSizeColumnsMode.AllCells;
        }

        public static void Round(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0) return;
            using var path = Path(new Rectangle(0, 0, control.Width, control.Height), radius);
            control.Region = new Region(path);
        }

        public static GraphicsPath Path(Rectangle r, int radius)
        {
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>White rounded box that groups related controls.</summary>
        internal class Card : Panel
        {
            public Card()
            {
                BackColor = Color.White;
                DoubleBuffered = true;
            }

            protected override void OnSizeChanged(EventArgs e)
            {
                base.OnSizeChanged(e);
                Round(this, 14);
            }
        }

        /// <summary>A photo that fills its area without stretching, optionally darkened.</summary>
        internal class Photo : Panel
        {
            private readonly Image? image;
            private readonly int shade;

            public Photo(Image? image, int shade = 0)
            {
                this.image = image;
                this.shade = shade;
                BackColor = Navy;
                DoubleBuffered = true;
                ResizeRedraw = true;
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                base.OnPaintBackground(e);
                if (image == null || Width <= 0 || Height <= 0) return;

                float scale = Math.Max((float)Width / image.Width, (float)Height / image.Height);
                var source = new RectangleF((image.Width - Width / scale) / 2, (image.Height - Height / scale) / 2,
                                            Width / scale, Height / scale);
                e.Graphics.InterpolationMode = InterpolationMode.Bilinear;
                e.Graphics.DrawImage(image, ClientRectangle, source, GraphicsUnit.Pixel);
                if (shade > 0)
                {
                    using var brush = new SolidBrush(Color.FromArgb(shade, Navy));
                    e.Graphics.FillRectangle(brush, ClientRectangle);
                }
            }
        }
    }
}
