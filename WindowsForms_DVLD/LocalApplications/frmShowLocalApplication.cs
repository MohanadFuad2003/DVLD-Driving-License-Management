using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowLocalApplication : Form
    {
        private readonly int _localDrivingLicenseApplicationID;

        public frmShowLocalApplication(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private async void frmShowLocalApplication_Load(object sender, EventArgs e)
        {
            await ctrlLocalApplicationInfo1.LoadApplicationAsync(_localDrivingLicenseApplicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
