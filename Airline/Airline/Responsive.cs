namespace Airline
{
    /// <summary>
    /// Scales a screen's controls and fonts with the window, so the whole design
    /// stays visible on any monitor and grows when the window is maximized.
    /// </summary>
    internal static class Responsive
    {
        private static bool maximized; // keep the choice when moving between screens

        public static void Attach(Form form)
        {
            var controls = new List<(Control Control, Rectangle Bounds, Font Font)>();
            Collect(form, controls);

            // Dialogs that lay themselves out with Dock need no scaling.
            if (controls.All(c => c.Control.Dock != DockStyle.None)) return;

            // Some controls sit outside the designed window, so include them.
            Size design = form.ClientSize;
            foreach (var item in controls.Where(c => c.Control.Parent == form && c.Control.Dock == DockStyle.None))
            {
                design.Width = Math.Max(design.Width, item.Bounds.Right);
                design.Height = Math.Max(design.Height, item.Bounds.Bottom);
            }

            form.AutoScroll = false;
            form.MinimumSize = Size.Empty;
            form.MaximumSize = Size.Empty;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;

            // Less flicker while the background and controls are redrawn.
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(form, true);

            void Apply()
            {
                if (form.WindowState == FormWindowState.Minimized) return;

                float x = (float)form.ClientSize.Width / design.Width;
                float y = (float)form.ClientSize.Height / design.Height;
                float text = Math.Min(x, y);

                form.SuspendLayout();
                foreach (var (control, bounds, font) in controls)
                {
                    float size = Math.Max(6f, font.Size * text);
                    if (Math.Abs(control.Font.Size - size) > 0.1f)
                        control.Font = new Font(font.FontFamily, size, font.Style, font.Unit);

                    if (control.Dock == DockStyle.None)
                        control.SetBounds((int)(bounds.X * x), (int)(bounds.Y * y),
                                          (int)(bounds.Width * x), (int)(bounds.Height * y));
                }
                form.ResumeLayout();
                form.Invalidate(true);
            }

            // Open as large as the design, but never larger than the monitor.
            Rectangle area = Screen.FromControl(form).WorkingArea;
            Size frame = form.Size - form.ClientSize;
            float fit = Math.Min(1f, Math.Min((float)(area.Width - frame.Width) / design.Width,
                                              (float)(area.Height - frame.Height) / design.Height));
            form.ClientSize = new Size((int)(design.Width * fit), (int)(design.Height * fit));
            form.Location = new Point(area.X + (area.Width - form.Width) / 2, area.Y + (area.Height - form.Height) / 2);
            form.MinimumSize = new Size(form.Width / 2, form.Height / 2);
            Apply();

            form.SizeChanged += (s, e) =>
            {
                if (form.WindowState != FormWindowState.Minimized)
                    maximized = form.WindowState == FormWindowState.Maximized;
                Apply();
            };
            if (maximized) form.WindowState = FormWindowState.Maximized;
        }

        private static void Collect(Control parent, List<(Control, Rectangle, Font)> list)
        {
            foreach (Control control in parent.Controls)
            {
                list.Add((control, control.Bounds, control.Font));

                // Built-in parts of grids, up/down boxes and menus manage themselves.
                if (control is Panel or GroupBox)
                    Collect(control, list);
            }
        }
    }
}
