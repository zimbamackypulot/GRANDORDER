namespace Airline
{
    /// <summary>Base for the small pop-up windows (verify code, forgot password).</summary>
    internal class SmallDialog : Form
    {
        protected SmallDialog(string title, int height)
        {
            Text = "Grand Order Airline - " + title;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(420, height);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            BackColor = Color.White;
            Font = Theme.Font();
        }

        protected Label AddLabel(string text, int y, int height, float size = 10f, bool bold = false, Color? color = null)
        {
            var label = new Label { Text = text, Font = Theme.Font(size, bold), ForeColor = color ?? Theme.Ink };
            label.SetBounds(32, y, 356, height);
            Controls.Add(label);
            return label;
        }

        protected TextBox AddBox(string name, string caption, int y, bool secret = false)
        {
            AddLabel(caption, y, 20, 9f, true, Theme.Muted);
            var box = new TextBox { Name = name };
            Theme.Style(box);
            if (secret) PasswordEye.Attach(box);
            box.SetBounds(32, y + 22, 356, 30);
            Controls.Add(box);
            return box;
        }

        protected Button AddButton(string name, string text, Theme.Kind kind, int y)
        {
            var button = new Button { Name = name, Text = text };
            button.SetBounds(32, y, 356, 40);
            Theme.Style(button, kind);
            Controls.Add(button);
            return button;
        }

        // Disables the button while an email is on its way and reports any problem.
        protected static async Task<bool> TrySend(Button button, Func<Task> send)
        {
            string text = button.Text;
            button.Enabled = false;
            button.Text = "Sending...";
            try
            {
                await send();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not send the code.\n\n" + ex.Message, "Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            finally
            {
                button.Text = text;
                button.Enabled = true;
            }
        }
    }

    /// <summary>Asks for the code that was emailed during sign-up.</summary>
    internal class VerifyCodeDialog : SmallDialog
    {
        public VerifyCodeDialog(string email, EmailCode code) : base("Verify Email", 320)
        {
            AddLabel("Check your email", 20, 34, 16f, true);
            AddLabel("We sent a 6-digit code to " + email, 58, 44, 10f, false, Theme.Muted);
            var box = AddBox("txtCode", "Verification code", 108);
            box.MaxLength = 6;
            var verify = AddButton("btnVerify", "Verify", Theme.Kind.Primary, 186);
            var resend = AddButton("btnResend", "Send a new code", Theme.Kind.Secondary, 236);
            AcceptButton = verify;

            verify.Click += (s, e) =>
            {
                string? problem = code.Check(box.Text);
                if (problem != null) { MessageBox.Show(problem); box.Clear(); box.Focus(); return; }
                DialogResult = DialogResult.OK;
            };
            resend.Click += async (s, e) =>
            {
                if (await TrySend(resend, code.Send)) MessageBox.Show("A new code was sent.");
            };
        }
    }

    internal class ForgotPasswordDialog : SmallDialog
    {
        private EmailCode? code;
        private Accounts.Account? account;

        public ForgotPasswordDialog(string email) : base("Forgot Password", 530)
        {
            AddLabel("Reset your password", 18, 34, 16f, true);
            AddLabel("1. Enter your account email and get a code.", 56, 24, 10f, false, Theme.Muted);
            var mail = AddBox("txtEmail", "Email", 86);
            mail.Text = email;
            var send = AddButton("btnSend", "Send Code", Theme.Kind.Dark, 150);

            AddLabel("2. Enter the code and your new password.", 208, 24, 10f, false, Theme.Muted);
            var codeBox = AddBox("txtCode", "Code", 238);
            codeBox.MaxLength = 6;
            var password = AddBox("txtPassword", "New password (6 characters or more)", 300, secret: true);
            var confirm = AddBox("txtConfirm", "Confirm new password", 362, secret: true);
            var save = AddButton("btnReset", "Change Password", Theme.Kind.Primary, 436);

            send.Click += async (s, e) =>
            {
                string address = mail.Text.Trim();
                if (!Accounts.IsEmail(address)) { MessageBox.Show("Enter a valid email address."); return; }
                try
                {
                    var found = Accounts.Find(address);
                    if (found == null) { MessageBox.Show("No account uses that email."); return; }

                    // Keep the same code object for the same email so the resend wait still applies.
                    if (account?.Email != found.Email) code = new EmailCode(found.Email, "password reset");
                    account = found;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                    return;
                }
                if (await TrySend(send, code!.Send)) MessageBox.Show("Code sent. Check your email.");
            };

            save.Click += (s, e) =>
            {
                if (account == null || code == null) { MessageBox.Show("Get a code first."); return; }
                if (password.Text.Length < 6) { MessageBox.Show("The password needs at least 6 characters."); return; }
                if (password.Text != confirm.Text) { MessageBox.Show("Passwords do not match."); return; }

                string? problem = code.Check(codeBox.Text);
                if (problem != null) { MessageBox.Show(problem); codeBox.Clear(); codeBox.Focus(); return; }

                try
                {
                    Accounts.SetPassword(account.Id, password.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                    return;
                }
                MessageBox.Show("Password changed. You can log in now.");
                Close();
            };
        }
    }
}
