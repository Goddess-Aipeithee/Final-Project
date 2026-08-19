using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class CreateEditTask : Form
    {
        private bool isEditMode = false;
        private string taskId = "";

        public CreateEditTask(string taskId = "")
        {
            InitializeComponent();
            this.taskId = taskId;
            this.isEditMode = !string.IsNullOrEmpty(taskId);
        }

        private void CreateEditTask_Load(object sender, EventArgs e)
        {
            PopulateDropdowns();

            if (isEditMode)
            {
                lblTitle.Text = "EDIT TASK";
                btnSave.Text = "UPDATE TASK";
                LoadTaskData();
            }
            else
            {
                lblTitle.Text = "CREATE TASK";
                btnSave.Text = "CREATE TASK";
            }
        }

        private void PopulateDropdowns()
        {
            // TODO: Load from database
            cmbCategory.Items.Add("Event Logistics");
            cmbCategory.Items.Add("Transportation");
            cmbCategory.Items.Add("Maintenance");
            cmbCategory.Items.Add("Administration");
            cmbCategory.SelectedIndex = 0;

            cmbPriority.Items.Add("LOW");
            cmbPriority.Items.Add("MEDIUM");
            cmbPriority.Items.Add("HIGH");
            cmbPriority.SelectedIndex = 1;

            cmbAssignedPerson.Items.Add("NJ Castañarez");
            cmbAssignedPerson.Items.Add("Ana");
            cmbAssignedPerson.Items.Add("Mark");
            cmbAssignedPerson.Items.Add("John");
            cmbAssignedPerson.SelectedIndex = 0;

            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Completed");
            cmbStatus.SelectedIndex = 0;
        }

        private void LoadTaskData()
        {
            // TODO: Load from database
            txtTaskName.Text = "Booth Setup";
            cmbCategory.SelectedIndex = 0;
            txtLocation.Text = "Engineering Building";
            cmbPriority.SelectedIndex = 2;
            dtpDeadline.Value = DateTime.Now.AddDays(5);
            cmbAssignedPerson.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            txtDescription.Text = "Prepare booth materials and equipment.";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            // TODO: Save to database
            string taskName = txtTaskName.Text;
            string category = cmbCategory.SelectedItem.ToString();
            string location = txtLocation.Text;
            string priority = cmbPriority.SelectedItem.ToString();
            DateTime deadline = dtpDeadline.Value;
            string assignedTo = cmbAssignedPerson.SelectedItem.ToString();
            string status = cmbStatus.SelectedItem.ToString();
            string description = txtDescription.Text;

            MessageBox.Show(isEditMode ? "Task updated successfully!" : "Task created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (txtTaskName.Text.Length == 0)
            {
                MessageBox.Show("Please enter task name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpDeadline.Value < DateTime.Now)
            {
                MessageBox.Show("Deadline cannot be in the past.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
