namespace Final_Project
{
    partial class JoinCreateTeam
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

        private Panel pnlJoinTeam;
        private Panel pnlCreateTeam;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtInvitationCode;
        private TextBox txtOrgName;
        private TextBox txtDescription;
        private Button btnJoinTeam;
        private Button btnCreateTeam;
        private Button btnSubmitJoin;
        private Button btnSubmitCreate;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlJoinTeam = new Panel();
            pnlCreateTeam = new Panel();
            btnJoinTeam = new Button();
            btnCreateTeam = new Button();
            txtInvitationCode = new TextBox();
            txtOrgName = new TextBox();
            txtDescription = new TextBox();
            btnSubmitJoin = new Button();
            btnSubmitCreate = new Button();

            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Montserrat", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(6, 182, 212);
            lblTitle.Location = new Point(300, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "WELCOME TO LOGIMA";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Inter", 12F);
            lblSubtitle.ForeColor = Color.FromArgb(55, 65, 81);
            lblSubtitle.Location = new Point(250, 85);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(700, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "How would you like to get started?";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // btnJoinTeam
            btnJoinTeam.BackColor = Color.White;
            btnJoinTeam.FlatAppearance.BorderSize = 1;
            btnJoinTeam.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnJoinTeam.FlatStyle = FlatStyle.Flat;
            btnJoinTeam.Font = new Font("Inter", 12F, FontStyle.Bold);
            btnJoinTeam.ForeColor = Color.FromArgb(6, 182, 212);
            btnJoinTeam.Location = new Point(250, 180);
            btnJoinTeam.Name = "btnJoinTeam";
            btnJoinTeam.Size = new Size(350, 150);
            btnJoinTeam.TabIndex = 2;
            btnJoinTeam.Text = "JOIN TEAM\r\n\r\nJoin an existing organization using an invitation code";
            btnJoinTeam.UseVisualStyleBackColor = false;
            btnJoinTeam.Click += BtnJoinTeam_Click;

            // btnCreateTeam
            btnCreateTeam.BackColor = Color.White;
            btnCreateTeam.FlatAppearance.BorderSize = 1;
            btnCreateTeam.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCreateTeam.FlatStyle = FlatStyle.Flat;
            btnCreateTeam.Font = new Font("Inter", 12F, FontStyle.Bold);
            btnCreateTeam.ForeColor = Color.FromArgb(6, 182, 212);
            btnCreateTeam.Location = new Point(600, 180);
            btnCreateTeam.Name = "btnCreateTeam";
            btnCreateTeam.Size = new Size(350, 150);
            btnCreateTeam.TabIndex = 3;
            btnCreateTeam.Text = "CREATE TEAM\r\n\r\nCreate a new logistics organization";
            btnCreateTeam.UseVisualStyleBackColor = false;
            btnCreateTeam.Click += BtnCreateTeam_Click;

            // pnlJoinTeam
            pnlJoinTeam.Location = new Point(250, 180);
            pnlJoinTeam.Name = "pnlJoinTeam";
            pnlJoinTeam.Size = new Size(700, 450);
            pnlJoinTeam.TabIndex = 4;
            pnlJoinTeam.Visible = false;

            Label lblJoinTeamTitle = new Label();
            lblJoinTeamTitle.AutoSize = true;
            lblJoinTeamTitle.Font = new Font("Inter", 14F, FontStyle.Bold);
            lblJoinTeamTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblJoinTeamTitle.Location = new Point(0, 0);
            lblJoinTeamTitle.Name = "lblJoinTeamTitle";
            lblJoinTeamTitle.Size = new Size(350, 30);
            lblJoinTeamTitle.TabIndex = 0;
            lblJoinTeamTitle.Text = "JOIN AN ORGANIZATION";

            Label lblCodeLabel = new Label();
            lblCodeLabel.AutoSize = true;
            lblCodeLabel.Font = new Font("Inter", 10F);
            lblCodeLabel.ForeColor = Color.FromArgb(55, 65, 81);
            lblCodeLabel.Location = new Point(0, 50);
            lblCodeLabel.Name = "lblCodeLabel";
            lblCodeLabel.Size = new Size(300, 20);
            lblCodeLabel.TabIndex = 1;
            lblCodeLabel.Text = "Enter your organization's invitation code.";

            txtInvitationCode.BorderStyle = BorderStyle.FixedSingle;
            txtInvitationCode.Font = new Font("Inter", 10F);
            txtInvitationCode.Location = new Point(0, 80);
            txtInvitationCode.Name = "txtInvitationCode";
            txtInvitationCode.Size = new Size(700, 28);
            txtInvitationCode.TabIndex = 2;
            txtInvitationCode.PlaceholderText = "e.g., LGM-7X42K";

            btnSubmitJoin.BackColor = Color.FromArgb(6, 182, 212);
            btnSubmitJoin.FlatAppearance.BorderSize = 0;
            btnSubmitJoin.FlatStyle = FlatStyle.Flat;
            btnSubmitJoin.Font = new Font("Inter", 11F, FontStyle.Bold);
            btnSubmitJoin.ForeColor = Color.White;
            btnSubmitJoin.Location = new Point(200, 150);
            btnSubmitJoin.Name = "btnSubmitJoin";
            btnSubmitJoin.Size = new Size(300, 45);
            btnSubmitJoin.TabIndex = 3;
            btnSubmitJoin.Text = "SEND JOIN REQUEST";
            btnSubmitJoin.UseVisualStyleBackColor = false;
            btnSubmitJoin.Click += BtnSubmitJoin_Click;

            pnlJoinTeam.Controls.Add(lblJoinTeamTitle);
            pnlJoinTeam.Controls.Add(lblCodeLabel);
            pnlJoinTeam.Controls.Add(txtInvitationCode);
            pnlJoinTeam.Controls.Add(btnSubmitJoin);

            // pnlCreateTeam
            pnlCreateTeam.Location = new Point(250, 180);
            pnlCreateTeam.Name = "pnlCreateTeam";
            pnlCreateTeam.Size = new Size(700, 450);
            pnlCreateTeam.TabIndex = 5;
            pnlCreateTeam.Visible = false;

            Label lblCreateTeamTitle = new Label();
            lblCreateTeamTitle.AutoSize = true;
            lblCreateTeamTitle.Font = new Font("Inter", 14F, FontStyle.Bold);
            lblCreateTeamTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblCreateTeamTitle.Location = new Point(0, 0);
            lblCreateTeamTitle.Name = "lblCreateTeamTitle";
            lblCreateTeamTitle.Size = new Size(350, 30);
            lblCreateTeamTitle.TabIndex = 0;
            lblCreateTeamTitle.Text = "CREATE YOUR ORGANIZATION";

            Label lblOrgNameLabel = new Label();
            lblOrgNameLabel.AutoSize = true;
            lblOrgNameLabel.Font = new Font("Inter", 10F);
            lblOrgNameLabel.ForeColor = Color.FromArgb(55, 65, 81);
            lblOrgNameLabel.Location = new Point(0, 50);
            lblOrgNameLabel.Name = "lblOrgNameLabel";
            lblOrgNameLabel.Size = new Size(120, 20);
            lblOrgNameLabel.TabIndex = 1;
            lblOrgNameLabel.Text = "Organization Name";

            txtOrgName.BorderStyle = BorderStyle.FixedSingle;
            txtOrgName.Font = new Font("Inter", 10F);
            txtOrgName.Location = new Point(0, 75);
            txtOrgName.Name = "txtOrgName";
            txtOrgName.Size = new Size(700, 28);
            txtOrgName.TabIndex = 2;
            txtOrgName.PlaceholderText = "e.g., ICPEP-SE UM Davao";

            Label lblDescLabel = new Label();
            lblDescLabel.AutoSize = true;
            lblDescLabel.Font = new Font("Inter", 10F);
            lblDescLabel.ForeColor = Color.FromArgb(55, 65, 81);
            lblDescLabel.Location = new Point(0, 115);
            lblDescLabel.Name = "lblDescLabel";
            lblDescLabel.Size = new Size(80, 20);
            lblDescLabel.TabIndex = 3;
            lblDescLabel.Text = "Description";

            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Inter", 10F);
            txtDescription.Location = new Point(0, 140);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(700, 80);
            txtDescription.TabIndex = 4;
            txtDescription.PlaceholderText = "Brief description of your organization";

            btnSubmitCreate.BackColor = Color.FromArgb(6, 182, 212);
            btnSubmitCreate.FlatAppearance.BorderSize = 0;
            btnSubmitCreate.FlatStyle = FlatStyle.Flat;
            btnSubmitCreate.Font = new Font("Inter", 11F, FontStyle.Bold);
            btnSubmitCreate.ForeColor = Color.White;
            btnSubmitCreate.Location = new Point(200, 250);
            btnSubmitCreate.Name = "btnSubmitCreate";
            btnSubmitCreate.Size = new Size(300, 45);
            btnSubmitCreate.TabIndex = 5;
            btnSubmitCreate.Text = "CREATE ORGANIZATION";
            btnSubmitCreate.UseVisualStyleBackColor = false;
            btnSubmitCreate.Click += BtnSubmitCreate_Click;

            pnlCreateTeam.Controls.Add(lblCreateTeamTitle);
            pnlCreateTeam.Controls.Add(lblOrgNameLabel);
            pnlCreateTeam.Controls.Add(txtOrgName);
            pnlCreateTeam.Controls.Add(lblDescLabel);
            pnlCreateTeam.Controls.Add(txtDescription);
            pnlCreateTeam.Controls.Add(btnSubmitCreate);

            // JoinCreateTeam
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1200, 800);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(btnJoinTeam);
            Controls.Add(btnCreateTeam);
            Controls.Add(pnlJoinTeam);
            Controls.Add(pnlCreateTeam);
            Name = "JoinCreateTeam";
            Text = "LOGIMA - Join or Create Team";
            StartPosition = FormStartPosition.CenterScreen;
            Load += JoinCreateTeam_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
