using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Text = "Driving & Vehicle License Department - User: " + clsGlobal.CurrentUserName;
        }

        // ---------------- Applications ----------------

        private void mnuLocalLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmAddEditLocalApplication(-1));
        }

        private void mnuInternationalLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmIssueInternationalLicense());
        }

        private void mnuRenewLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmRenewLicense());
        }

        private void mnuReplaceLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmReplaceLicense());
        }

        private void mnuLocalApplications_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListLocalApplications());
        }

        private void mnuInternationalApplications_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListInternationalLicenses());
        }

        private void mnuAllApplications_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListApplications());
        }

        private void mnuManageDetained_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListDetainedLicenses());
        }

        private void mnuDetainLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmDetainLicense());
        }

        private void mnuReleaseLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmReleaseDetainedLicense(0));
        }

        private void mnuApplicationTypes_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListApplicationTypes());
        }

        private void mnuTestTypes_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListTestTypes());
        }

        private void mnuLicenseClasses_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListLicenseClasses());
        }

        // ---------------- People, drivers, users ----------------

        private void mnuPeople_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListPeople());
        }

        private void mnuDrivers_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListDrivers());
        }

        private void mnuUsers_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmListUsers());
        }

        // ---------------- Account ----------------

        private void mnuCurrentUser_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowUserDetails(clsGlobal.CurrentUserID));
        }

        private void mnuChangePassword_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmChangePassword(clsGlobal.CurrentUserID));
        }

        private void mnuSignOut_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
