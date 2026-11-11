using System;
using System.Windows.Forms;
using WindowsForms_DVLD.FRM_LocalDrivingLicenseApplicationMenuScreen;
using WindowsForms_DVLD.FRM_LOCALLISENCE;
using WindowsForms_DVLD.FRM_MANAGEAPPTYPES;
using WindowsForms_DVLD.FRM_TESTTYPES;
using WindowsForms_DVLD.Global;

namespace WindowsForms_DVLD {
    public partial class MainFormScreen : Form {
        public MainFormScreen()
        {
            InitializeComponent();
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPeople frm = new frmListPeople();
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmShowUserDetails frm = new frmShowUserDetails(clsGlobal.CurrentUserID);
            frm.ShowDialog();   
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListManageUsers frm = new frmListManageUsers();
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUserID); 
            frm.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (frmListTestTypes frm = new frmListTestTypes())
                frm.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageAppTypes frm = new frmManageAppTypes();
            frm.ShowDialog();

        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalLiscense frm = new frmLocalLiscense(-1);
            frm.ShowDialog();
        }

        private void localDrivngLisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIndexScreenLocalDrivingLicense frm = new frmIndexScreenLocalDrivingLicense();
            frm.ShowDialog();
        }
    }
}
