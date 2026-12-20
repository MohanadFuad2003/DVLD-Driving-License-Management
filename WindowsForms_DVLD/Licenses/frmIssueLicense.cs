using DVLD_Business.BusinessLicenses;
using DVLD_Domain.LicensesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // Issues the license of an application that passed all its tests (first time or renew).
    public partial class frmIssueLicense : Form
    {
        private readonly int _localDrivingLicenseApplicationID;

        public frmIssueLicense(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private async void frmIssueLicense_Load(object sender, EventArgs e)
        {
            if (!await ctrlLocalApplicationInfo1.LoadApplicationAsync(_localDrivingLicenseApplicationID))
                Close();
        }

        private async void btnIssue_Click(object sender, EventArgs e)
        {
            Enabled = false;
            var response = await clsLicenses.IssueAsync(new IssueLicenseDTO
            {
                LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                Notes = clsGlobal.NullIfEmpty(txtNotes.Text),
                CreatedByUserID = clsGlobal.CurrentUserID
            });
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("License issued successfully with ID = " + response.Data);
            clsGlobal.OpenDialog(new frmShowLicense(response.Data));
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
