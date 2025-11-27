namespace Main
{
    partial class PersonForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelTelephone;
        private System.Windows.Forms.TextBox textBoxTelephone;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Label labelRole;
        private System.Windows.Forms.ComboBox comboBoxRole;
        private System.Windows.Forms.Panel panelSalary;
        private System.Windows.Forms.NumericUpDown numericSalary;
        private System.Windows.Forms.Label labelSalary;
        private System.Windows.Forms.Panel panelSubjects2;
        private System.Windows.Forms.TextBox textBoxA;
        private System.Windows.Forms.TextBox textBoxB;
        private System.Windows.Forms.Label labelA;
        private System.Windows.Forms.Label labelB;
        private System.Windows.Forms.Panel panelSubjects3;
        private System.Windows.Forms.TextBox textBoxC;
        private System.Windows.Forms.Label labelC;
        private System.Windows.Forms.Panel panelAdminFields;
        private System.Windows.Forms.CheckBox checkBoxFullTime;
        private System.Windows.Forms.NumericUpDown numericHours;
        private System.Windows.Forms.Label labelHours;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelName = new Label();
            textBoxName = new TextBox();
            labelTelephone = new Label();
            textBoxTelephone = new TextBox();
            labelEmail = new Label();
            textBoxEmail = new TextBox();
            labelRole = new Label();
            comboBoxRole = new ComboBox();
            panelSalary = new Panel();
            labelSalary = new Label();
            numericSalary = new NumericUpDown();
            panelSubjects2 = new Panel();
            labelA = new Label();
            labelB = new Label();
            textBoxA = new TextBox();
            textBoxB = new TextBox();
            panelSubjects3 = new Panel();
            labelC = new Label();
            textBoxC = new TextBox();
            panelAdminFields = new Panel();
            checkBoxFullTime = new CheckBox();
            labelHours = new Label();
            numericHours = new NumericUpDown();
            buttonOK = new Button();
            buttonCancel = new Button();
            panelSalary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericSalary).BeginInit();
            panelSubjects2.SuspendLayout();
            panelSubjects3.SuspendLayout();
            panelAdminFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericHours).BeginInit();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 9);
            labelName.Name = "labelName";
            labelName.Size = new Size(42, 15);
            labelName.TabIndex = 0;
            labelName.Text = "Name:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(85, 6);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(242, 23);
            textBoxName.TabIndex = 1;
            // 
            // labelTelephone
            // 
            labelTelephone.AutoSize = true;
            labelTelephone.Location = new Point(12, 38);
            labelTelephone.Name = "labelTelephone";
            labelTelephone.Size = new Size(64, 15);
            labelTelephone.TabIndex = 2;
            labelTelephone.Text = "Telephone:";
            // 
            // textBoxTelephone
            // 
            textBoxTelephone.Location = new Point(85, 35);
            textBoxTelephone.Name = "textBoxTelephone";
            textBoxTelephone.Size = new Size(242, 23);
            textBoxTelephone.TabIndex = 3;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(12, 67);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(39, 15);
            labelEmail.TabIndex = 4;
            labelEmail.Text = "Email:";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(85, 64);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(242, 23);
            textBoxEmail.TabIndex = 5;
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Location = new Point(12, 96);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(33, 15);
            labelRole.TabIndex = 6;
            labelRole.Text = "Role:";
            // 
            // comboBoxRole
            // 
            comboBoxRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Location = new Point(85, 93);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(121, 23);
            comboBoxRole.TabIndex = 7;
            // 
            // panelSalary
            // 
            panelSalary.Controls.Add(labelSalary);
            panelSalary.Controls.Add(numericSalary);
            panelSalary.Location = new Point(12, 122);
            panelSalary.Name = "panelSalary";
            panelSalary.Size = new Size(315, 40);
            panelSalary.TabIndex = 8;
            // 
            // labelSalary
            // 
            labelSalary.AutoSize = true;
            labelSalary.Location = new Point(3, 11);
            labelSalary.Name = "labelSalary";
            labelSalary.Size = new Size(41, 15);
            labelSalary.TabIndex = 0;
            labelSalary.Text = "Salary:";
            // 
            // numericSalary
            // 
            numericSalary.DecimalPlaces = 2;
            numericSalary.Location = new Point(73, 9);
            numericSalary.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericSalary.Name = "numericSalary";
            numericSalary.Size = new Size(120, 23);
            numericSalary.TabIndex = 1;
            numericSalary.ValueChanged += numericSalary_ValueChanged;
            // 
            // panelSubjects2
            // 
            panelSubjects2.Controls.Add(labelA);
            panelSubjects2.Controls.Add(labelB);
            panelSubjects2.Controls.Add(textBoxA);
            panelSubjects2.Controls.Add(textBoxB);
            panelSubjects2.Location = new Point(12, 168);
            panelSubjects2.Name = "panelSubjects2";
            panelSubjects2.Size = new Size(315, 80);
            panelSubjects2.TabIndex = 9;
            // 
            // labelA
            // 
            labelA.AutoSize = true;
            labelA.Location = new Point(0, 14);
            labelA.Name = "labelA";
            labelA.Size = new Size(55, 15);
            labelA.TabIndex = 0;
            labelA.Text = "Subject1:";
            labelA.Click += labelA_Click;
            // 
            // labelB
            // 
            labelB.AutoSize = true;
            labelB.Location = new Point(0, 53);
            labelB.Name = "labelB";
            labelB.Size = new Size(55, 15);
            labelB.TabIndex = 1;
            labelB.Text = "Subject2:";
            // 
            // textBoxA
            // 
            textBoxA.Location = new Point(73, 6);
            textBoxA.Name = "textBoxA";
            textBoxA.Size = new Size(227, 23);
            textBoxA.TabIndex = 2;
            // 
            // textBoxB
            // 
            textBoxB.Location = new Point(73, 45);
            textBoxB.Name = "textBoxB";
            textBoxB.Size = new Size(227, 23);
            textBoxB.TabIndex = 3;
            textBoxB.TextChanged += textBoxB_TextChanged;
            // 
            // panelSubjects3
            // 
            panelSubjects3.Controls.Add(labelC);
            panelSubjects3.Controls.Add(textBoxC);
            panelSubjects3.Location = new Point(12, 254);
            panelSubjects3.Name = "panelSubjects3";
            panelSubjects3.Size = new Size(315, 40);
            panelSubjects3.TabIndex = 10;
            // 
            // labelC
            // 
            labelC.AutoSize = true;
            labelC.Location = new Point(3, 11);
            labelC.Name = "labelC";
            labelC.Size = new Size(55, 15);
            labelC.TabIndex = 0;
            labelC.Text = "Subject3:";
            // 
            // textBoxC
            // 
            textBoxC.Location = new Point(73, 8);
            textBoxC.Name = "textBoxC";
            textBoxC.Size = new Size(227, 23);
            textBoxC.TabIndex = 1;
            // 
            // panelAdminFields
            // 
            panelAdminFields.Controls.Add(checkBoxFullTime);
            panelAdminFields.Controls.Add(labelHours);
            panelAdminFields.Controls.Add(numericHours);
            panelAdminFields.Location = new Point(12, 300);
            panelAdminFields.Name = "panelAdminFields";
            panelAdminFields.Size = new Size(315, 80);
            panelAdminFields.TabIndex = 11;
            // 
            // checkBoxFullTime
            // 
            checkBoxFullTime.AutoSize = true;
            checkBoxFullTime.Location = new Point(73, 3);
            checkBoxFullTime.Name = "checkBoxFullTime";
            checkBoxFullTime.Size = new Size(74, 19);
            checkBoxFullTime.TabIndex = 0;
            checkBoxFullTime.Text = "Full-time";
            checkBoxFullTime.UseVisualStyleBackColor = true;
            // 
            // labelHours
            // 
            labelHours.AutoSize = true;
            labelHours.Location = new Point(3, 35);
            labelHours.Name = "labelHours";
            labelHours.Size = new Size(42, 15);
            labelHours.TabIndex = 1;
            labelHours.Text = "Hours:";
            // 
            // numericHours
            // 
            numericHours.Location = new Point(73, 33);
            numericHours.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            numericHours.Name = "numericHours";
            numericHours.Size = new Size(120, 23);
            numericHours.TabIndex = 2;
            // 
            // buttonOK
            // 
            buttonOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOK.Location = new Point(171, 360);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(75, 23);
            buttonOK.TabIndex = 12;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Location = new Point(252, 360);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 13;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // PersonForm
            // 
            AcceptButton = buttonOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(339, 395);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOK);
            Controls.Add(panelAdminFields);
            Controls.Add(panelSubjects3);
            Controls.Add(panelSubjects2);
            Controls.Add(panelSalary);
            Controls.Add(comboBoxRole);
            Controls.Add(labelRole);
            Controls.Add(textBoxEmail);
            Controls.Add(labelEmail);
            Controls.Add(textBoxTelephone);
            Controls.Add(labelTelephone);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PersonForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Person";
            panelSalary.ResumeLayout(false);
            panelSalary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericSalary).EndInit();
            panelSubjects2.ResumeLayout(false);
            panelSubjects2.PerformLayout();
            panelSubjects3.ResumeLayout(false);
            panelSubjects3.PerformLayout();
            panelAdminFields.ResumeLayout(false);
            panelAdminFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericHours).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
