using DVLD_Domain.LicensesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlLicenseCardWithFilter : UserControl
    {
        // Raised after every search. License is null when it was not found.
        public event EventHandler LicenseSelected;

        public LicenseDetailsDTO License
        {
            get { return ctrlLicenseCard1.License; }
        }

        public ctrlLicenseCardWithFilter()
        {
            InitializeComponent();
        }

        public void LoadLicense(int licenseID)
        {
            txtLicenseID.Text = licenseID.ToString();
            FindLicense();
        }

        // The license of a finished service cannot be changed.
        public void DisableFilter()
        {
            gbFilter.Enabled = false;
        }

        private void FindLicense()
        {
            int.TryParse(txtLicenseID.Text.Trim(), out int licenseID);
            ctrlLicenseCard1.LoadLicense(licenseID);
            LicenseSelected?.Invoke(this, EventArgs.Empty);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindLicense();
        }

        private void txtLicenseID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            FindLicense();
        }
    }
}
