using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowLicense : Form
    {
        private readonly int _licenseID;

        public frmShowLicense(int licenseID)
        {
            InitializeComponent();
            _licenseID = licenseID;
        }

        private async void frmShowLicense_Load(object sender, EventArgs e)
        {
            await ctrlLicenseCard1.LoadLicenseAsync(_licenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
