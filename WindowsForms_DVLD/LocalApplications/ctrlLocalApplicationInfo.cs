using DVLD_Business.BusinessLocalDrivingLicenseApplications;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using System.Threading.Tasks;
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

        public async Task<bool> LoadApplicationAsync(int localDrivingLicenseApplicationID)
        {
            var response = await clsLocalDrivingLicenseApplications.GetByIDAsync(localDrivingLicenseApplicationID);
            if (!clsGlobal.IsSuccess(response))
                return false;

            Application = response.Data;
            lblLocalAppID.Text = Application.LocalDrivingLicenseApplicationID.ToString();
            lblClassName.Text = Application.ClassName;
            lblPassedTests.Text = Application.PassedTestCount + " / " + Application.RequiredTestCount;
            lnkShowLicense.Enabled = Application.LicenseID.HasValue;
            return await ctrlApplicationInfo1.LoadApplicationAsync(Application.ApplicationID);
        }

        private void lnkShowLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowLicense(Application.LicenseID.Value));
        }
    }
}
