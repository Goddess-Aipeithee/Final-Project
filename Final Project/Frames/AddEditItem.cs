using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class AddEditItem : Form
    {
        private bool isEditMode = false;
        private string itemId = "";

        public AddEditItem(string itemId = "")
        {
            InitializeComponent();
            this.itemId = itemId;
            this.isEditMode = !string.IsNullOrEmpty(itemId);
        }

        private void AddEditItem_Load(object sender, EventArgs e)
        {
            PopulateCategories();

            if (isEditMode)
            {
                lblTitle.Text = "EDIT INVENTORY ITEM";
                btnSave.Text = "UPDATE ITEM";
                LoadItemData();
            }
            else
            {
                lblTitle.Text = "ADD INVENTORY ITEM";
                btnSave.Text = "SAVE ITEM";
            }
        }

        private void PopulateCategories()
        {
            // TODO: Load categories from database
            cmbCategory.Items.Add("Equipment");
            cmbCategory.Items.Add("Supplies");
            cmbCategory.Items.Add("Documents");
            cmbCategory.Items.Add("Transportation");
            cmbCategory.Items.Add("Others");
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadItemData()
        {
            // TODO: Load item data from database using itemId
            // For now, show placeholder
            txtItemName.Text = "Bond Paper A4";
            cmbCategory.SelectedIndex = 1;
            txtQuantity.Text = "250";
            txtUnit.Text = "Pack";
            txtPrice.Text = "5.00";
            txtMinStock.Text = "100";
            txtLocation.Text = "Storage Room A";
            cmbAssignedPerson.Text = "NJ Castañarez";
            txtDescription.Text = "A4 bond paper for printing";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            // TODO: Save to database
            string itemName = txtItemName.Text;
            string category = cmbCategory.SelectedItem.ToString();
            int quantity = int.Parse(txtQuantity.Text);
            string unit = txtUnit.Text;
            decimal price = decimal.Parse(txtPrice.Text);
            int minStock = int.Parse(txtMinStock.Text);
            string location = txtLocation.Text;
            string assignedPerson = cmbAssignedPerson.Text;
            string description = txtDescription.Text;

            MessageBox.Show(isEditMode ? "Item updated successfully!" : "Item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (txtItemName.Text.Length == 0)
            {
                MessageBox.Show("Please enter item name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtQuantity.Text.Length == 0 || !int.TryParse(txtQuantity.Text, out _))
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtPrice.Text.Length == 0 || !decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtMinStock.Text.Length == 0 || !int.TryParse(txtMinStock.Text, out _))
            {
                MessageBox.Show("Please enter a valid minimum stock.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
