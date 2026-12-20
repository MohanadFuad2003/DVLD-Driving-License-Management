using DVLD_Business.BusinessApplicationTypes;
using DVLD_Business.BusinessInternationalLicenses;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.LicensesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // An international license is issued for an active Class 3 license only.
    public partial class frmIssueInternationalLicense : Form
    {
        private int _internationalLicenseID;

        public frmIssueInternationalLicense()
        {
            InitializeComponent();
        }

        private async void frmIssueInternationalLicense_Load(object sender, EventArgs e)
        {
            btnIssue.Enabled = false;
            lnkLicenseHistory.Enabled = false;
            lnkShowInternationalLicense.Enabled = false;

            var type = await clsApplicationTypes.GetByIDAsync(enApplicationType.NewInternationalLicense);
            if (clsGlobal.IsSuccess(type))
            {
                lblApplicationFees.Text = type.Data.ApplicationFees.ToString("0.00");
                lblValidity.Text = type.Data.ValidityLength.ToString();
            }
        }

        private void ctrlLicenseFilter_LicenseSelected(object sender, EventArgs e)
        {
            LicenseDetailsDTO license = ctrlLicenseFilter.License;
            btnIssue.Enabled = lnkLicenseHistory.Enabled = license != null;
            lblLocalLicenseID.Text = license == null ? "N/A" : license.LicenseID.ToString();
        }

        private async void btnIssue_Click(object sender, EventArgs e)
        {
            Enabled = false;
            var response = await clsInternationalLicenses.IssueAsync(new LicenseServiceDTO
            {
                LicenseID = ctrlLicenseFilter.License.LicenseID,
                CreatedByUserID = clsGlobal.CurrentUserID
            });
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            _internationalLicenseID = response.Data;
            lblInternationalLicenseID.Text = _internationalLicenseID.ToString();
            btnIssue.Enabled = false;
            ctrlLicenseFilter.DisableFilter();
            lnkShowInternationalLicense.Enabled = true;
            clsGlobal.ShowMessage("International license issued successfully with ID = " + _internationalLicenseID);
        }

        private void lnkLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.OpenDialog(new frmLicenseHistory(ctrlLicenseFilter.License.PersonID));
        }

        private void lnkShowInternationalLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowInternationalLicense(_internationalLicenseID));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
