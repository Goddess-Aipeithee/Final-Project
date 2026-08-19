using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Final_Project.BLL;
using Final_Project.DAL;
using Final_Project.Models;

namespace Final_Project
{
    public partial class Dashboard : Form
    {
        private int _currentUserId = 0;
        private int _currentOrganizationId = 0;
        private InventoryService _inventoryService = new InventoryService();
        private TaskService _taskService = new TaskService();
        private ActivityLogRepository _activityLogRepository = new ActivityLogRepository();

        /// <summary>
        /// Initialize Dashboard with user context
        /// </summary>
        public Dashboard(int userId = 0, int organizationId = 0)
        {
            InitializeComponent();
            _currentUserId = userId;
            _currentOrganizationId = organizationId;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                if (_currentOrganizationId <= 0)
                {
                    MessageBox.Show("No organization context. Please log in again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Load inventory statistics
                var inventoryStats = _inventoryService.GetInventoryStats(_currentOrganizationId);
                lblInventoryCount.Text = inventoryStats["Total"].ToString();
                lblLowStockCount.Text = inventoryStats["LowStock"].ToString();

                // Load task statistics
                var taskStats = _taskService.GetTaskStats(_currentOrganizationId);
                lblPendingTasksCount.Text = taskStats["Pending"].ToString();
                lblOverdueCount.Text = taskStats["Overdue"].ToString();

                // Load recent activity
                UpdateActivityLog();

                // Update greeting
                UserRepository userRepo = new UserRepository();
                User currentUser = userRepo.GetUserById(_currentUserId);
                if (currentUser != null)
                {
                    lblGreeting.Text = $"Good {GetTimeGreeting()}, {currentUser.FullName} 👋";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateActivityLog()
        {
            try
            {
                lstActivity.Items.Clear();
                var activities = _activityLogRepository.GetRecentActivities(_currentOrganizationId, 10);

                foreach (var activity in activities)
                {
                    lstActivity.Items.Add("● " + activity);
                }

                if (activities.Count == 0)
                {
                    lstActivity.Items.Add("No recent activity");
                }
            }
            catch (Exception ex)
            {
                lstActivity.Items.Clear();
                lstActivity.Items.Add("Error loading activity log: " + ex.Message);
            }
        }

        private string GetTimeGreeting()
        {
            int hour = DateTime.Now.Hour;
            if (hour < 12) return "morning";
            if (hour < 17) return "afternoon";
            return "evening";
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                // AddEditItem addForm = new AddEditItem();
                // if (addForm.ShowDialog() == DialogResult.OK)
                // {
                //     LoadDashboardData();
                // }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCreateTask_Click(object sender, EventArgs e)
        {
            try
            {
                // CreateEditTask taskForm = new CreateEditTask();
                // if (taskForm.ShowDialog() == DialogResult.OK)
                // {
                //     LoadDashboardData();
                // }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnInventory_Click(object sender, EventArgs e)
        {
            try
            {
                // InventoryList inventoryForm = new InventoryList(_currentUserId, _currentOrganizationId);
                // inventoryForm.Show();
                // this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening inventory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTasks_Click(object sender, EventArgs e)
        {
            try
            {
                // TasksList tasksForm = new TasksList(_currentUserId, _currentOrganizationId);
                // tasksForm.Show();
                // this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening tasks: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPersonnel_Click(object sender, EventArgs e)
        {
            try
            {
                // Personnel personelForm = new Personnel(_currentUserId, _currentOrganizationId);
                // personelForm.Show();
                // this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening personnel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAnalytics_Click(object sender, EventArgs e)
        {
            try
            {
                // Analytics analyticsForm = new Analytics(_currentUserId, _currentOrganizationId);
                // analyticsForm.Show();
                // this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening analytics: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            try
            {
                // Settings settingsForm = new Settings(_currentUserId, _currentOrganizationId);
                // settingsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening settings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            // Clear session
            _currentUserId = 0;
            _currentOrganizationId = 0;

            // Return to login
            UserLogin loginForm = new UserLogin();
            loginForm.Show();
            this.Close();
        }
    }
}
