using System;
using System.Windows.Forms;

namespace Main
{
    /// <summary>
    /// A simple modal dialog used to add or edit Person objects.
    /// The form adapts fields based on selected role.
    /// This keeps UI code separate from the main form logic.
    /// </summary>
    public partial class PersonForm : Form
    {
        public Person Person { get; private set; }

        public PersonForm()
        {
            InitializeComponent();
            comboBoxRole.Items.Add("Teacher");
            comboBoxRole.Items.Add("Admin");
            comboBoxRole.Items.Add("Student");
            comboBoxRole.SelectedIndexChanged += ComboBoxRole_SelectedIndexChanged;
            comboBoxRole.SelectedIndex = 0;
            buttonOK.Click += ButtonOK_Click;
            buttonCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        }

        public PersonForm(Person existing) : this()
        {
            // Populate fields from existing person for editing
            if (existing == null) return;

            textBoxName.Text = existing.Name;
            textBoxTelephone.Text = existing.Telephone;
            textBoxEmail.Text = existing.Email;
            comboBoxRole.SelectedItem = existing.Role;

            switch (existing)
            {
                case Teacher t:
                    numericSalary.Value = (decimal)t.Salary;
                    textBoxA.Text = t.Subject1;
                    textBoxB.Text = t.Subject2;
                    break;
                case Admin a:
                    numericSalary.Value = (decimal)a.Salary;
                    checkBoxFullTime.Checked = a.IsFullTime;
                    numericHours.Value = a.WorkingHours;
                    break;
                case Student s:
                    textBoxA.Text = s.Subject1;
                    textBoxB.Text = s.Subject2;
                    textBoxC.Text = s.Subject3;
                    break;
            }

            // keep the Id when saving
            Person = existing;
        }

        private void ComboBoxRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            var role = comboBoxRole.SelectedItem.ToString();

            // Show/hide fields depending on role
            panelSalary.Visible = role == "Teacher" || role == "Admin";
            panelSubjects2.Visible = role == "Teacher";
            panelSubjects3.Visible = role == "Student";
            panelAdminFields.Visible = role == "Admin";
        }

        private void ButtonOK_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Please enter a name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var role = comboBoxRole.SelectedItem.ToString();
            Person person;

            if (Person == null)
            {
                // create a new instance depending on role
                if (role == "Teacher") person = new Teacher();
                else if (role == "Admin") person = new Admin();
                else person = new Student();
            }
            else
            {
                // if editing and role changed, create a new instance with same Id
                if (Person.Role != role)
                {
                    var oldId = Person.Id;
                    if (role == "Teacher") person = new Teacher { Id = oldId };
                    else if (role == "Admin") person = new Admin { Id = oldId };
                    else person = new Student { Id = oldId };
                }
                else
                {
                    person = Person; // update in place
                }
            }

            // Set common fields
            person.Name = textBoxName.Text.Trim();
            person.Telephone = textBoxTelephone.Text.Trim();
            person.Email = textBoxEmail.Text.Trim();

            // Set role-specific fields
            switch (person)
            {
                case Teacher t:
                    t.Salary = numericSalary.Value;
                    t.Subject1 = textBoxA.Text.Trim();
                    t.Subject2 = textBoxB.Text.Trim();
                    break;
                case Admin a:
                    a.Salary = numericSalary.Value;
                    a.IsFullTime = checkBoxFullTime.Checked;
                    a.WorkingHours = (int)numericHours.Value;
                    break;
                case Student s:
                    s.Subject1 = textBoxA.Text.Trim();
                    s.Subject2 = textBoxB.Text.Trim();
                    s.Subject3 = textBoxC.Text.Trim();
                    break;
            }

            Person = person;
            DialogResult = DialogResult.OK;
        }

        private void numericSalary_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBoxB_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelA_Click(object sender, EventArgs e)
        {

        }
    }
}
