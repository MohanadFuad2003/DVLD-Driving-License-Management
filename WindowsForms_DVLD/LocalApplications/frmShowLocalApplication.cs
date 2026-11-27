using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowLocalApplication : Form
    {
        public frmShowLocalApplication(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            ctrlLocalApplicationInfo1.LoadApplication(localDrivingLicenseApplicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
