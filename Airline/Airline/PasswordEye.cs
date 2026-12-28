using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Airline
{
    /// <summary>Eye icon inside a password box; click it to show or hide the password.</summary>
    internal class PasswordEye : Control
    {
        private const int EM_SETMARGINS = 0xD3, RIGHT_MARGIN = 2;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

        private readonly TextBox box;

        private PasswordEye(TextBox box)
        {
            this.box = box;
            Name = "eye";
            AccessibleName = "Show or hide password";
            AccessibleRole = AccessibleRole.PushButton;
            Dock = DockStyle.Right;
            Cursor = Cursors.Hand;
            TabStop = false;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public static void Attach(TextBox box)
        {
            box.Multiline = false;
            box.UseSystemPasswordChar = true;
            var eye = new PasswordEye(box);
            box.Controls.Add(eye);

            // Keep the typed text from running under the icon, also after the screen is resized.
            void Fit()
            {
                eye.Width = box.ClientSize.Height + 8;
                if (box.IsHandleCreated)
                    SendMessage(box.Handle, EM_SETMARGINS, RIGHT_MARGIN, eye.Width << 16);
            }
            box.HandleCreated += (s, e) => Fit();
            box.FontChanged += (s, e) => Fit();
            box.SizeChanged += (s, e) => Fit();
            Fit();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            box.UseSystemPasswordChar = !box.UseSystemPasswordChar;
            box.Focus();
            box.SelectionStart = box.TextLength;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(box.BackColor);
            // The icon covers the right end of the box, so redraw the box's border there.
            using (var border = new Pen(SystemColors.WindowFrame))
            {
                g.DrawLine(border, 0, 0, Width - 1, 0);
                g.DrawLine(border, Width - 1, 0, Width - 1, Height - 1);
                g.DrawLine(border, 0, Height - 1, Width - 1, Height - 1);
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float w = Math.Min(Width - 8, Height * 1.1f), h = w * 0.62f;
            float left = (Width - w) / 2, middle = Height / 2f;
            using var pen = new Pen(Theme.Muted, 1.6f);
            using var brush = new SolidBrush(Theme.Muted);

            using (var outline = new GraphicsPath())
            {
                outline.AddBezier(left, middle, left + w * 0.3f, middle - h * 0.65f, left + w * 0.7f, middle - h * 0.65f, left + w, middle);
                outline.AddBezier(left + w, middle, left + w * 0.7f, middle + h * 0.65f, left + w * 0.3f, middle + h * 0.65f, left, middle);
                g.DrawPath(pen, outline);
            }
            float pupil = h * 0.42f;
            g.FillEllipse(brush, left + w / 2 - pupil / 2, middle - pupil / 2, pupil, pupil);

            // A slash means the password is currently visible and a click will hide it.
            if (!box.UseSystemPasswordChar)
                g.DrawLine(pen, left + w * 0.15f, middle + h * 0.55f, left + w * 0.85f, middle - h * 0.55f);
        }
    }
}
