namespace Final_Project
{
    partial class CreateAccount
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
        private Label lblName;
        private TextBox txtName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Button btnCreateAccount;
        private LinkLabel lnkSignIn;
        public TextBox txtConfirmPassword_public { get { return txtConfirmPassword; } }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            btnCreateAccount = new Button();
            lnkSignIn = new LinkLabel();

            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Montserrat", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(6, 182, 212);
            lblTitle.Location = new Point(400, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "LOGIMA";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Inter", 12F);
            lblSubtitle.ForeColor = Color.FromArgb(55, 65, 81);
            lblSubtitle.Location = new Point(300, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(600, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Create Your Account";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblDescription
            Label lblDescription = new Label();
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Inter", 10F);
            lblDescription.ForeColor = Color.FromArgb(107, 114, 128);
            lblDescription.Location = new Point(300, 110);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(600, 25);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Create an account to get started with LOGIMA.";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;

            // lblName
            lblName.AutoSize = true;
            lblName.Font = new Font("Inter", 10F);
            lblName.ForeColor = Color.FromArgb(55, 65, 81);
            lblName.Location = new Point(300, 160);
            lblName.Name = "lblName";
            lblName.Size = new Size(40, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Name";

            // txtName
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Inter", 10F);
            txtName.Location = new Point(300, 185);
            txtName.Name = "txtName";
            txtName.Size = new Size(600, 28);
            txtName.TabIndex = 4;
            txtName.PlaceholderText = "Full Name";

            // lblEmail
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Inter", 10F);
            lblEmail.ForeColor = Color.FromArgb(55, 65, 81);
            lblEmail.Location = new Point(300, 220);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(45, 20);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email";

            // txtEmail
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Inter", 10F);
            txtEmail.Location = new Point(300, 245);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(600, 28);
            txtEmail.TabIndex = 6;
            txtEmail.PlaceholderText = "your@email.com";

            // lblUsername
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Inter", 10F);
            lblUsername.ForeColor = Color.FromArgb(55, 65, 81);
            lblUsername.Location = new Point(300, 280);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(70, 20);
            lblUsername.TabIndex = 7;
            lblUsername.Text = "Username";

            // txtUsername
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Inter", 10F);
            txtUsername.Location = new Point(300, 305);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(600, 28);
            txtUsername.TabIndex = 8;
            txtUsername.PlaceholderText = "Choose a username";

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Inter", 10F);
            lblPassword.ForeColor = Color.FromArgb(55, 65, 81);
            lblPassword.Location = new Point(300, 340);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 20);
            lblPassword.TabIndex = 9;
            lblPassword.Text = "Password";

            // txtPassword
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Inter", 10F);
            txtPassword.Location = new Point(300, 365);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(600, 28);
            txtPassword.TabIndex = 10;
            txtPassword.PlaceholderText = "At least 8 characters";

            // lblConfirmPassword
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Inter", 10F);
            lblConfirmPassword.ForeColor = Color.FromArgb(55, 65, 81);
            lblConfirmPassword.Location = new Point(300, 400);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(120, 20);
            lblConfirmPassword.TabIndex = 11;
            lblConfirmPassword.Text = "Confirm Password";

            // txtConfirmPassword
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Inter", 10F);
            txtConfirmPassword.Location = new Point(300, 425);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.Size = new Size(600, 28);
            txtConfirmPassword.TabIndex = 12;
            txtConfirmPassword.PlaceholderText = "Re-enter your password";

            // btnCreateAccount
            btnCreateAccount.BackColor = Color.FromArgb(6, 182, 212);
            btnCreateAccount.FlatAppearance.BorderSize = 0;
            btnCreateAccount.FlatStyle = FlatStyle.Flat;
            btnCreateAccount.Font = new Font("Inter", 11F, FontStyle.Bold);
            btnCreateAccount.ForeColor = Color.White;
            btnCreateAccount.Location = new Point(400, 480);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(400, 45);
            btnCreateAccount.TabIndex = 13;
            btnCreateAccount.Text = "CREATE ACCOUNT";
            btnCreateAccount.UseVisualStyleBackColor = false;
            btnCreateAccount.Click += BtnCreateAccount_Click;

            // lblAlreadyHave
            Label lblAlreadyHave = new Label();
            lblAlreadyHave.AutoSize = true;
            lblAlreadyHave.Font = new Font("Inter", 9F);
            lblAlreadyHave.ForeColor = Color.FromArgb(75, 85, 99);
            lblAlreadyHave.Location = new Point(420, 545);
            lblAlreadyHave.Name = "lblAlreadyHave";
            lblAlreadyHave.Size = new Size(150, 15);
            lblAlreadyHave.TabIndex = 14;
            lblAlreadyHave.Text = "Already have an account?";

            // lnkSignIn
            lnkSignIn.AutoSize = true;
            lnkSignIn.Font = new Font("Inter", 9F, FontStyle.Bold);
            lnkSignIn.LinkColor = Color.FromArgb(6, 182, 212);
            lnkSignIn.Location = new Point(580, 545);
            lnkSignIn.Name = "lnkSignIn";
            lnkSignIn.Size = new Size(60, 15);
            lnkSignIn.TabIndex = 15;
            lnkSignIn.TabStop = true;
            lnkSignIn.Text = "Sign In";
            lnkSignIn.Click += LnkSignIn_Click;

            // CreateAccount
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1200, 800);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblDescription);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(btnCreateAccount);
            Controls.Add(lblAlreadyHave);
            Controls.Add(lnkSignIn);
            Name = "CreateAccount";
            Text = "LOGIMA - Create Account";
            StartPosition = FormStartPosition.CenterScreen;
            Load += CreateAccount_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
