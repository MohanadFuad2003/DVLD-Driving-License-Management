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

        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            var fees = clsApplicationTypes.GetByID(enApplicationType.ReleaseDetainedLicense);
            if (clsGlobal.IsSuccess(fees))
                _applicationFees = fees.Data.ApplicationFees;

            lblApplicationFees.Text = _applicationFees.ToString("0.00");
            lblCreatedBy.Text = clsGlobal.CurrentUserName;
            btnRelease.Enabled = false;
            lnkLicenseHistory.Enabled = false;

            if (_licenseID > 0)
            {
                ctrlLicenseFilter.LoadLicense(_licenseID);
                ctrlLicenseFilter.DisableFilter();
            }
        }

        private void ctrlLicenseFilter_LicenseSelected(object sender, EventArgs e)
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

            var response = clsDetainedLicenses.GetByLicenseID(license.LicenseID);
            if (!clsGlobal.IsSuccess(response))
                return;

            lblDetainID.Text = response.Data.DetainID.ToString();
            lblDetainDate.Text = response.Data.DetainDate.ToString(clsGlobal.DateFormat);
            lblReason.Text = response.Data.DetainReason;
            lblFineFees.Text = response.Data.FineFees.ToString("0.00");
            lblTotalFees.Text = (response.Data.FineFees + _applicationFees).ToString("0.00");
            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.Confirm("Release this license after paying " + lblTotalFees.Text + "?"))
                return;

            var response = clsDetainedLicenses.Release(new LicenseServiceDTO
            {
                LicenseID = ctrlLicenseFilter.License.LicenseID,
                CreatedByUserID = clsGlobal.CurrentUserID
            });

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
