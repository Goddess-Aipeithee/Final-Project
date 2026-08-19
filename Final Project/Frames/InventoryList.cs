using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class InventoryList : Form
    {
        public InventoryList()
        {
            InitializeComponent();
        }

        private void InventoryList_Load(object sender, EventArgs e)
        {
            LoadInventory();
        }

        private void LoadInventory()
        {
            // TODO: Load inventory from database
            dgvInventory.DataSource = GetSampleData();
        }

        private DataTable GetSampleData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Item ID");
            dt.Columns.Add("Item Name");
            dt.Columns.Add("Category");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Price");
            dt.Columns.Add("Status");

            dt.Rows.Add("INV-00142", "Bond Paper A4", "Supplies", "250", "₱5.00", "Available");
            dt.Rows.Add("INV-00143", "USB Cable", "Equipment", "12", "₱80.00", "Low Stock");
            dt.Rows.Add("INV-00144", "Mouse", "Equipment", "0", "₱450", "Out of Stock");
            dt.Rows.Add("INV-00145", "Ink Cartridge", "Supplies", "8", "₱200.00", "Low Stock");
            dt.Rows.Add("INV-00146", "Monitor Stand", "Equipment", "45", "₱1,200.00", "Available");

            return dt;
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            // TODO: Open Add Item form
            // AddEditItem addForm = new AddEditItem();
            // addForm.ShowDialog();
            // LoadInventory();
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

        private void DgvInventory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // TODO: Open Item Details form
                // string itemId = dgvInventory.Rows[e.RowIndex].Cells[0].Value.ToString();
                // ItemDetails detailsForm = new ItemDetails(itemId);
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
