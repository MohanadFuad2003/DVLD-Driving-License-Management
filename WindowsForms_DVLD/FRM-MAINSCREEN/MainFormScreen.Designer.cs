namespace WindowsForms_DVLD
{
    partial class MainFormScreen
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTopNavigation = new System.Windows.Forms.Panel();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.mainMenuStrip = new System.Windows.Forms.MenuStrip();
            this.applicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.applicationsSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.drivingLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.interToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localDrivngLisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.detainLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageApplicationTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageTestTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.peopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.driversToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.currentUserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.signOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.pnlBrandSeparator = new System.Windows.Forms.Panel();
            this.pnlMainBackground = new System.Windows.Forms.Panel();
            this.lblDashboardEyebrow = new System.Windows.Forms.Label();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.lblDashboardCaption = new System.Windows.Forms.Label();
            this.pnlDashboardDivider = new System.Windows.Forms.Panel();
            this.pnlTopNavigation.SuspendLayout();
            this.mainMenuStrip.SuspendLayout();
            this.pnlMainBackground.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopNavigation
            // 
            this.pnlTopNavigation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.pnlTopNavigation.Controls.Add(this.lblBrandTitle);
            this.pnlTopNavigation.Controls.Add(this.mainMenuStrip);
            this.pnlTopNavigation.Controls.Add(this.pnlHeaderAccent);
            this.pnlTopNavigation.Controls.Add(this.pnlBrandSeparator);
            this.pnlTopNavigation.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopNavigation.Location = new System.Drawing.Point(0, 0);
            this.pnlTopNavigation.Name = "pnlTopNavigation";
            this.pnlTopNavigation.Size = new System.Drawing.Size(1275, 78);
            this.pnlTopNavigation.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrandTitle.Location = new System.Drawing.Point(20, 13);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(109, 47);
            this.lblBrandTitle.TabIndex = 0;
            this.lblBrandTitle.Text = "DVLD";
            // 
            // mainMenuStrip
            // 
            this.mainMenuStrip.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainMenuStrip.AutoSize = false;
            this.mainMenuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.mainMenuStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.mainMenuStrip.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainMenuStrip.ForeColor = System.Drawing.Color.White;
            this.mainMenuStrip.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.mainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.applicationsToolStripMenuItem,
            this.peopleToolStripMenuItem,
            this.driversToolStripMenuItem,
            this.usersToolStripMenuItem,
            this.accountSettingsToolStripMenuItem});
            this.mainMenuStrip.Location = new System.Drawing.Point(155, 12);
            this.mainMenuStrip.Name = "mainMenuStrip";
            this.mainMenuStrip.Padding = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.mainMenuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.mainMenuStrip.Size = new System.Drawing.Size(1105, 52);
            this.mainMenuStrip.TabIndex = 1;
            this.mainMenuStrip.Text = "mainMenuStrip";
            // 
            // applicationsToolStripMenuItem
            // 
            this.applicationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.applicationsSeparator,
            this.drivingLToolStripMenuItem,
            this.manageApplicationsToolStripMenuItem,
            this.detainLicenseToolStripMenuItem,
            this.manageApplicationTypesToolStripMenuItem,
            this.manageTestTypesToolStripMenuItem});
            this.applicationsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.applicationsToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Applications;
            this.applicationsToolStripMenuItem.Name = "applicationsToolStripMenuItem";
            this.applicationsToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.applicationsToolStripMenuItem.Size = new System.Drawing.Size(155, 36);
            this.applicationsToolStripMenuItem.Text = "Applications";
            // 
            // applicationsSeparator
            // 
            this.applicationsSeparator.Name = "applicationsSeparator";
            this.applicationsSeparator.Size = new System.Drawing.Size(293, 6);
            // 
            // drivingLToolStripMenuItem
            // 
            this.drivingLToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newDrivingLicenseToolStripMenuItem});
            this.drivingLToolStripMenuItem.Name = "drivingLToolStripMenuItem";
            this.drivingLToolStripMenuItem.Size = new System.Drawing.Size(296, 28);
            this.drivingLToolStripMenuItem.Text = "Driving Licenses Service";
            // 
            // newDrivingLicenseToolStripMenuItem
            // 
            this.newDrivingLicenseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localLicenseToolStripMenuItem,
            this.interToolStripMenuItem});
            this.newDrivingLicenseToolStripMenuItem.Name = "newDrivingLicenseToolStripMenuItem";
            this.newDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(249, 28);
            this.newDrivingLicenseToolStripMenuItem.Text = "New Driving License";
            // 
            // localLicenseToolStripMenuItem
            // 
            this.localLicenseToolStripMenuItem.Name = "localLicenseToolStripMenuItem";
            this.localLicenseToolStripMenuItem.Size = new System.Drawing.Size(252, 28);
            this.localLicenseToolStripMenuItem.Text = "Local License ";
            this.localLicenseToolStripMenuItem.Click += new System.EventHandler(this.localLicenseToolStripMenuItem_Click);
            // 
            // interToolStripMenuItem
            // 
            this.interToolStripMenuItem.Name = "interToolStripMenuItem";
            this.interToolStripMenuItem.Size = new System.Drawing.Size(252, 28);
            this.interToolStripMenuItem.Text = "International License";
            // 
            // manageApplicationsToolStripMenuItem
            // 
            this.manageApplicationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localDrivngLisToolStripMenuItem});
            this.manageApplicationsToolStripMenuItem.Name = "manageApplicationsToolStripMenuItem";
            this.manageApplicationsToolStripMenuItem.Size = new System.Drawing.Size(296, 28);
            this.manageApplicationsToolStripMenuItem.Text = "Manage Applications";
            // 
            // localDrivngLisToolStripMenuItem
            // 
            this.localDrivngLisToolStripMenuItem.Name = "localDrivngLisToolStripMenuItem";
            this.localDrivngLisToolStripMenuItem.Size = new System.Drawing.Size(340, 28);
            this.localDrivngLisToolStripMenuItem.Text = "Local Drivng License Application";
            this.localDrivngLisToolStripMenuItem.Click += new System.EventHandler(this.localDrivngLisToolStripMenuItem_Click);
            // 
            // detainLicenseToolStripMenuItem
            // 
            this.detainLicenseToolStripMenuItem.Name = "detainLicenseToolStripMenuItem";
            this.detainLicenseToolStripMenuItem.Size = new System.Drawing.Size(296, 28);
            this.detainLicenseToolStripMenuItem.Text = "Detain Licenses";
            // 
            // manageApplicationTypesToolStripMenuItem
            // 
            this.manageApplicationTypesToolStripMenuItem.Name = "manageApplicationTypesToolStripMenuItem";
            this.manageApplicationTypesToolStripMenuItem.Size = new System.Drawing.Size(296, 28);
            this.manageApplicationTypesToolStripMenuItem.Text = "Manage Application Types";
            this.manageApplicationTypesToolStripMenuItem.Click += new System.EventHandler(this.manageApplicationTypesToolStripMenuItem_Click);
            // 
            // manageTestTypesToolStripMenuItem
            // 
            this.manageTestTypesToolStripMenuItem.Name = "manageTestTypesToolStripMenuItem";
            this.manageTestTypesToolStripMenuItem.Size = new System.Drawing.Size(296, 28);
            this.manageTestTypesToolStripMenuItem.Text = "Manage Test Types";
            this.manageTestTypesToolStripMenuItem.Click += new System.EventHandler(this.manageTestTypesToolStripMenuItem_Click);
            // 
            // peopleToolStripMenuItem
            // 
            this.peopleToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.peopleToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_People;
            this.peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
            this.peopleToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.peopleToolStripMenuItem.Size = new System.Drawing.Size(113, 36);
            this.peopleToolStripMenuItem.Text = "People";
            this.peopleToolStripMenuItem.Click += new System.EventHandler(this.peopleToolStripMenuItem_Click);
            // 
            // driversToolStripMenuItem
            // 
            this.driversToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.driversToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Drivers;
            this.driversToolStripMenuItem.Name = "driversToolStripMenuItem";
            this.driversToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.driversToolStripMenuItem.Size = new System.Drawing.Size(115, 36);
            this.driversToolStripMenuItem.Text = "Drivers";
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.usersToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Users;
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(103, 36);
            this.usersToolStripMenuItem.Text = "Users";
            this.usersToolStripMenuItem.Click += new System.EventHandler(this.usersToolStripMenuItem_Click);
            // 
            // accountSettingsToolStripMenuItem
            // 
            this.accountSettingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentUserInfoToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.accountSeparator,
            this.signOutToolStripMenuItem});
            this.accountSettingsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.accountSettingsToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Account;
            this.accountSettingsToolStripMenuItem.Name = "accountSettingsToolStripMenuItem";
            this.accountSettingsToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.accountSettingsToolStripMenuItem.Size = new System.Drawing.Size(191, 36);
            this.accountSettingsToolStripMenuItem.Text = "Account Settings";
            // 
            // currentUserInfoToolStripMenuItem
            // 
            this.currentUserInfoToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.currentUserInfoToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
            this.currentUserInfoToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.currentUserInfoToolStripMenuItem.Text = "Current User Info";
            this.currentUserInfoToolStripMenuItem.Click += new System.EventHandler(this.currentUserInfoToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.changePasswordToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // accountSeparator
            // 
            this.accountSeparator.Name = "accountSeparator";
            this.accountSeparator.Size = new System.Drawing.Size(227, 6);
            // 
            // signOutToolStripMenuItem
            // 
            this.signOutToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.signOutToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(69)))));
            this.signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
            this.signOutToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.signOutToolStripMenuItem.Text = "Sign Out";
            this.signOutToolStripMenuItem.Click += new System.EventHandler(this.signOutToolStripMenuItem_Click);
            // 
            // pnlHeaderAccent
            // 
            this.pnlHeaderAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Location = new System.Drawing.Point(0, 75);
            this.pnlHeaderAccent.Name = "pnlHeaderAccent";
            this.pnlHeaderAccent.Size = new System.Drawing.Size(1275, 3);
            this.pnlHeaderAccent.TabIndex = 2;
            // 
            // pnlBrandSeparator
            // 
            this.pnlBrandSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(94)))), ((int)(((byte)(108)))));
            this.pnlBrandSeparator.Location = new System.Drawing.Point(143, 17);
            this.pnlBrandSeparator.Name = "pnlBrandSeparator";
            this.pnlBrandSeparator.Size = new System.Drawing.Size(1, 43);
            this.pnlBrandSeparator.TabIndex = 0;
            // 
            // pnlMainBackground
            // 
            this.pnlMainBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.pnlMainBackground.BackgroundImage = global::WindowsForms_DVLD.Properties.Resources.DVLD_MAIN;
            this.pnlMainBackground.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pnlMainBackground.Controls.Add(this.lblDashboardEyebrow);
            this.pnlMainBackground.Controls.Add(this.lblDashboardTitle);
            this.pnlMainBackground.Controls.Add(this.lblDashboardCaption);
            this.pnlMainBackground.Controls.Add(this.pnlDashboardDivider);
            this.pnlMainBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBackground.Location = new System.Drawing.Point(0, 78);
            this.pnlMainBackground.Name = "pnlMainBackground";
            this.pnlMainBackground.Size = new System.Drawing.Size(1275, 595);
            this.pnlMainBackground.TabIndex = 1;
            // 
            // lblDashboardEyebrow
            // 
            this.lblDashboardEyebrow.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardEyebrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.lblDashboardEyebrow.Location = new System.Drawing.Point(58, 25);
            this.lblDashboardEyebrow.Name = "lblDashboardEyebrow";
            this.lblDashboardEyebrow.Size = new System.Drawing.Size(380, 22);
            this.lblDashboardEyebrow.TabIndex = 0;
            this.lblDashboardEyebrow.Text = "DVLD  /  MANAGEMENT WORKSPACE";
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(55, 52);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(580, 48);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Driving License Management";
            // 
            // lblDashboardCaption
            // 
            this.lblDashboardCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(124)))), ((int)(((byte)(136)))));
            this.lblDashboardCaption.Location = new System.Drawing.Point(58, 104);
            this.lblDashboardCaption.Name = "lblDashboardCaption";
            this.lblDashboardCaption.Size = new System.Drawing.Size(540, 25);
            this.lblDashboardCaption.TabIndex = 0;
            this.lblDashboardCaption.Text = "People, drivers, applications and secure services in one place.";
            // 
            // pnlDashboardDivider
            // 
            this.pnlDashboardDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(232)))));
            this.pnlDashboardDivider.Location = new System.Drawing.Point(58, 141);
            this.pnlDashboardDivider.Name = "pnlDashboardDivider";
            this.pnlDashboardDivider.Size = new System.Drawing.Size(490, 2);
            this.pnlDashboardDivider.TabIndex = 0;
            // 
            // MainFormScreen
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1275, 673);
            this.Controls.Add(this.pnlMainBackground);
            this.Controls.Add(this.pnlTopNavigation);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.mainMenuStrip;
            this.MinimumSize = new System.Drawing.Size(1100, 650);
            this.Name = "MainFormScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD - Driving & Vehicle License Department";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTopNavigation.ResumeLayout(false);
            this.pnlTopNavigation.PerformLayout();
            this.mainMenuStrip.ResumeLayout(false);
            this.mainMenuStrip.PerformLayout();
            this.pnlMainBackground.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDashboardDivider;

        private System.Windows.Forms.Label lblDashboardCaption;

        private System.Windows.Forms.Label lblDashboardTitle;

        private System.Windows.Forms.Label lblDashboardEyebrow;

        private System.Windows.Forms.Panel pnlBrandSeparator;

        private System.Windows.Forms.Panel pnlTopNavigation;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.MenuStrip mainMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem applicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator applicationsSeparator;
        private System.Windows.Forms.ToolStripMenuItem peopleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem driversToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator accountSeparator;
        private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Panel pnlMainBackground;
        private System.Windows.Forms.ToolStripMenuItem drivingLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detainLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageApplicationTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageTestTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem interToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localDrivngLisToolStripMenuItem;
    }
}
