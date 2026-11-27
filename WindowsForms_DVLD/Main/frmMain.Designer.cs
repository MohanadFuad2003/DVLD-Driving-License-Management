namespace WindowsForms_DVLD
{
    partial class frmMain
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPeople = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDrivers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAccount = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDrivingLicensesServices = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManageApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDetainLicenses = new System.Windows.Forms.ToolStripMenuItem();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuApplicationTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTestTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLicenseClasses = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNewDrivingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRenewLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReplaceLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLocalLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInternationalLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLocalApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInternationalApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAllApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManageDetained = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDetainLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReleaseLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCurrentUser = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSignOut = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuApplications,
            this.mnuPeople,
            this.mnuDrivers,
            this.mnuUsers,
            this.mnuAccount});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1100, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuApplications
            // 
            this.mnuApplications.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDrivingLicensesServices,
            this.mnuManageApplications,
            this.mnuDetainLicenses,
            this.sep1,
            this.mnuApplicationTypes,
            this.mnuTestTypes,
            this.mnuLicenseClasses});
            this.mnuApplications.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Applications;
            this.mnuApplications.Name = "mnuApplications";
            this.mnuApplications.Size = new System.Drawing.Size(180, 22);
            this.mnuApplications.Text = "Applications";
            // 
            // mnuPeople
            // 
            this.mnuPeople.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_People;
            this.mnuPeople.Name = "mnuPeople";
            this.mnuPeople.Size = new System.Drawing.Size(180, 22);
            this.mnuPeople.Text = "People";
            this.mnuPeople.Click += new System.EventHandler(this.mnuPeople_Click);
            // 
            // mnuDrivers
            // 
            this.mnuDrivers.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Drivers;
            this.mnuDrivers.Name = "mnuDrivers";
            this.mnuDrivers.Size = new System.Drawing.Size(180, 22);
            this.mnuDrivers.Text = "Drivers";
            this.mnuDrivers.Click += new System.EventHandler(this.mnuDrivers_Click);
            // 
            // mnuUsers
            // 
            this.mnuUsers.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Users;
            this.mnuUsers.Name = "mnuUsers";
            this.mnuUsers.Size = new System.Drawing.Size(180, 22);
            this.mnuUsers.Text = "Users";
            this.mnuUsers.Click += new System.EventHandler(this.mnuUsers_Click);
            // 
            // mnuAccount
            // 
            this.mnuAccount.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCurrentUser,
            this.mnuChangePassword,
            this.sep2,
            this.mnuSignOut});
            this.mnuAccount.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Account;
            this.mnuAccount.Name = "mnuAccount";
            this.mnuAccount.Size = new System.Drawing.Size(180, 22);
            this.mnuAccount.Text = "Account Settings";
            // 
            // mnuDrivingLicensesServices
            // 
            this.mnuDrivingLicensesServices.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNewDrivingLicense,
            this.mnuRenewLicense,
            this.mnuReplaceLicense});
            this.mnuDrivingLicensesServices.Name = "mnuDrivingLicensesServices";
            this.mnuDrivingLicensesServices.Size = new System.Drawing.Size(180, 22);
            this.mnuDrivingLicensesServices.Text = "Driving Licenses Services";
            // 
            // mnuManageApplications
            // 
            this.mnuManageApplications.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLocalApplications,
            this.mnuInternationalApplications,
            this.mnuAllApplications});
            this.mnuManageApplications.Name = "mnuManageApplications";
            this.mnuManageApplications.Size = new System.Drawing.Size(180, 22);
            this.mnuManageApplications.Text = "Manage Applications";
            // 
            // mnuDetainLicenses
            // 
            this.mnuDetainLicenses.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuManageDetained,
            this.mnuDetainLicense,
            this.mnuReleaseLicense});
            this.mnuDetainLicenses.Name = "mnuDetainLicenses";
            this.mnuDetainLicenses.Size = new System.Drawing.Size(180, 22);
            this.mnuDetainLicenses.Text = "Detain Licenses";
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(177, 6);
            // 
            // mnuApplicationTypes
            // 
            this.mnuApplicationTypes.Name = "mnuApplicationTypes";
            this.mnuApplicationTypes.Size = new System.Drawing.Size(180, 22);
            this.mnuApplicationTypes.Text = "Manage Application Types";
            this.mnuApplicationTypes.Click += new System.EventHandler(this.mnuApplicationTypes_Click);
            // 
            // mnuTestTypes
            // 
            this.mnuTestTypes.Name = "mnuTestTypes";
            this.mnuTestTypes.Size = new System.Drawing.Size(180, 22);
            this.mnuTestTypes.Text = "Manage Test Types";
            this.mnuTestTypes.Click += new System.EventHandler(this.mnuTestTypes_Click);
            // 
            // mnuLicenseClasses
            // 
            this.mnuLicenseClasses.Name = "mnuLicenseClasses";
            this.mnuLicenseClasses.Size = new System.Drawing.Size(180, 22);
            this.mnuLicenseClasses.Text = "Manage License Classes";
            this.mnuLicenseClasses.Click += new System.EventHandler(this.mnuLicenseClasses_Click);
            // 
            // mnuNewDrivingLicense
            // 
            this.mnuNewDrivingLicense.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLocalLicense,
            this.mnuInternationalLicense});
            this.mnuNewDrivingLicense.Name = "mnuNewDrivingLicense";
            this.mnuNewDrivingLicense.Size = new System.Drawing.Size(180, 22);
            this.mnuNewDrivingLicense.Text = "New Driving License";
            // 
            // mnuRenewLicense
            // 
            this.mnuRenewLicense.Name = "mnuRenewLicense";
            this.mnuRenewLicense.Size = new System.Drawing.Size(180, 22);
            this.mnuRenewLicense.Text = "Renew Driving License";
            this.mnuRenewLicense.Click += new System.EventHandler(this.mnuRenewLicense_Click);
            // 
            // mnuReplaceLicense
            // 
            this.mnuReplaceLicense.Name = "mnuReplaceLicense";
            this.mnuReplaceLicense.Size = new System.Drawing.Size(180, 22);
            this.mnuReplaceLicense.Text = "Replacement for Lost or Damaged License";
            this.mnuReplaceLicense.Click += new System.EventHandler(this.mnuReplaceLicense_Click);
            // 
            // mnuLocalLicense
            // 
            this.mnuLocalLicense.Name = "mnuLocalLicense";
            this.mnuLocalLicense.Size = new System.Drawing.Size(180, 22);
            this.mnuLocalLicense.Text = "Local License";
            this.mnuLocalLicense.Click += new System.EventHandler(this.mnuLocalLicense_Click);
            // 
            // mnuInternationalLicense
            // 
            this.mnuInternationalLicense.Name = "mnuInternationalLicense";
            this.mnuInternationalLicense.Size = new System.Drawing.Size(180, 22);
            this.mnuInternationalLicense.Text = "International License";
            this.mnuInternationalLicense.Click += new System.EventHandler(this.mnuInternationalLicense_Click);
            // 
            // mnuLocalApplications
            // 
            this.mnuLocalApplications.Name = "mnuLocalApplications";
            this.mnuLocalApplications.Size = new System.Drawing.Size(180, 22);
            this.mnuLocalApplications.Text = "Local Driving License Applications";
            this.mnuLocalApplications.Click += new System.EventHandler(this.mnuLocalApplications_Click);
            // 
            // mnuInternationalApplications
            // 
            this.mnuInternationalApplications.Name = "mnuInternationalApplications";
            this.mnuInternationalApplications.Size = new System.Drawing.Size(180, 22);
            this.mnuInternationalApplications.Text = "International License Applications";
            this.mnuInternationalApplications.Click += new System.EventHandler(this.mnuInternationalApplications_Click);
            // 
            // mnuAllApplications
            // 
            this.mnuAllApplications.Name = "mnuAllApplications";
            this.mnuAllApplications.Size = new System.Drawing.Size(180, 22);
            this.mnuAllApplications.Text = "All Applications";
            this.mnuAllApplications.Click += new System.EventHandler(this.mnuAllApplications_Click);
            // 
            // mnuManageDetained
            // 
            this.mnuManageDetained.Name = "mnuManageDetained";
            this.mnuManageDetained.Size = new System.Drawing.Size(180, 22);
            this.mnuManageDetained.Text = "Manage Detained Licenses";
            this.mnuManageDetained.Click += new System.EventHandler(this.mnuManageDetained_Click);
            // 
            // mnuDetainLicense
            // 
            this.mnuDetainLicense.Name = "mnuDetainLicense";
            this.mnuDetainLicense.Size = new System.Drawing.Size(180, 22);
            this.mnuDetainLicense.Text = "Detain License";
            this.mnuDetainLicense.Click += new System.EventHandler(this.mnuDetainLicense_Click);
            // 
            // mnuReleaseLicense
            // 
            this.mnuReleaseLicense.Name = "mnuReleaseLicense";
            this.mnuReleaseLicense.Size = new System.Drawing.Size(180, 22);
            this.mnuReleaseLicense.Text = "Release Detained License";
            this.mnuReleaseLicense.Click += new System.EventHandler(this.mnuReleaseLicense_Click);
            // 
            // mnuCurrentUser
            // 
            this.mnuCurrentUser.Name = "mnuCurrentUser";
            this.mnuCurrentUser.Size = new System.Drawing.Size(180, 22);
            this.mnuCurrentUser.Text = "Current User Info";
            this.mnuCurrentUser.Click += new System.EventHandler(this.mnuCurrentUser_Click);
            // 
            // mnuChangePassword
            // 
            this.mnuChangePassword.Name = "mnuChangePassword";
            this.mnuChangePassword.Size = new System.Drawing.Size(180, 22);
            this.mnuChangePassword.Text = "Change Password";
            this.mnuChangePassword.Click += new System.EventHandler(this.mnuChangePassword_Click);
            // 
            // sep2
            // 
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(177, 6);
            // 
            // mnuSignOut
            // 
            this.mnuSignOut.Name = "mnuSignOut";
            this.mnuSignOut.Size = new System.Drawing.Size(180, 22);
            this.mnuSignOut.Text = "Sign Out";
            this.mnuSignOut.Click += new System.EventHandler(this.mnuSignOut_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsForms_DVLD.Properties.Resources.DVLD_MAIN;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Driving & Vehicle License Department";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuApplications;
        private System.Windows.Forms.ToolStripMenuItem mnuPeople;
        private System.Windows.Forms.ToolStripMenuItem mnuDrivers;
        private System.Windows.Forms.ToolStripMenuItem mnuUsers;
        private System.Windows.Forms.ToolStripMenuItem mnuAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuDrivingLicensesServices;
        private System.Windows.Forms.ToolStripMenuItem mnuManageApplications;
        private System.Windows.Forms.ToolStripMenuItem mnuDetainLicenses;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripMenuItem mnuApplicationTypes;
        private System.Windows.Forms.ToolStripMenuItem mnuTestTypes;
        private System.Windows.Forms.ToolStripMenuItem mnuLicenseClasses;
        private System.Windows.Forms.ToolStripMenuItem mnuNewDrivingLicense;
        private System.Windows.Forms.ToolStripMenuItem mnuRenewLicense;
        private System.Windows.Forms.ToolStripMenuItem mnuReplaceLicense;
        private System.Windows.Forms.ToolStripMenuItem mnuLocalLicense;
        private System.Windows.Forms.ToolStripMenuItem mnuInternationalLicense;
        private System.Windows.Forms.ToolStripMenuItem mnuLocalApplications;
        private System.Windows.Forms.ToolStripMenuItem mnuInternationalApplications;
        private System.Windows.Forms.ToolStripMenuItem mnuAllApplications;
        private System.Windows.Forms.ToolStripMenuItem mnuManageDetained;
        private System.Windows.Forms.ToolStripMenuItem mnuDetainLicense;
        private System.Windows.Forms.ToolStripMenuItem mnuReleaseLicense;
        private System.Windows.Forms.ToolStripMenuItem mnuCurrentUser;
        private System.Windows.Forms.ToolStripMenuItem mnuChangePassword;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripMenuItem mnuSignOut;
    }
}
