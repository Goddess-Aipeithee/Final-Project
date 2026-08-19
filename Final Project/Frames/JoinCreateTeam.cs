using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class JoinCreateTeam : Form
    {
        public JoinCreateTeam()
        {
            InitializeComponent();
        }

        private void JoinCreateTeam_Load(object sender, EventArgs e)
        {
            // Initialize form
        }

        private void BtnJoinTeam_Click(object sender, EventArgs e)
        {
            // Show join team panel
            pnlJoinTeam.Visible = true;
            pnlCreateTeam.Visible = false;
        }

        private void BtnCreateTeam_Click(object sender, EventArgs e)
        {
            // Show create team panel
            pnlJoinTeam.Visible = false;
            pnlCreateTeam.Visible = true;
        }

        private void BtnSubmitJoin_Click(object sender, EventArgs e)
        {
            string invitationCode = txtInvitationCode.Text.Trim();

            if (invitationCode.Length == 0)
            {
                MessageBox.Show("Please enter an invitation code.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TODO: Verify invitation code in database
            // TODO: Send join request to organization admin
            MessageBox.Show("Your request to join has been sent to the administrator.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // TODO: Return to login or show pending approval screen
        }

        private void BtnSubmitCreate_Click(object sender, EventArgs e)
        {
            string organizationName = txtOrgName.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (organizationName.Length == 0)
            {
                MessageBox.Show("Please enter an organization name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TODO: Create new organization in database
            // TODO: Generate team code
            // TODO: Make current user administrator
            MessageBox.Show($"Organization '{organizationName}' created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // TODO: Open Dashboard
        }
    }
}
