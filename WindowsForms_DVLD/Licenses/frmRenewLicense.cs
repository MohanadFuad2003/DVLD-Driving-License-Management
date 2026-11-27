using DVLD_Business.BusinessApplicationTypes;
using DVLD_Business.BusinessLicenseClasses;
using DVLD_Business.BusinessLicenses;
using DVLD_Business.BusinessLocalDrivingLicenseApplications;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.LicensesDTO;
using DVLD_Domain.TestTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // Renew: a renew application, then the vision test, then the new license is issued.
    public partial class frmRenewLicense : Form
    {
        private decimal _applicationFees;

        public frmRenewLicense()
        {
            InitializeComponent();
        }

        private void frmRenewLicense_Load(object sender, EventArgs e)
        {
            var fees = clsApplicationTypes.GetByID(enApplicationType.RenewLicense);
            if (clsGlobal.IsSuccess(fees))
                _applicationFees = fees.Data.ApplicationFees;

            lblApplicationFees.Text = _applicationFees.ToString("0.00");
            lblCreatedBy.Text = clsGlobal.CurrentUserName;
            btnRenew.Enabled = false;
            lnkLicenseHistory.Enabled = false;
        }

        private void ctrlLicenseFilter_LicenseSelected(object sender, EventArgs e)
        {
            LicenseDetailsDTO license = ctrlLicenseFilter.License;
            btnRenew.Enabled = lnkLicenseHistory.Enabled = license != null;
            lblOldLicenseID.Text = lblLicenseFees.Text = lblTotalFees.Text = "N/A";

            if (license == null)
                return;

            lblOldLicenseID.Text = license.LicenseID.ToString();

            var licenseClass = clsLicenseClasses.GetByID(license.LicenseClassID);
            if (!clsGlobal.IsSuccess(licenseClass))
                return;

            lblLicenseFees.Text = licenseClass.Data.ClassFees.ToString("0.00");
            lblTotalFees.Text = (_applicationFees + licenseClass.Data.ClassFees).ToString("0.00");
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            var response = clsLicenses.AddRenewApplication(new LicenseServiceDTO
            {
                LicenseID = ctrlLicenseFilter.License.LicenseID,
                CreatedByUserID = clsGlobal.CurrentUserID
            });

            if (!clsGlobal.IsSuccess(response))
                return;

            int renewApplicationID = response.Data;
            lblRenewAppID.Text = renewApplicationID.ToString();
            btnRenew.Enabled = false;
            ctrlLicenseFilter.DisableFilter();

            clsGlobal.ShowMessage("Renew application created. Now schedule and take the vision test.");
            clsGlobal.OpenDialog(new frmTestAppointments(renewApplicationID, enTestType.Vision));

            var application = clsLocalDrivingLicenseApplications.GetByID(renewApplicationID);
            if (clsGlobal.IsSuccess(application) && application.Data.PassedTestCount >= application.Data.RequiredTestCount)
                clsGlobal.OpenDialog(new frmIssueLicense(renewApplicationID));
            else
                clsGlobal.ShowMessage("When the vision test is passed, issue the new license from " +
                    "Local Driving License Applications (renew application ID = " + renewApplicationID + ").");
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
