namespace check
{
    partial class StudentList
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
            dgvStudent = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            txtID = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            txtAge = new TextBox();
            btnSaveRecord = new Button();
            btnDeleteRecord = new Button();
            lblMasterList = new Label();
            lblUpdate = new Label();
            lblId = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudent).BeginInit();
            SuspendLayout();
            // 
            // dgvStudent
            // 
            dgvStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudent.Location = new Point(40, 195);
            dgvStudent.Name = "dgvStudent";
            dgvStudent.Size = new Size(397, 218);
            dgvStudent.TabIndex = 0;
            dgvStudent.CellClick += dgvStudent_CellClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(40, 156);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(244, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(302, 157);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(103, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(302, 128);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(103, 23);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // txtID
            // 
            txtID.Location = new Point(572, 98);
            txtID.Name = "txtID";
            txtID.Size = new Size(194, 23);
            txtID.TabIndex = 4;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(572, 127);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(194, 23);
            txtFirstName.TabIndex = 5;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(572, 156);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(194, 23);
            txtLastName.TabIndex = 6;
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(572, 185);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(194, 23);
            cbCourse.TabIndex = 7;
            cbCourse.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cbSection
            // 
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(572, 214);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(194, 23);
            cbSection.TabIndex = 8;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(572, 243);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(194, 23);
            txtAge.TabIndex = 9;
            // 
            // btnSaveRecord
            // 
            btnSaveRecord.Location = new Point(614, 272);
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.Size = new Size(115, 23);
            btnSaveRecord.TabIndex = 10;
            btnSaveRecord.Text = "Save Record";
            btnSaveRecord.UseVisualStyleBackColor = true;
            btnSaveRecord.Click += btnSaveRecord_Click;
            // 
            // btnDeleteRecord
            // 
            btnDeleteRecord.Location = new Point(614, 301);
            btnDeleteRecord.Name = "btnDeleteRecord";
            btnDeleteRecord.Size = new Size(115, 23);
            btnDeleteRecord.TabIndex = 11;
            btnDeleteRecord.Text = "Delete Record";
            btnDeleteRecord.UseVisualStyleBackColor = true;
            // 
            // lblMasterList
            // 
            lblMasterList.AutoSize = true;
            lblMasterList.Location = new Point(40, 106);
            lblMasterList.Name = "lblMasterList";
            lblMasterList.Size = new Size(131, 15);
            lblMasterList.TabIndex = 12;
            lblMasterList.Text = "STUDENT MASTER LIST";
            // 
            // lblUpdate
            // 
            lblUpdate.AutoSize = true;
            lblUpdate.Location = new Point(572, 49);
            lblUpdate.Name = "lblUpdate";
            lblUpdate.Size = new Size(187, 15);
            lblUpdate.TabIndex = 13;
            lblUpdate.Text = "UPDATE STUDENT INFORMATION";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(545, 106);
            lblId.Name = "lblId";
            lblId.Size = new Size(21, 15);
            lblId.TabIndex = 14;
            lblId.Text = "ID:";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(499, 135);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(67, 15);
            lblFirstName.TabIndex = 15;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(499, 159);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(66, 15);
            lblLastName.TabIndex = 16;
            lblLastName.Text = "Last Name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(519, 188);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 17;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Location = new Point(517, 217);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(49, 15);
            lblSection.TabIndex = 18;
            lblSection.Text = "Section:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(519, 246);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 19;
            lblAge.Text = "Age:";
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(845, 450);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(lblId);
            Controls.Add(lblUpdate);
            Controls.Add(lblMasterList);
            Controls.Add(btnDeleteRecord);
            Controls.Add(btnSaveRecord);
            Controls.Add(txtAge);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtID);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvStudent);
            Name = "StudentList";
            Text = "StudentList";
            Load += StudentList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudent;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private TextBox txtID;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private TextBox txtAge;
        private Button btnSaveRecord;
        private Button btnDeleteRecord;
        private Label lblMasterList;
        private Label lblUpdate;
        private Label lblId;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
    }
}