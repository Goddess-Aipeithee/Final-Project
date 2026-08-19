using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class TasksList : Form
    {
        public TasksList()
        {
            InitializeComponent();
        }

        private void TasksList_Load(object sender, EventArgs e)
        {
            LoadTasks();
        }

        private void LoadTasks()
        {
            // TODO: Load tasks from database
            dgvTasks.DataSource = GetSampleData();
        }

        private DataTable GetSampleData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Task ID");
            dt.Columns.Add("Task Name");
            dt.Columns.Add("Category");
            dt.Columns.Add("Assigned To");
            dt.Columns.Add("Deadline");
            dt.Columns.Add("Priority");
            dt.Columns.Add("Status");

            dt.Rows.Add("TSK-00142", "Booth Setup", "Event Logistics", "NJ", "Aug 20", "HIGH", "Pending");
            dt.Rows.Add("TSK-00143", "Equipment Delivery", "Transportation", "Mark", "Aug 21", "MEDIUM", "In Progress");
            dt.Rows.Add("TSK-00144", "Distribution", "Event Logistics", "Ana", "Aug 22", "LOW", "Completed");
            dt.Rows.Add("TSK-00145", "Inventory Audit", "Maintenance", "John", "Aug 25", "HIGH", "Pending");
            dt.Rows.Add("TSK-00146", "Staff Training", "Administration", "Maria", "Aug 23", "MEDIUM", "In Progress");

            return dt;
        }

        private void BtnCreateTask_Click(object sender, EventArgs e)
        {
            // TODO: Open Create Task form
            // CreateEditTask taskForm = new CreateEditTask();
            // taskForm.ShowDialog();
            // LoadTasks();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            // TODO: Show filter options
            MessageBox.Show("Filter functionality coming soon.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            // TODO: Implement live search
        }

        private void DgvTasks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // TODO: Open Task Details form
                // string taskId = dgvTasks.Rows[e.RowIndex].Cells[0].Value.ToString();
                // TaskDetails detailsForm = new TaskDetails(taskId);
                // detailsForm.ShowDialog();
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            // TODO: Return to Dashboard
            // this.Hide();
        }
    }
}
