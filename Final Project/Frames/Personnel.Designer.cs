namespace Final_Project
{
    partial class Personnel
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

        private Panel pnlHeader;
        private TextBox txtSearch;
        private Button btnFilter;
        private Button btnInviteMember;
        private DataGridView dgvPersonnel;
        private Button btnBack;

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            txtSearch = new TextBox();
            btnFilter = new Button();
            btnInviteMember = new Button();
            dgvPersonnel = new DataGridView();
            btnBack = new Button();

            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 80;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20);

            Label lblTitle = new Label();
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Montserrat", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(6, 182, 212);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TEAM MEMBERS";

            Label lblSubtitle = new Label();
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Inter", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(20, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(300, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage your team and permissions";

            btnBack.BackColor = Color.FromArgb(229, 231, 235);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Inter", 9F);
            btnBack.ForeColor = Color.FromArgb(55, 65, 81);
            btnBack.Location = new Point(1080, 25);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(85, 35);
            btnBack.TabIndex = 2;
            btnBack.Text = "← BACK";
            btnBack.Click += BtnBack_Click;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(btnBack);

            // Toolbar
            Panel pnlToolbar = new Panel();
            pnlToolbar.BackColor = Color.FromArgb(249, 250, 251);
            pnlToolbar.BorderStyle = BorderStyle.FixedSingle;
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 50;
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(20, 10, 20, 10);

            Label lblSearch = new Label();
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Inter", 9F);
            lblSearch.ForeColor = Color.FromArgb(107, 114, 128);
            lblSearch.Location = new Point(20, 15);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(50, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "🔍 Search";

            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Inter", 9F);
            txtSearch.Location = new Point(80, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 26);
            txtSearch.TabIndex = 1;
            txtSearch.PlaceholderText = "Search members...";
            txtSearch.TextChanged += TxtSearch_TextChanged;

            btnFilter.BackColor = Color.White;
            btnFilter.FlatAppearance.BorderSize = 1;
            btnFilter.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Inter", 9F);
            btnFilter.ForeColor = Color.FromArgb(55, 65, 81);
            btnFilter.Location = new Point(390, 10);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(90, 30);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "FILTER";
            btnFilter.Click += BtnFilter_Click;

            btnInviteMember.BackColor = Color.FromArgb(6, 182, 212);
            btnInviteMember.FlatAppearance.BorderSize = 0;
            btnInviteMember.FlatStyle = FlatStyle.Flat;
            btnInviteMember.Font = new Font("Inter", 9F, FontStyle.Bold);
            btnInviteMember.ForeColor = Color.White;
            btnInviteMember.Location = new Point(980, 10);
            btnInviteMember.Name = "btnInviteMember";
            btnInviteMember.Size = new Size(185, 30);
            btnInviteMember.TabIndex = 3;
            btnInviteMember.Text = "+ INVITE MEMBER";
            btnInviteMember.Click += BtnInviteMember_Click;

            pnlToolbar.Controls.Add(lblSearch);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(btnFilter);
            pnlToolbar.Controls.Add(btnInviteMember);

            // Data Grid
            dgvPersonnel.AllowUserToAddRows = false;
            dgvPersonnel.AllowUserToDeleteRows = false;
            dgvPersonnel.BackgroundColor = Color.White;
            dgvPersonnel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonnel.Dock = DockStyle.Fill;
            dgvPersonnel.Location = new Point(0, 130);
            dgvPersonnel.Name = "dgvPersonnel";
            dgvPersonnel.RowHeadersVisible = false;
            dgvPersonnel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonnel.Size = new Size(1200, 670);
            dgvPersonnel.TabIndex = 0;
            dgvPersonnel.CellDoubleClick += DgvPersonnel_CellDoubleClick;

            // Personnel
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1200, 800);
            Controls.Add(dgvPersonnel);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Name = "Personnel";
            Text = "LOGIMA - Team Members";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Personnel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
