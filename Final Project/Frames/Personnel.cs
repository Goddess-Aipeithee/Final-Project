using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class Personnel : Form
    {
        public Personnel()
        {
            InitializeComponent();
        }

        private void Personnel_Load(object sender, EventArgs e)
        {
            LoadTeamMembers();
        }

        private void LoadTeamMembers()
        {
            // TODO: Load team members from database
            dgvPersonnel.DataSource = GetSampleData();
        }

        private DataTable GetSampleData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Member ID");
            dt.Columns.Add("Name");
            dt.Columns.Add("Email");
            dt.Columns.Add("Role");
            dt.Columns.Add("Status");
            dt.Columns.Add("Joined Date");

            dt.Rows.Add("MBR-00001", "NJ Castañarez", "nj@company.com", "Administrator", "Active", "2024-01-15");
            dt.Rows.Add("MBR-00002", "Ana Santos", "ana@company.com", "Logistics Officer", "Active", "2024-02-10");
            dt.Rows.Add("MBR-00003", "Mark Johnson", "mark@company.com", "Warehouse Staff", "Active", "2024-02-15");
            dt.Rows.Add("MBR-00004", "John Doe", "john@company.com", "Viewer", "Active", "2024-03-01");
            dt.Rows.Add("MBR-00005", "Maria Garcia", "maria@company.com", "Logistics Officer", "Inactive", "2024-01-20");

            return dt;
        }

        private void BtnInviteMember_Click(object sender, EventArgs e)
        {
            // TODO: Open Invite Member dialog
            // InviteMember inviteForm = new InviteMember();
            // inviteForm.ShowDialog();
            // LoadTeamMembers();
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

        private void DgvPersonnel_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // TODO: Open Member Details form for editing role/permissions
                // string memberId = dgvPersonnel.Rows[e.RowIndex].Cells[0].Value.ToString();
                // MemberDetails detailsForm = new MemberDetails(memberId);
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
