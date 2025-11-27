using System;
using System.Windows.Forms;

namespace Main
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using var login = new LoginForm();
                var result = login.ShowDialog();
                if (result != DialogResult.OK)
                {
                    // User cancelled the login
                    return;
                }

                // Allow only Admin role to proceed
                if (string.Equals(login.LoggedInRole, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    Application.Run(new Form1());
                    return;
                }

                // Not admin: show message and loop back to login
                MessageBox.Show("Access denied. Only administrators can use this application.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}