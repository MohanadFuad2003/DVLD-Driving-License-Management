using DVLD_Business.BusinessDetainedLicenses;
using DVLD_Domain.DetainedLicensesDTO;
using DVLD_Domain.LicensesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmDetainLicense : Form
    {
        public frmDetainLicense()
        {
            InitializeComponent();
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = DateTime.Today.ToString(clsGlobal.DateFormat);
            lblCreatedBy.Text = clsGlobal.CurrentUserName;
            btnDetain.Enabled = false;
            lnkLicenseHistory.Enabled = false;
        }

        private void ctrlLicenseFilter_LicenseSelected(object sender, EventArgs e)
        {
            LicenseDetailsDTO license = ctrlLicenseFilter.License;
            btnDetain.Enabled = lnkLicenseHistory.Enabled = license != null;
            lblLicenseID.Text = license == null ? "N/A" : license.LicenseID.ToString();
        }

        private async void btnDetain_Click(object sender, EventArgs e)
        {
            Enabled = false;
            var response = await clsDetainedLicenses.DetainAsync(new DetainLicenseDTO
            {
                LicenseID = ctrlLicenseFilter.License.LicenseID,
                FineFees = nudFineFees.Value,
                DetainReason = txtReason.Text.Trim(),
                CreatedByUserID = clsGlobal.CurrentUserID
            });
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            lblDetainID.Text = response.Data.ToString();
            btnDetain.Enabled = false;
            gbDetain.Enabled = false;
            ctrlLicenseFilter.DisableFilter();
            clsGlobal.ShowMessage("License detained successfully with Detain ID = " + response.Data);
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
