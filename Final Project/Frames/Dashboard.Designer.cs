namespace Final_Project
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private Panel pnlHeader;
        private Label lblGreeting;
        private Button btnLogout;
        private Panel pnlSidebar;
        private Button btnInventory;
        private Button btnTasks;
        private Button btnPersonnel;
        private Button btnAnalytics;
        private Button btnSettings;
        private Panel pnlMain;
        private Panel pnlKPICards;
        private Panel pnlCard1;
        private Label lblInventoryTitle;
        private Label lblInventoryCount;
        private Panel pnlCard2;
        private Label lblLowStockTitle;
        private Label lblLowStockCount;
        private Panel pnlCard3;
        private Label lblPendingTasksTitle;
        private Label lblPendingTasksCount;
        private Panel pnlCard4;
        private Label lblOverdueTitle;
        private Label lblOverdueCount;
        private Panel pnlQuickActions;
        private Button btnAddItem;
        private Button btnCreateTask;
        private Button btnStockIn;
        private ListBox lstActivity;

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblGreeting = new Label();
            btnLogout = new Button();
            pnlSidebar = new Panel();
            btnInventory = new Button();
            btnTasks = new Button();
            btnPersonnel = new Button();
            btnAnalytics = new Button();
            btnSettings = new Button();
            pnlMain = new Panel();
            pnlKPICards = new Panel();
            pnlCard1 = new Panel();
            lblInventoryTitle = new Label();
            lblInventoryCount = new Label();
            pnlCard2 = new Panel();
            lblLowStockTitle = new Label();
            lblLowStockCount = new Label();
            pnlCard3 = new Panel();
            lblPendingTasksTitle = new Label();
            lblPendingTasksCount = new Label();
            pnlCard4 = new Panel();
            lblOverdueTitle = new Label();
            lblOverdueCount = new Label();
            pnlQuickActions = new Panel();
            btnAddItem = new Button();
            btnCreateTask = new Button();
            btnStockIn = new Button();
            lstActivity = new ListBox();

            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20);

            lblGreeting.AutoSize = true;
            lblGreeting.Font = new Font("Inter", 14F, FontStyle.Bold);
            lblGreeting.ForeColor = Color.FromArgb(31, 41, 55);
            lblGreeting.Location = new Point(20, 20);
            lblGreeting.Name = "lblGreeting";
            lblGreeting.Size = new Size(300, 25);
            lblGreeting.TabIndex = 0;
            lblGreeting.Text = "Good morning, User 👋";

            btnLogout.BackColor = Color.FromArgb(239, 68, 68);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Inter", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1090, 20);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(90, 35);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;

            pnlHeader.Controls.Add(lblGreeting);
            pnlHeader.Controls.Add(btnLogout);

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(249, 250, 251);
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 160;
            pnlSidebar.Padding = new Padding(10);
            pnlSidebar.Name = "pnlSidebar";

            Label lblLogo = new Label();
            lblLogo.Font = new Font("Montserrat", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(6, 182, 212);
            lblLogo.Location = new Point(10, 10);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(140, 35);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "LOGIMA";

            btnInventory.BackColor = Color.White;
            btnInventory.FlatAppearance.BorderSize = 0;
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Inter", 9F);
            btnInventory.ForeColor = Color.FromArgb(55, 65, 81);
            btnInventory.Location = new Point(10, 60);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(140, 35);
            btnInventory.TabIndex = 1;
            btnInventory.Text = "📦 Inventory";
            btnInventory.TextAlign = ContentAlignment.MiddleLeft;
            btnInventory.Click += BtnInventory_Click;

            btnTasks.BackColor = Color.White;
            btnTasks.FlatAppearance.BorderSize = 0;
            btnTasks.FlatStyle = FlatStyle.Flat;
            btnTasks.Font = new Font("Inter", 9F);
            btnTasks.ForeColor = Color.FromArgb(55, 65, 81);
            btnTasks.Location = new Point(10, 105);
            btnTasks.Name = "btnTasks";
            btnTasks.Size = new Size(140, 35);
            btnTasks.TabIndex = 2;
            btnTasks.Text = "✓ Tasks";
            btnTasks.TextAlign = ContentAlignment.MiddleLeft;
            btnTasks.Click += BtnTasks_Click;

            btnPersonnel.BackColor = Color.White;
            btnPersonnel.FlatAppearance.BorderSize = 0;
            btnPersonnel.FlatStyle = FlatStyle.Flat;
            btnPersonnel.Font = new Font("Inter", 9F);
            btnPersonnel.ForeColor = Color.FromArgb(55, 65, 81);
            btnPersonnel.Location = new Point(10, 150);
            btnPersonnel.Name = "btnPersonnel";
            btnPersonnel.Size = new Size(140, 35);
            btnPersonnel.TabIndex = 3;
            btnPersonnel.Text = "👥 Personnel";
            btnPersonnel.TextAlign = ContentAlignment.MiddleLeft;
            btnPersonnel.Click += BtnPersonnel_Click;

            btnAnalytics.BackColor = Color.White;
            btnAnalytics.FlatAppearance.BorderSize = 0;
            btnAnalytics.FlatStyle = FlatStyle.Flat;
            btnAnalytics.Font = new Font("Inter", 9F);
            btnAnalytics.ForeColor = Color.FromArgb(55, 65, 81);
            btnAnalytics.Location = new Point(10, 195);
            btnAnalytics.Name = "btnAnalytics";
            btnAnalytics.Size = new Size(140, 35);
            btnAnalytics.TabIndex = 4;
            btnAnalytics.Text = "📊 Analytics";
            btnAnalytics.TextAlign = ContentAlignment.MiddleLeft;
            btnAnalytics.Click += BtnAnalytics_Click;

            btnSettings.BackColor = Color.White;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Inter", 9F);
            btnSettings.ForeColor = Color.FromArgb(55, 65, 81);
            btnSettings.Location = new Point(10, 240);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(140, 35);
            btnSettings.TabIndex = 5;
            btnSettings.Text = "⚙ Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.Click += BtnSettings_Click;

            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(btnInventory);
            pnlSidebar.Controls.Add(btnTasks);
            pnlSidebar.Controls.Add(btnPersonnel);
            pnlSidebar.Controls.Add(btnAnalytics);
            pnlSidebar.Controls.Add(btnSettings);

            // pnlMain - KPI Cards
            pnlKPICards.Location = new Point(170, 80);
            pnlKPICards.Name = "pnlKPICards";
            pnlKPICards.Size = new Size(1010, 120);
            pnlKPICards.TabIndex = 0;
            pnlKPICards.AutoScroll = true;

            // Card 1 - Inventory
            pnlCard1.BackColor = Color.White;
            pnlCard1.BorderStyle = BorderStyle.FixedSingle;
            pnlCard1.Height = 100;
            pnlCard1.Width = 230;
            pnlCard1.Location = new Point(10, 10);
            pnlCard1.Name = "pnlCard1";

            lblInventoryTitle.AutoSize = true;
            lblInventoryTitle.Font = new Font("Inter", 9F);
            lblInventoryTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblInventoryTitle.Location = new Point(10, 10);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Text = "INVENTORY";

            lblInventoryCount.AutoSize = true;
            lblInventoryCount.Font = new Font("Inter", 28F, FontStyle.Bold);
            lblInventoryCount.ForeColor = Color.FromArgb(6, 182, 212);
            lblInventoryCount.Location = new Point(10, 35);
            lblInventoryCount.Name = "lblInventoryCount";
            lblInventoryCount.Text = "284";

            pnlCard1.Controls.Add(lblInventoryTitle);
            pnlCard1.Controls.Add(lblInventoryCount);

            // Card 2 - Low Stock
            pnlCard2.BackColor = Color.White;
            pnlCard2.BorderStyle = BorderStyle.FixedSingle;
            pnlCard2.Height = 100;
            pnlCard2.Width = 230;
            pnlCard2.Location = new Point(250, 10);
            pnlCard2.Name = "pnlCard2";

            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.Font = new Font("Inter", 9F);
            lblLowStockTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblLowStockTitle.Location = new Point(10, 10);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Text = "LOW STOCK";

            lblLowStockCount.AutoSize = true;
            lblLowStockCount.Font = new Font("Inter", 28F, FontStyle.Bold);
            lblLowStockCount.ForeColor = Color.FromArgb(251, 146, 60);
            lblLowStockCount.Location = new Point(10, 35);
            lblLowStockCount.Name = "lblLowStockCount";
            lblLowStockCount.Text = "8";

            pnlCard2.Controls.Add(lblLowStockTitle);
            pnlCard2.Controls.Add(lblLowStockCount);

            // Card 3 - Pending Tasks
            pnlCard3.BackColor = Color.White;
            pnlCard3.BorderStyle = BorderStyle.FixedSingle;
            pnlCard3.Height = 100;
            pnlCard3.Width = 230;
            pnlCard3.Location = new Point(490, 10);
            pnlCard3.Name = "pnlCard3";

            lblPendingTasksTitle.AutoSize = true;
            lblPendingTasksTitle.Font = new Font("Inter", 9F);
            lblPendingTasksTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPendingTasksTitle.Location = new Point(10, 10);
            lblPendingTasksTitle.Name = "lblPendingTasksTitle";
            lblPendingTasksTitle.Text = "PENDING";

            lblPendingTasksCount.AutoSize = true;
            lblPendingTasksCount.Font = new Font("Inter", 28F, FontStyle.Bold);
            lblPendingTasksCount.ForeColor = Color.FromArgb(59, 130, 246);
            lblPendingTasksCount.Location = new Point(10, 35);
            lblPendingTasksCount.Name = "lblPendingTasksCount";
            lblPendingTasksCount.Text = "21";

            pnlCard3.Controls.Add(lblPendingTasksTitle);
            pnlCard3.Controls.Add(lblPendingTasksCount);

            // Card 4 - Overdue
            pnlCard4.BackColor = Color.White;
            pnlCard4.BorderStyle = BorderStyle.FixedSingle;
            pnlCard4.Height = 100;
            pnlCard4.Width = 230;
            pnlCard4.Location = new Point(730, 10);
            pnlCard4.Name = "pnlCard4";

            lblOverdueTitle.AutoSize = true;
            lblOverdueTitle.Font = new Font("Inter", 9F);
            lblOverdueTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblOverdueTitle.Location = new Point(10, 10);
            lblOverdueTitle.Name = "lblOverdueTitle";
            lblOverdueTitle.Text = "OVERDUE";

            lblOverdueCount.AutoSize = true;
            lblOverdueCount.Font = new Font("Inter", 28F, FontStyle.Bold);
            lblOverdueCount.ForeColor = Color.FromArgb(239, 68, 68);
            lblOverdueCount.Location = new Point(10, 35);
            lblOverdueCount.Name = "lblOverdueCount";
            lblOverdueCount.Text = "3";

            pnlCard4.Controls.Add(lblOverdueTitle);
            pnlCard4.Controls.Add(lblOverdueCount);

            pnlKPICards.Controls.Add(pnlCard1);
            pnlKPICards.Controls.Add(pnlCard2);
            pnlKPICards.Controls.Add(pnlCard3);
            pnlKPICards.Controls.Add(pnlCard4);

            // Quick Actions
            pnlQuickActions.Location = new Point(170, 210);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(1010, 50);
            pnlQuickActions.TabIndex = 1;

            btnAddItem.BackColor = Color.FromArgb(6, 182, 212);
            btnAddItem.FlatAppearance.BorderSize = 0;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Font = new Font("Inter", 9F, FontStyle.Bold);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(10, 10);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(140, 35);
            btnAddItem.TabIndex = 0;
            btnAddItem.Text = "+ ADD ITEM";
            btnAddItem.Click += BtnAddItem_Click;

            btnCreateTask.BackColor = Color.FromArgb(6, 182, 212);
            btnCreateTask.FlatAppearance.BorderSize = 0;
            btnCreateTask.FlatStyle = FlatStyle.Flat;
            btnCreateTask.Font = new Font("Inter", 9F, FontStyle.Bold);
            btnCreateTask.ForeColor = Color.White;
            btnCreateTask.Location = new Point(160, 10);
            btnCreateTask.Name = "btnCreateTask";
            btnCreateTask.Size = new Size(140, 35);
            btnCreateTask.TabIndex = 1;
            btnCreateTask.Text = "+ CREATE TASK";
            btnCreateTask.Click += BtnCreateTask_Click;

            btnStockIn.BackColor = Color.FromArgb(6, 182, 212);
            btnStockIn.FlatAppearance.BorderSize = 0;
            btnStockIn.FlatStyle = FlatStyle.Flat;
            btnStockIn.Font = new Font("Inter", 9F, FontStyle.Bold);
            btnStockIn.ForeColor = Color.White;
            btnStockIn.Location = new Point(310, 10);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new Size(100, 35);
            btnStockIn.TabIndex = 2;
            btnStockIn.Text = "STOCK IN";

            pnlQuickActions.Controls.Add(btnAddItem);
            pnlQuickActions.Controls.Add(btnCreateTask);
            pnlQuickActions.Controls.Add(btnStockIn);

            // Activity Log
            lstActivity.BorderStyle = BorderStyle.FixedSingle;
            lstActivity.Font = new Font("Inter", 9F);
            lstActivity.ForeColor = Color.FromArgb(55, 65, 81);
            lstActivity.Location = new Point(170, 280);
            lstActivity.Name = "lstActivity";
            lstActivity.Size = new Size(1010, 480);
            lstActivity.TabIndex = 2;

            // Dashboard
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1200, 800);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlKPICards);
            Controls.Add(pnlQuickActions);
            Controls.Add(lstActivity);
            Name = "Dashboard";
            Text = "LOGIMA - Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Dashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
