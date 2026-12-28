namespace Airline
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            while (true)
            {
                try
                {
                    Db.EnsureSchema();
                    break;
                }
                catch (Exception ex)
                {
                    var answer = MessageBox.Show(
                        "Cannot connect to the database.\n\nStart MySQL (XAMPP Control Panel > MySQL > Start), then click Retry.\n\n" + ex.Message,
                        "Database", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                    if (answer == DialogResult.Cancel) return;
                }
            }

            Mailer.EnsureSettingsFile();
            Application.Idle += OnIdle;
            Application.Run(new Landing());
        }

        private static void OnIdle(object? sender, EventArgs e)
        {
            var forms = Application.OpenForms.Cast<Form>().ToList();

            // Screens hide each other instead of closing. When the last visible one
            // is closed, exit instead of staying in the background with no window.
            if (!forms.Any(f => f.Visible))
            {
                Application.Exit();
                return;
            }

        }
    }
}
