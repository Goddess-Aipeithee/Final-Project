namespace Final_Project
{
    partial class AddEditItem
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
        private TextBox txtItemName;
        private ComboBox cmbCategory;
        private TextBox txtQuantity;
        private TextBox txtUnit;
        private TextBox txtPrice;
        private TextBox txtMinStock;
        private TextBox txtLocation;
        private ComboBox cmbAssignedPerson;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnCancel;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtItemName = new TextBox();
            cmbCategory = new ComboBox();
            txtQuantity = new TextBox();
            txtUnit = new TextBox();
            txtPrice = new TextBox();
            txtMinStock = new TextBox();
            txtLocation = new TextBox();
            cmbAssignedPerson = new ComboBox();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblItemName = new Label();
            lblCategory = new Label();
            lblQuantity = new Label();
            lblUnit = new Label();
            lblPrice = new Label();
            lblMinStock = new Label();
            lblLocation = new Label();
            lblAssignedPerson = new Label();
            lblDescription = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(6, 182, 212);
            lblTitle.Location = new Point(50, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(358, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ADD INVENTORY ITEM";
            // 
            // txtItemName
            // 
            txtItemName.BorderStyle = BorderStyle.FixedSingle;
            txtItemName.Font = new Font("Microsoft Sans Serif", 10F);
            txtItemName.Location = new Point(50, 115);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(1100, 26);
            txtItemName.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.Font = new Font("Microsoft Sans Serif", 10F);
            cmbCategory.Location = new Point(50, 185);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(500, 28);
            cmbCategory.TabIndex = 4;
            // 
            // txtQuantity
            // 
            txtQuantity.BorderStyle = BorderStyle.FixedSingle;
            txtQuantity.Font = new Font("Microsoft Sans Serif", 10F);
            txtQuantity.Location = new Point(600, 185);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(100, 26);
            txtQuantity.TabIndex = 6;
            // 
            // txtUnit
            // 
            txtUnit.BorderStyle = BorderStyle.FixedSingle;
            txtUnit.Font = new Font("Microsoft Sans Serif", 10F);
            txtUnit.Location = new Point(750, 185);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(400, 26);
            txtUnit.TabIndex = 8;
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Font = new Font("Microsoft Sans Serif", 10F);
            txtPrice.Location = new Point(50, 255);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(250, 26);
            txtPrice.TabIndex = 10;
            // 
            // txtMinStock
            // 
            txtMinStock.BorderStyle = BorderStyle.FixedSingle;
            txtMinStock.Font = new Font("Microsoft Sans Serif", 10F);
            txtMinStock.Location = new Point(350, 255);
            txtMinStock.Name = "txtMinStock";
            txtMinStock.Size = new Size(200, 26);
            txtMinStock.TabIndex = 12;
            // 
            // txtLocation
            // 
            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.Font = new Font("Microsoft Sans Serif", 10F);
            txtLocation.Location = new Point(600, 255);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(550, 26);
            txtLocation.TabIndex = 14;
            // 
            // cmbAssignedPerson
            // 
            cmbAssignedPerson.Font = new Font("Microsoft Sans Serif", 10F);
            cmbAssignedPerson.Location = new Point(50, 325);
            cmbAssignedPerson.Name = "cmbAssignedPerson";
            cmbAssignedPerson.Size = new Size(500, 28);
            cmbAssignedPerson.TabIndex = 16;
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Microsoft Sans Serif", 10F);
            txtDescription.Location = new Point(50, 395);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(1100, 100);
            txtDescription.TabIndex = 18;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(6, 182, 212);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(850, 530);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(300, 45);
            btnSave.TabIndex = 20;
            btnSave.Text = "SAVE ITEM";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(229, 231, 235);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(55, 65, 81);
            btnCancel.Location = new Point(600, 530);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(200, 45);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblItemName.ForeColor = Color.FromArgb(31, 41, 55);
            lblItemName.Location = new Point(50, 90);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(99, 20);
            lblItemName.TabIndex = 1;
            lblItemName.Text = "Item Name";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(31, 41, 55);
            lblCategory.Location = new Point(50, 160);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(84, 20);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblQuantity.ForeColor = Color.FromArgb(31, 41, 55);
            lblQuantity.Location = new Point(600, 160);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(79, 20);
            lblQuantity.TabIndex = 5;
            lblQuantity.Text = "Quantity";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblUnit.ForeColor = Color.FromArgb(31, 41, 55);
            lblUnit.Location = new Point(750, 160);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(43, 20);
            lblUnit.TabIndex = 7;
            lblUnit.Text = "Unit";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(31, 41, 55);
            lblPrice.Location = new Point(50, 230);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(53, 20);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "Price";
            // 
            // lblMinStock
            // 
            lblMinStock.AutoSize = true;
            lblMinStock.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblMinStock.ForeColor = Color.FromArgb(31, 41, 55);
            lblMinStock.Location = new Point(350, 230);
            lblMinStock.Name = "lblMinStock";
            lblMinStock.Size = new Size(137, 20);
            lblMinStock.TabIndex = 11;
            lblMinStock.Text = "Minimum Stock";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblLocation.ForeColor = Color.FromArgb(31, 41, 55);
            lblLocation.Location = new Point(600, 230);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(81, 20);
            lblLocation.TabIndex = 13;
            lblLocation.Text = "Location";
            // 
            // lblAssignedPerson
            // 
            lblAssignedPerson.AutoSize = true;
            lblAssignedPerson.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblAssignedPerson.ForeColor = Color.FromArgb(31, 41, 55);
            lblAssignedPerson.Location = new Point(50, 300);
            lblAssignedPerson.Name = "lblAssignedPerson";
            lblAssignedPerson.Size = new Size(151, 20);
            lblAssignedPerson.TabIndex = 15;
            lblAssignedPerson.Text = "Assigned Person";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(31, 41, 55);
            lblDescription.Location = new Point(50, 370);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(106, 20);
            lblDescription.TabIndex = 17;
            lblDescription.Text = "Description";
            // 
            // AddEditItem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1200, 800);
            Controls.Add(lblTitle);
            Controls.Add(lblItemName);
            Controls.Add(txtItemName);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);
            Controls.Add(lblUnit);
            Controls.Add(txtUnit);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(lblMinStock);
            Controls.Add(txtMinStock);
            Controls.Add(lblLocation);
            Controls.Add(txtLocation);
            Controls.Add(lblAssignedPerson);
            Controls.Add(cmbAssignedPerson);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Name = "AddEditItem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LOGIMA - Add/Edit Item";
            Load += AddEditItem_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblItemName;
        private Label lblCategory;
        private Label lblQuantity;
        private Label lblUnit;
        private Label lblPrice;
        private Label lblMinStock;
        private Label lblLocation;
        private Label lblAssignedPerson;
        private Label lblDescription;
    }
}
