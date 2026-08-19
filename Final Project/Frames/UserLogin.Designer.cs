namespace Final_Project
{
    partial class UserLogin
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
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkRemember;
        private LinkLabel lnkForgotPassword;
        private Button btnLogin;
        private LinkLabel lnkCreateAccount;
        private Label lblDontHave;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkRemember = new CheckBox();
            lnkForgotPassword = new LinkLabel();
            btnLogin = new Button();
            lnkCreateAccount = new LinkLabel();
            lblDontHave = new Label();

            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Montserrat", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(6, 182, 212);
            lblTitle.Location = new Point(450, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "LOGIMA";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Inter", 12F);
            lblSubtitle.ForeColor = Color.FromArgb(55, 65, 81);
            lblSubtitle.Location = new Point(400, 100);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(400, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Logistics Management";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblWelcome
            Label lblWelcome = new Label();
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Inter", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(31, 41, 55);
            lblWelcome.Location = new Point(400, 160);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(400, 35);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Welcome Back!";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;

            // lblEmail
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Inter", 11F);
            lblEmail.ForeColor = Color.FromArgb(55, 65, 81);
            lblEmail.Location = new Point(350, 220);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 20);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "EMAIL";

            // txtEmail
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Inter", 10F);
            txtEmail.Location = new Point(350, 245);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(500, 28);
            txtEmail.TabIndex = 4;
            txtEmail.PlaceholderText = "your@email.com";

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Inter", 11F);
            lblPassword.ForeColor = Color.FromArgb(55, 65, 81);
            lblPassword.Location = new Point(350, 290);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 20);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "PASSWORD";

            // txtPassword
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Inter", 10F);
            txtPassword.Location = new Point(350, 315);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(500, 28);
            txtPassword.TabIndex = 6;
            txtPassword.PlaceholderText = "Enter your password";

            // chkRemember
            chkRemember.AutoSize = true;
            chkRemember.Font = new Font("Inter", 9F);
            chkRemember.ForeColor = Color.FromArgb(75, 85, 99);
            chkRemember.Location = new Point(350, 360);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(120, 20);
            chkRemember.TabIndex = 7;
            chkRemember.Text = "Remember me";
            chkRemember.UseVisualStyleBackColor = true;

            // lnkForgotPassword
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.Font = new Font("Inter", 9F);
            lnkForgotPassword.LinkColor = Color.FromArgb(6, 182, 212);
            lnkForgotPassword.Location = new Point(700, 360);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(150, 15);
            lnkForgotPassword.TabIndex = 8;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Forgot password?";

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(6, 182, 212);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Inter", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(450, 410);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 45);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "LOG IN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;

            // lblDontHave
            lblDontHave.AutoSize = true;
            lblDontHave.Font = new Font("Inter", 9F);
            lblDontHave.ForeColor = Color.FromArgb(75, 85, 99);
            lblDontHave.Location = new Point(420, 480);
            lblDontHave.Name = "lblDontHave";
            lblDontHave.Size = new Size(150, 15);
            lblDontHave.TabIndex = 10;
            lblDontHave.Text = "Don't have an account?";

            // lnkCreateAccount
            lnkCreateAccount.AutoSize = true;
            lnkCreateAccount.Font = new Font("Inter", 9F, FontStyle.Bold);
            lnkCreateAccount.LinkColor = Color.FromArgb(6, 182, 212);
            lnkCreateAccount.Location = new Point(580, 480);
            lnkCreateAccount.Name = "lnkCreateAccount";
            lnkCreateAccount.Size = new Size(80, 15);
            lnkCreateAccount.TabIndex = 11;
            lnkCreateAccount.TabStop = true;
            lnkCreateAccount.Text = "Create one";
            lnkCreateAccount.Click += LnkCreateAccount_Click;

            // UserLogin
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1200, 800);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblWelcome);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(chkRemember);
            Controls.Add(lnkForgotPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblDontHave);
            Controls.Add(lnkCreateAccount);
            Name = "UserLogin";
            Text = "LOGIMA - Logistics Management System";
            StartPosition = FormStartPosition.CenterScreen;
            Load += UserLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}