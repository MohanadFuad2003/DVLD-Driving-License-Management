using DVLD_Business.BusinessApplications;
using DVLD_Domain.ApplicationsDTO;
using DVLD_Domain.ApplicationTypesDTO;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListApplications : Form
    {
        public frmListApplications()
        {
            InitializeComponent();
        }

        private ApplicationListDTO SelectedApplication
        {
            get { return clsGlobal.GetSelected<ApplicationListDTO>(dgvApplications); }
        }

        private void frmListApplications_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvApplications);
            ctrlFilter.SetChoices("Status", "New", "Cancelled", "Completed");
            ctrlFilter.SetFilters("Application ID", "National No", "Full Name", "Status");
        }

        private async Task LoadApplicationsAsync()
        {
            await clsGlobal.ShowListAsync(dgvApplications, lblRecords, clsApplications.SearchAsync(ctrlFilter.GetSearch()),
                "ApplicationTypeID", "LocalDrivingLicenseApplicationID");
        }

        private async void ctrlFilter_Search(object sender, EventArgs e)
        {
            await LoadApplicationsAsync();
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            ApplicationListDTO application = SelectedApplication;
            if (application == null)
            {
                e.Cancel = true;
                return;
            }

            bool isNew = application.Status == "New";
            tsmEditApplication.Enabled = isNew && application.ApplicationTypeID == (int)enApplicationType.NewLocalLicense;
            tsmCancelApplication.Enabled = isNew;
        }

        private void tsmShowApplication_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowApplication(SelectedApplication.ApplicationID));
        }

        private async void tsmEditApplication_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmAddEditLocalApplication(SelectedApplication.LocalDrivingLicenseApplicationID.Value));
            await LoadApplicationsAsync();
        }

        private async void tsmCancelApplication_Click(object sender, EventArgs e)
        {
            int applicationID = SelectedApplication.ApplicationID;
            if (!clsGlobal.Confirm("Cancel application [" + applicationID + "]?"))
                return;

            var response = await clsApplications.CancelAsync(applicationID);
            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("Application cancelled successfully.");
            await LoadApplicationsAsync();
        }
    }
}
