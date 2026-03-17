namespace check
{
    partial class RegisterStudent
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            txtAge = new TextBox();
            btnSaveRecord = new Button();
            lblRegister = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(213, 166);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(239, 23);
            txtFirstName.TabIndex = 0;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(213, 208);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(239, 23);
            txtLastName.TabIndex = 1;
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cbCourse.Location = new Point(213, 254);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(239, 23);
            cbCourse.TabIndex = 2;
            // 
            // cbSection
            // 
            cbSection.FormattingEnabled = true;
            cbSection.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            cbSection.Location = new Point(213, 293);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(239, 23);
            cbSection.TabIndex = 3;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(213, 336);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(239, 23);
            txtAge.TabIndex = 4;
            // 
            // btnSaveRecord
            // 
            btnSaveRecord.Location = new Point(255, 390);
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.Size = new Size(146, 23);
            btnSaveRecord.TabIndex = 5;
            btnSaveRecord.Text = "Save Record";
            btnSaveRecord.UseVisualStyleBackColor = true;
            btnSaveRecord.Click += btnSaveRecord_Click;
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.Location = new Point(228, 112);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(194, 15);
            lblRegister.TabIndex = 6;
            lblRegister.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(131, 174);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(67, 15);
            lblFirstName.TabIndex = 7;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(132, 216);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(66, 15);
            lblLastName.TabIndex = 8;
            lblLastName.Text = "Last Name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(149, 257);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 9;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Location = new Point(149, 301);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(49, 15);
            lblSection.TabIndex = 10;
            lblSection.Text = "Section:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(167, 344);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 11;
            lblAge.Text = "Age:";
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(651, 552);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(lblRegister);
            Controls.Add(btnSaveRecord);
            Controls.Add(txtAge);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private TextBox txtAge;
        private Button btnSaveRecord;
        private Label lblRegister;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
    }
}