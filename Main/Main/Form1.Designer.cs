namespace Main
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView listViewPeople;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonEdit;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.TextBox textBoxDetails;
        private System.Windows.Forms.Label labelFilter;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderRole;
        private System.Windows.Forms.ColumnHeader columnHeaderEmail;
        private System.Windows.Forms.ColumnHeader columnHeaderTelephone;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button buttonSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            listViewPeople = new ListView();
            columnHeaderName = new ColumnHeader();
            columnHeaderRole = new ColumnHeader();
            columnHeaderEmail = new ColumnHeader();
            columnHeaderTelephone = new ColumnHeader();
            buttonAdd = new Button();
            buttonEdit = new Button();
            buttonDelete = new Button();
            comboBoxFilter = new ComboBox();
            textBoxDetails = new TextBox();
            labelFilter = new Label();
            statusStrip = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            btnExit = new Button();
            label1 = new Label();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // listViewPeople
            // 
            listViewPeople.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listViewPeople.Columns.AddRange(new ColumnHeader[] { columnHeaderName, columnHeaderRole, columnHeaderEmail, columnHeaderTelephone });
            listViewPeople.FullRowSelect = true;
            listViewPeople.GridLines = true;
            listViewPeople.Location = new Point(12, 83);
            listViewPeople.MultiSelect = false;
            listViewPeople.Name = "listViewPeople";
            listViewPeople.Size = new Size(665, 478);
            listViewPeople.TabIndex = 0;
            listViewPeople.UseCompatibleStateImageBehavior = false;
            listViewPeople.View = View.Details;
            listViewPeople.SelectedIndexChanged += listViewPeople_SelectedIndexChanged_1;
            // 
            // columnHeaderName
            // 
            columnHeaderName.Text = "Name";
            columnHeaderName.Width = 220;
            // 
            // columnHeaderRole
            // 
            columnHeaderRole.Text = "Role";
            columnHeaderRole.Width = 100;
            // 
            // columnHeaderEmail
            // 
            columnHeaderEmail.Text = "Email";
            columnHeaderEmail.Width = 220;
            // 
            // columnHeaderTelephone
            // 
            columnHeaderTelephone.Text = "Telephone";
            columnHeaderTelephone.Width = 120;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAdd.Location = new Point(701, 51);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(100, 25);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // buttonEdit
            // 
            buttonEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonEdit.Location = new Point(807, 51);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(100, 25);
            buttonEdit.TabIndex = 2;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            buttonDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDelete.Location = new Point(913, 51);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(100, 25);
            buttonDelete.TabIndex = 3;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // comboBoxFilter
            // 
            comboBoxFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilter.FormattingEnabled = true;
            comboBoxFilter.Location = new Point(54, 51);
            comboBoxFilter.Name = "comboBoxFilter";
            comboBoxFilter.Size = new Size(84, 23);
            comboBoxFilter.TabIndex = 4;
            comboBoxFilter.SelectedIndexChanged += comboBoxFilter_SelectedIndexChanged_1;
            // 
            // textBoxDetails
            // 
            textBoxDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxDetails.Location = new Point(701, 83);
            textBoxDetails.Multiline = true;
            textBoxDetails.Name = "textBoxDetails";
            textBoxDetails.ReadOnly = true;
            textBoxDetails.ScrollBars = ScrollBars.Vertical;
            textBoxDetails.Size = new Size(451, 478);
            textBoxDetails.TabIndex = 5;
            // 
            // labelFilter
            // 
            labelFilter.AutoSize = true;
            labelFilter.Location = new Point(12, 56);
            labelFilter.Name = "labelFilter";
            labelFilter.Size = new Size(36, 15);
            labelFilter.TabIndex = 6;
            labelFilter.Text = "Filter:";
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip.Location = new Point(0, 639);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1164, 22);
            statusStrip.TabIndex = 7;
            statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(0, 17);
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(144, 51);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search name / email / phone";
            textBoxSearch.Size = new Size(441, 23);
            textBoxSearch.TabIndex = 8;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(591, 50);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(86, 26);
            buttonSearch.TabIndex = 9;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExit.ForeColor = Color.Red;
            btnExit.Location = new Point(1019, 50);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 25);
            btnExit.TabIndex = 10;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(216, 582);
            label1.Name = "label1";
            label1.Size = new Size(773, 57);
            label1.TabIndex = 11;
            label1.Text = "GREENWICH EDUCATION CENTRE ";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 661);
            Controls.Add(label1);
            Controls.Add(btnExit);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(statusStrip);
            Controls.Add(labelFilter);
            Controls.Add(textBoxDetails);
            Controls.Add(comboBoxFilter);
            Controls.Add(buttonDelete);
            Controls.Add(buttonEdit);
            Controls.Add(buttonAdd);
            Controls.Add(listViewPeople);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1040, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Desktop Information System";
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private Label label1;
    }
}
