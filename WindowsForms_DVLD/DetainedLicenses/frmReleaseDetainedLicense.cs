using DVLD_Business.BusinessApplicationTypes;
using DVLD_Business.BusinessDetainedLicenses;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.LicensesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // Releases a detained license after paying the fine and the release fees.
    public partial class frmReleaseDetainedLicense : Form
    {
        private readonly int _licenseID;
        private decimal _applicationFees;

        // licenseID = 0 lets the user search for the license.
        public frmReleaseDetainedLicense(int licenseID)
        {
            InitializeComponent();
            _licenseID = licenseID;
        }

        private async void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            lblCreatedBy.Text = clsGlobal.CurrentUserName;
            btnRelease.Enabled = false;
            lnkLicenseHistory.Enabled = false;

            var fees = await clsApplicationTypes.GetByIDAsync(enApplicationType.ReleaseDetainedLicense);
            if (clsGlobal.IsSuccess(fees))
                _applicationFees = fees.Data.ApplicationFees;

            lblApplicationFees.Text = _applicationFees.ToString("0.00");

            if (_licenseID > 0)
            {
                await ctrlLicenseFilter.LoadLicenseAsync(_licenseID);
                ctrlLicenseFilter.DisableFilter();
            }
        }

        private async void ctrlLicenseFilter_LicenseSelected(object sender, EventArgs e)
        {
            LicenseDetailsDTO license = ctrlLicenseFilter.License;
            lnkLicenseHistory.Enabled = license != null;
            btnRelease.Enabled = false;
            lblDetainID.Text = lblDetainDate.Text = lblReason.Text = lblFineFees.Text = lblTotalFees.Text = "N/A";

            if (license == null)
                return;

            if (!license.IsDetained)
            {
                clsGlobal.ShowMessage("This license is not detained.");
                return;
            }

            var response = await clsDetainedLicenses.GetByLicenseIDAsync(license.LicenseID);
            if (license != ctrlLicenseFilter.License || !clsGlobal.IsSuccess(response))
                return;

            lblDetainID.Text = response.Data.DetainID.ToString();
            lblDetainDate.Text = response.Data.DetainDate.ToString(clsGlobal.DateFormat);
            lblReason.Text = response.Data.DetainReason;
            lblFineFees.Text = response.Data.FineFees.ToString("0.00");
            lblTotalFees.Text = (response.Data.FineFees + _applicationFees).ToString("0.00");
            btnRelease.Enabled = true;
        }

        private async void btnRelease_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.Confirm("Release this license after paying " + lblTotalFees.Text + "?"))
                return;

            Enabled = false;
            var response = await clsDetainedLicenses.ReleaseAsync(new LicenseServiceDTO
            {
                LicenseID = ctrlLicenseFilter.License.LicenseID,
                CreatedByUserID = clsGlobal.CurrentUserID
            });
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            lblReleaseAppID.Text = response.Data.ToString();
            btnRelease.Enabled = false;
            ctrlLicenseFilter.DisableFilter();
            clsGlobal.ShowMessage("License released successfully.");
        }

        private void lnkLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.OpenDialog(new frmLicenseHistory(ctrlLicenseFilter.License.PersonID));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
