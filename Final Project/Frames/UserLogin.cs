using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Final_Project.BLL;
using Final_Project.Models;

namespace Final_Project
{
    public partial class UserLogin : Form
    {
        private AuthenticationService _authService = new AuthenticationService();
        private int _currentUserId = 0;
        private int _currentOrganizationId = 0;

        public UserLogin()
        {
            InitializeComponent();
        }

        private void UserLogin_Load(object sender, EventArgs e)
        {
            // Test database connection
            TestDatabaseConnection();

            // Load sample data if needed
            LoadSampleDataIfNeeded();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtEmail.Text.Trim();
                string password = txtPassword.Text;

                if (username.Length == 0 || password.Length == 0)
                {
                    MessageBox.Show("Please enter username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Call authentication service
                AuthenticationResult result = _authService.Login(username, password);

                if (result.IsSuccess)
                {
                    _currentUserId = result.User.UserId;
                    _currentOrganizationId = result.OrganizationId ?? 0;

                    MessageBox.Show($"Welcome, {result.User.FullName}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open Dashboard
                    Dashboard dashboard = new Dashboard(_currentUserId, _currentOrganizationId);
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show(result.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LnkCreateAccount_Click(object sender, EventArgs e)
        {
            try
            {
                CreateAccount createAccount = new CreateAccount();
                createAccount.ShowDialog(this);
                // After account is created, user can try logging in
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening account creation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Test database connection
        /// </summary>
        private void TestDatabaseConnection()
        {
            try
            {
                DAL.DatabaseProvider dbProvider = DAL.DatabaseProvider.Instance;
                if (dbProvider.TestConnection())
                {
                    // Connection successful
                    this.Text = "LOGIMA - Logistics Management System (Connected)";
                }
                else
                {
                    MessageBox.Show("Unable to connect to database. Please check your connection settings.", 
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load sample data if database is empty
        /// </summary>
        private void LoadSampleDataIfNeeded()
        {
            try
            {
                // Check if sample user exists
                DAL.UserRepository userRepo = new DAL.UserRepository();
                User user = userRepo.GetUserByUsername("nj_castanarez");

                if (user == null)
                {
                    DialogResult result = MessageBox.Show(
                        "No sample data found. Would you like to load sample data for testing?",
                        "Load Sample Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        Utilities.DataLoader loader = new Utilities.DataLoader();
                        loader.LoadSampleData();
                        MessageBox.Show("Sample data loaded successfully. You can now login with:\nUsername: nj_castanarez\nPassword: password123",
                            "Sample Data Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't block login
                Console.WriteLine($"Error loading sample data: {ex.Message}");
            }
        }
    }
}
