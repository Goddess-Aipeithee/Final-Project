using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            // TODO: Load data from database
            // For now, display placeholder data
            lblInventoryCount.Text = "284";
            lblLowStockCount.Text = "8";
            lblPendingTasksCount.Text = "21";
            lblOverdueCount.Text = "3";

            UpdateActivityLog();
        }

        private void UpdateActivityLog()
        {
            lstActivity.Items.Clear();
            // TODO: Load from database
            lstActivity.Items.Add("● Bond Paper inventory updated - 2 minutes ago");
            lstActivity.Items.Add("● Equipment Delivery task completed - 15 minutes ago");
            lstActivity.Items.Add("● USB Cable added to inventory - 1 hour ago");
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            // TODO: Open Add Item form
            // AddEditItem addForm = new AddEditItem();
            // addForm.ShowDialog();
            // LoadDashboardData();
        }

        private void BtnCreateTask_Click(object sender, EventArgs e)
        {
            // TODO: Open Create Task form
            // CreateEditTask taskForm = new CreateEditTask();
            // taskForm.ShowDialog();
            // LoadDashboardData();
        }

        private void BtnInventory_Click(object sender, EventArgs e)
        {
            // TODO: Open Inventory List form
            // InventoryList inventoryForm = new InventoryList();
            // inventoryForm.Show();
            // this.Hide();
        }

        private void BtnTasks_Click(object sender, EventArgs e)
        {
            // TODO: Open Tasks form
            // TasksList tasksForm = new TasksList();
            // tasksForm.Show();
            // this.Hide();
        }

        private void BtnPersonnel_Click(object sender, EventArgs e)
        {
            // TODO: Open Personnel form
            // Personnel personelForm = new Personnel();
            // personelForm.Show();
            // this.Hide();
        }

        private void BtnAnalytics_Click(object sender, EventArgs e)
        {
            // TODO: Open Analytics form
            // Analytics analyticsForm = new Analytics();
            // analyticsForm.Show();
            // this.Hide();
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            // TODO: Open Settings form
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            // TODO: Clear session data
            UserLogin loginForm = new UserLogin();
            loginForm.Show();
            this.Close();
        }
    }
}
