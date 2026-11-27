using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowLicense : Form
    {
        public frmShowLicense(int licenseID)
        {
            InitializeComponent();
            ctrlLicenseCard1.LoadLicense(licenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
