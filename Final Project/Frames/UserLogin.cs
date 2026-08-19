using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class UserLogin : Form
    {
        public UserLogin()
        {
            InitializeComponent();
        }

        private void UserLogin_Load(object sender, EventArgs e)
        {
            // Initialize login form
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // TODO: Implement login logic
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            if (email.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Please enter email and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TODO: Call database to validate credentials
            // For now, show success message
            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // TODO: Open Dashboard form
            // Dashboard dashboard = new Dashboard();
            // dashboard.Show();
            // this.Hide();
        }

        private void LnkCreateAccount_Click(object sender, EventArgs e)
        {
            // TODO: Open CreateAccount form
            // CreateAccount createAccount = new CreateAccount();
            // createAccount.Show();
            // this.Hide();
        }
    }
}
