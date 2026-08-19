namespace Final_Project
{
    partial class CreateEditTask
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

        public Label lblTitle;
        private TextBox txtTaskName;
        private ComboBox cmbCategory;
        private TextBox txtLocation;
        private ComboBox cmbPriority;
        private DateTimePicker dtpDeadline;
        private ComboBox cmbAssignedPerson;
        private ComboBox cmbStatus;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnCancel;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtTaskName = new TextBox();
            cmbCategory = new ComboBox();
            txtLocation = new TextBox();
            cmbPriority = new ComboBox();
            dtpDeadline = new DateTimePicker();
            cmbAssignedPerson = new ComboBox();
            cmbStatus = new ComboBox();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Montserrat", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(6, 182, 212);
            lblTitle.Location = new Point(50, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CREATE TASK";

            // Task Name
            Label lblTaskName = new Label();
            lblTaskName.AutoSize = true;
            lblTaskName.Font = new Font("Inter", 10F, FontStyle.Bold);
            lblTaskName.ForeColor = Color.FromArgb(31, 41, 55);
            lblTaskName.Location = new Point(50, 90);
            lblTaskName.Name = "lblTaskName";
            lblTaskName.Size = new Size(75, 20);
            lblTaskName.TabIndex = 1;
            lblTaskName.Text = "Task Name";

            txtTaskName.BorderStyle = BorderStyle.FixedSingle;
            txtTaskName.Font = new Font("Inter", 10F);
            txtTaskName.Location = new Point(50, 115);
            txtTaskName.Name = "txtTaskName";
            txtTaskName.Size = new Size(1100, 28);
            txtTaskName.TabIndex = 2;

            // Category
            Label lblCategory = new Label();
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Inter", 10F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(31, 41, 55);
            lblCategory.Location = new Point(50, 160);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(70, 20);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category";

            cmbCategory.Font = new Font("Inter", 10F);
            cmbCategory.Location = new Point(50, 185);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(350, 28);
            cmbCategory.TabIndex = 4;

            // Location
            Label lblLocation = new Label();
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Inter", 10F, FontStyle.Bold);
            lblLocation.ForeColor = Color.FromArgb(31, 41, 55);
            lblLocation.Location = new Point(450, 160);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(65, 20);
            lblLocation.TabIndex = 5;
            lblLocation.Text = "Location";

            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.Font = new Font("Inter", 10F);
            txtLocation.Location = new Point(450, 185);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(700, 28);
            txtLocation.TabIndex = 6;

            // Priority
            Label lblPriority = new Label();
            lblPriority.AutoSize = true;
            lblPriority.Font = new Font("Inter", 10F, FontStyle.Bold);
            lblPriority.ForeColor = Color.FromArgb(31, 41, 55);
            lblPriority.Location = new Point(50, 230);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(55, 20);
            lblPriority.TabIndex = 7;
            lblPriority.Text = "Priority";

            cmbPriority.Font = new Font("Inter", 10F);
            cmbPriority.Location = new Point(50, 255);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(150, 28);
            cmbPriority.TabIndex = 8;

            // Deadline
            Label lblDeadline = new Label();
            lblDeadline.AutoSize = true;
            lblDeadline.Font = new Font("Inter", 10F, FontStyle.Bold);
            lblDeadline.ForeColor = Color.FromArgb(31, 41, 55);
            lblDeadline.Location = new Point(250, 230);
            lblDeadline.Name = "lblDeadline";
            lblDeadline.Size = new Size(70, 20);
            lblDeadline.TabIndex = 9;
            lblDeadline.Text = "Deadline";

            dtpDeadline.CalendarFont = new Font("Inter", 9F);
            dtpDeadline.CustomFormat = "MM/dd/yyyy";
            dtpDeadline.Font = new Font("Inter", 10F);
            dtpDeadline.Format = DateTimePickerFormat.Custom;
            dtpDeadline.Location = new Point(250, 255);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(200, 28);
            dtpDeadline.TabIndex = 10;

            // Assigned Person
            Label lblAssignedPerson = new Label();
            lblAssignedPerson.AutoSize = true;
            lblAssignedPerson.Font = new Font("Inter", 10F, FontStyle.Bold);
            lblAssignedPerson.ForeColor = Color.FromArgb(31, 41, 55);
            lblAssignedPerson.Location = new Point(500, 230);
            lblAssignedPerson.Name = "lblAssignedPerson";
            lblAssignedPerson.Size = new Size(110, 20);
            lblAssignedPerson.TabIndex = 11;
            lblAssignedPerson.Text = "Assigned Person";

            cmbAssignedPerson.Font = new Font("Inter", 10F);
            cmbAssignedPerson.Location = new Point(500, 255);
            cmbAssignedPerson.Name = "cmbAssignedPerson";
            cmbAssignedPerson.Size = new Size(300, 28);
            cmbAssignedPerson.TabIndex = 12;

            // Status
            Label lblStatus = new Label();
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Inter", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(31, 41, 55);
            lblStatus.Location = new Point(850, 230);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(45, 20);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Status";

            cmbStatus.Font = new Font("Inter", 10F);
            cmbStatus.Location = new Point(850, 255);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(300, 28);
            cmbStatus.TabIndex = 14;

            // Description
            Label lblDescription = new Label();
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Inter", 10F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(31, 41, 55);
            lblDescription.Location = new Point(50, 310);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 15;
            lblDescription.Text = "Description";

            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Inter", 10F);
            txtDescription.Location = new Point(50, 335);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(1100, 120);
            txtDescription.TabIndex = 16;

            // Buttons
            btnCancel.BackColor = Color.FromArgb(229, 231, 235);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Inter", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(55, 65, 81);
            btnCancel.Location = new Point(600, 490);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(200, 45);
            btnCancel.TabIndex = 17;
            btnCancel.Text = "CANCEL";
            btnCancel.Click += BtnCancel_Click;

            btnSave.BackColor = Color.FromArgb(6, 182, 212);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Inter", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(850, 490);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(300, 45);
            btnSave.TabIndex = 18;
            btnSave.Text = "CREATE TASK";
            btnSave.Click += BtnSave_Click;

            // CreateEditTask
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1200, 800);
            Controls.Add(lblTitle);
            Controls.Add(lblTaskName);
            Controls.Add(txtTaskName);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(lblLocation);
            Controls.Add(txtLocation);
            Controls.Add(lblPriority);
            Controls.Add(cmbPriority);
            Controls.Add(lblDeadline);
            Controls.Add(dtpDeadline);
            Controls.Add(lblAssignedPerson);
            Controls.Add(cmbAssignedPerson);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Name = "CreateEditTask";
            Text = "LOGIMA - Create/Edit Task";
            StartPosition = FormStartPosition.CenterScreen;
            Load += CreateEditTask_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
