using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Main
{
    /// <summary>
    /// Simple login dialog with in-memory credentials.
    /// Demonstrates encapsulation by keeping credential checks inside the form.
    /// Restricted to admin user only.
    /// </summary>
    public partial class LoginForm : Form
    {
        // Exposed after successful login
        public string LoggedInUsername { get; private set; }
        public string LoggedInRole { get; private set; }

        // In-memory credential store: username -> (password, role)
        // Only admin allowed for this application.
        private readonly Dictionary<string, (string Password, string Role)> _credentials = new()
        {
            { "admin", ("admin123", "Admin") }
        };

        public LoginForm()
        {
            InitializeComponent();

            buttonOK.Click += ButtonOK_Click;
            buttonCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            this.AcceptButton = buttonOK;
            this.CancelButton = buttonCancel;
        }

        private void ButtonOK_Click(object sender, EventArgs e)
        {
            var user = textBoxUsername.Text?.Trim() ?? string.Empty;
            var pass = textBoxPassword.Text ?? string.Empty;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_credentials.TryGetValue(user, out var entry) && entry.Password == pass)
            {
                LoggedInUsername = user;
                LoggedInRole = entry.Role;
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Invalid username or password. This application is for administrator use only.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
