using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Main
{
    public partial class Form1 : Form
    {
        // In-memory data store for all Person objects. Demonstrates dynamic collection usage.
        private readonly List<Person> _people = new List<Person>();

        public Form1()
        {
            InitializeComponent();

            listViewPeople.SelectedIndexChanged += ListViewPeople_SelectedIndexChanged;
            buttonAdd.Click += ButtonAdd_Click;
            buttonEdit.Click += ButtonEdit_Click;
            buttonDelete.Click += ButtonDelete_Click;
            comboBoxFilter.SelectedIndexChanged += ComboBoxFilter_SelectedIndexChanged;
            buttonSearch.Click += ButtonSearch_Click;
            textBoxSearch.KeyDown += TextBoxSearch_KeyDown;

            // Populate filter options
            comboBoxFilter.Items.Add("All");
            comboBoxFilter.Items.Add("Teacher");
            comboBoxFilter.Items.Add("Admin");
            comboBoxFilter.Items.Add("Student");
            comboBoxFilter.SelectedIndex = 0;

            // Add some sample data for demonstration
            SeedSampleData();
            RefreshList();
        }

        private void SeedSampleData()
        {
            _people.Add(new Teacher { Name = "Alice Smith", Email = "alice@example.com", Telephone = "0123456789", Salary = 30000m, Subject1 = "Math", Subject2 = "Physics" });
            _people.Add(new Admin { Name = "Bob Jones", Email = "bob@example.com", Telephone = "0987654321", Salary = 25000m, IsFullTime = true, WorkingHours = 40 });
            _people.Add(new Student { Name = "Charlie Brown", Email = "charlie@example.com", Telephone = "0111222333", Subject1 = "Math", Subject2 = "English", Subject3 = "History" });
        }

        private void RefreshList()
        {
            listViewPeople.Items.Clear();

            var filter = comboBoxFilter.SelectedItem?.ToString();
            var search = textBoxSearch.Text?.Trim();

            IEnumerable<Person> items = _people;
            if (!string.IsNullOrEmpty(filter) && filter != "All")
            {
                items = items.Where(p => p.Role == filter);
            }

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLowerInvariant();
                items = items.Where(p => (p.Name ?? "").ToLowerInvariant().Contains(s) || (p.Email ?? "").ToLowerInvariant().Contains(s) || (p.Telephone ?? "").ToLowerInvariant().Contains(s));
            }

            var total = _people.Count;
            var shown = 0;
            foreach (var person in items)
            {
                var lvi = new ListViewItem(new[] { person.Name, person.Role, person.Email, person.Telephone }) { Tag = person };
                listViewPeople.Items.Add(lvi);
                shown++;
            }

            ClearDetails();
            toolStripStatusLabel.Text = $"Showing: {shown} / {total} records";
        }

        private void ClearDetails()
        {
            textBoxDetails.Text = string.Empty;
        }

        private void ListViewPeople_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewPeople.SelectedItems.Count == 0)
            {
                ClearDetails();
                return;
            }

            var item = listViewPeople.SelectedItems[0];
            var selected = item.Tag as Person;
            if (selected == null)
            {
                ClearDetails();
                return;
            }

            textBoxDetails.Text = $"Name: {selected.Name}\r\nRole: {selected.Role}\r\nTelephone: {selected.Telephone}\r\nEmail: {selected.Email}\r\n{selected.GetDetails()}";
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new PersonForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                _people.Add(dlg.Person);
                RefreshList();
            }
        }

        private void ButtonEdit_Click(object sender, EventArgs e)
        {
            if (listViewPeople.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a record to edit.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selected = listViewPeople.SelectedItems[0].Tag as Person;
            if (selected == null) return;

            using var dlg = new PersonForm(selected);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var index = _people.FindIndex(p => p.Id == selected.Id);
                if (index >= 0)
                {
                    _people[index] = dlg.Person;
                    RefreshList();
                }
            }
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            if (listViewPeople.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selected = listViewPeople.SelectedItems[0].Tag as Person;
            if (selected == null) return;

            var result = MessageBox.Show($"Delete {selected.Name}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                _people.RemoveAll(p => p.Id == selected.Id);
                RefreshList();
            }
        }

        private void ComboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void TextBoxSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RefreshList();
            }
        }

        private void listViewPeople_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void comboBoxFilter_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
