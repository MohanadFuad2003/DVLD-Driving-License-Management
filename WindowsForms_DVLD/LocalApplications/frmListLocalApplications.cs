using DVLD_Business.BusinessApplications;
using DVLD_Business.BusinessLocalDrivingLicenseApplications;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using DVLD_Domain.TestTypesDTO;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListLocalApplications : Form
    {
        public frmListLocalApplications()
        {
            InitializeComponent();
        }

        private LocalDrivingLicenseApplicationListDTO SelectedApplication
        {
            get { return clsGlobal.GetSelected<LocalDrivingLicenseApplicationListDTO>(dgvApplications); }
        }

        private void frmListLocalApplications_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvApplications);
            ctrlFilter.SetChoices("Status", "New", "Cancelled", "Completed");
            ctrlFilter.SetFilters("L.D.L App ID", "National No", "Full Name", "Status");
        }

        private async Task LoadApplicationsAsync()
        {
            await clsGlobal.ShowListAsync(dgvApplications, lblRecords,
                clsLocalDrivingLicenseApplications.SearchAsync(ctrlFilter.GetSearch()),
                "ApplicationID", "ApplicationTypeID", "ApplicantPersonID", "RequiredTestCount", "LicenseID");
        }

        private async void ctrlFilter_Search(object sender, EventArgs e)
        {
            await LoadApplicationsAsync();
        }

        private async void btnAddApplication_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmAddEditLocalApplication(-1));
            await LoadApplicationsAsync();
        }

        // Only the actions allowed by the status and the passed tests are enabled.
        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            LocalDrivingLicenseApplicationListDTO application = SelectedApplication;
            if (application == null)
            {
                e.Cancel = true;
                return;
            }

            bool isNew = application.Status == "New";
            bool passedAllTests = application.PassedTestCount >= application.RequiredTestCount;

            tsmEditApplication.Enabled = isNew && application.ApplicationTypeID == (int)enApplicationType.NewLocalLicense;
            tsmCancelApplication.Enabled = isNew;
            tsmScheduleTests.Enabled = isNew && !passedAllTests;
            tsmVisionTest.Enabled = application.PassedTestCount == 0;
            tsmTheoryTest.Enabled = application.PassedTestCount == 1;
            tsmPracticalTest.Enabled = application.PassedTestCount == 2;
            tsmIssueLicense.Enabled = isNew && passedAllTests;
            tsmShowLicense.Enabled = application.LicenseID.HasValue;
        }

        private void tsmShowApplication_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowLocalApplication(SelectedApplication.LocalDrivingLicenseApplicationID));
        }

        private async void tsmEditApplication_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmAddEditLocalApplication(SelectedApplication.LocalDrivingLicenseApplicationID));
            await LoadApplicationsAsync();
        }

        private async void tsmCancelApplication_Click(object sender, EventArgs e)
        {
            LocalDrivingLicenseApplicationListDTO application = SelectedApplication;
            if (!clsGlobal.Confirm("Cancel application [" + application.LocalDrivingLicenseApplicationID + "]?"))
                return;

            var response = await clsApplications.CancelAsync(application.ApplicationID);

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("Application cancelled successfully.");
            await LoadApplicationsAsync();
        }

        private async Task OpenTestAppointmentsAsync(enTestType testType)
        {
            clsGlobal.OpenDialog(new frmTestAppointments(SelectedApplication.LocalDrivingLicenseApplicationID, testType));
            await LoadApplicationsAsync();
        }

        private async void tsmVisionTest_Click(object sender, EventArgs e)
        {
            await OpenTestAppointmentsAsync(enTestType.Vision);
        }

        private async void tsmTheoryTest_Click(object sender, EventArgs e)
        {
            await OpenTestAppointmentsAsync(enTestType.Theory);
        }

        private async void tsmPracticalTest_Click(object sender, EventArgs e)
        {
            await OpenTestAppointmentsAsync(enTestType.Practical);
        }

        private async void tsmIssueLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmIssueLicense(SelectedApplication.LocalDrivingLicenseApplicationID));
            await LoadApplicationsAsync();
        }

        private void tsmShowLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowLicense(SelectedApplication.LicenseID.Value));
        }

        private void tsmLicenseHistory_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmLicenseHistory(SelectedApplication.ApplicantPersonID));
        }
    }
}
