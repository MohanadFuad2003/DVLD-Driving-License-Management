using DVLD_Business.BusinessLocalDrivingLicenseApplications;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD.FRM_LocalDrivingLicenseApplicationMenuScreen
{
    public partial class frmIndexScreenLocalDrivingLicense : Form
    {
        public frmIndexScreenLocalDrivingLicense()
        {
            InitializeComponent();
        }

        private void frmIndexScreenLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            LoadLocalDrivingLicenseApplications();
        }

        private void LoadLocalDrivingLicenseApplications()
        {
            var response = clsLocalDrivingLicenseApplications.GetAll();

            if (!response.IsSuccess)
            {
                dgvLocalDrivingLicenseApplications.DataSource = null;
                MessageBox.Show(response.OutputMessage, "Load Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvLocalDrivingLicenseApplications.DataSource = response.Data;
        }
    }
}
