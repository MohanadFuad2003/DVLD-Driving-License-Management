using DVLD_Business.BusinessApplicationTypes;
using DVLD_Business.BusinessLicenses;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.LicensesDTO;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmReplaceLicense : Form
    {
        private int _newLicenseID;

        public frmReplaceLicense()
        {
            InitializeComponent();
        }

        private enApplicationType ReplacementType
        {
            get { return rbDamaged.Checked ? enApplicationType.ReplaceDamagedLicense : enApplicationType.ReplaceLostLicense; }
        }

        private async void frmReplaceLicense_Load(object sender, EventArgs e)
        {
            lblCreatedBy.Text = clsGlobal.CurrentUserName;
            btnIssue.Enabled = false;
            lnkLicenseHistory.Enabled = false;
            lnkShowNewLicense.Enabled = false;
            await ShowFeesAsync();
        }

        private async Task ShowFeesAsync()
        {
            Text = rbDamaged.Checked ? "Replacement for Damaged License" : "Replacement for Lost License";

            var fees = await clsApplicationTypes.GetByIDAsync(ReplacementType);
            if (clsGlobal.IsSuccess(fees))
                lblApplicationFees.Text = fees.Data.ApplicationFees.ToString("0.00");
        }

        private async void rbReplaceFor_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked)
                await ShowFeesAsync();
        }

        private void ctrlLicenseFilter_LicenseSelected(object sender, EventArgs e)
        {
            LicenseDetailsDTO license = ctrlLicenseFilter.License;
            btnIssue.Enabled = lnkLicenseHistory.Enabled = license != null;
            lblOldLicenseID.Text = license == null ? "N/A" : license.LicenseID.ToString();
        }

        private async void btnIssue_Click(object sender, EventArgs e)
        {
            Enabled = false;
            var response = await clsLicenses.ReplaceAsync(new ReplaceLicenseDTO
            {
                LicenseID = ctrlLicenseFilter.License.LicenseID,
                ApplicationTypeID = (int)ReplacementType,
                CreatedByUserID = clsGlobal.CurrentUserID
            });
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            _newLicenseID = response.Data;
            lblNewLicenseID.Text = _newLicenseID.ToString();
            btnIssue.Enabled = false;
            gbReplaceFor.Enabled = false;
            ctrlLicenseFilter.DisableFilter();
            lnkShowNewLicense.Enabled = true;
            clsGlobal.ShowMessage("License replaced successfully with ID = " + _newLicenseID);
        }

        private void lnkLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.OpenDialog(new frmLicenseHistory(ctrlLicenseFilter.License.PersonID));
        }

        private void lnkShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowLicense(_newLicenseID));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
