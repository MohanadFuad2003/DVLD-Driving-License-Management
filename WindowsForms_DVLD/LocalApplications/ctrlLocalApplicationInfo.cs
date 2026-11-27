using DVLD_Business.BusinessLocalDrivingLicenseApplications;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlLocalApplicationInfo : UserControl
    {
        // null when no application is shown.
        public LocalDrivingLicenseApplicationDetailsDTO Application { get; private set; }

        public ctrlLocalApplicationInfo()
        {
            InitializeComponent();
            lnkShowLicense.Enabled = false;
        }

        public bool LoadApplication(int localDrivingLicenseApplicationID)
        {
            var response = clsLocalDrivingLicenseApplications.GetByID(localDrivingLicenseApplicationID);
            if (!clsGlobal.IsSuccess(response))
                return false;

            Application = response.Data;
            lblLocalAppID.Text = Application.LocalDrivingLicenseApplicationID.ToString();
            lblClassName.Text = Application.ClassName;
            lblPassedTests.Text = Application.PassedTestCount + " / " + Application.RequiredTestCount;
            lnkShowLicense.Enabled = Application.LicenseID.HasValue;
            return ctrlApplicationInfo1.LoadApplication(Application.ApplicationID);
        }

        private void lnkShowLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowLicense(Application.LicenseID.Value));
        }
    }
}
