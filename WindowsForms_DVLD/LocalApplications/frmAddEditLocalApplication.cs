using DVLD_Business.BusinessApplicationTypes;
using DVLD_Business.BusinessLicenseClasses;
using DVLD_Business.BusinessLocalDrivingLicenseApplications;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmAddEditLocalApplication : Form
    {
        // -1 until a new application is saved.
        private int _localDrivingLicenseApplicationID;

        public frmAddEditLocalApplication(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private async void frmAddEditLocalApplication_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

            var classes = await clsLicenseClasses.GetAllAsync();
            if (!clsGlobal.IsSuccess(classes))
                return;

            cmbLicenseClass.DisplayMember = "ClassName";
            cmbLicenseClass.ValueMember = "LicenseClassID";
            cmbLicenseClass.DataSource = classes.Data;

            if (_localDrivingLicenseApplicationID == -1)
                await ShowNewApplicationAsync();
            else
                await LoadApplicationAsync();

            btnSave.Enabled = true;
        }

        private async Task ShowNewApplicationAsync()
        {
            var fees = await clsApplicationTypes.GetByIDAsync(enApplicationType.NewLocalLicense);
            if (clsGlobal.IsSuccess(fees))
                lblFees.Text = fees.Data.ApplicationFees.ToString("0.00");

            lblApplicationDate.Text = DateTime.Today.ToString(clsGlobal.DateFormat);
            lblCreatedBy.Text = clsGlobal.CurrentUserName;
            cmbLicenseClass.SelectedValue = 3;
        }

        private async Task LoadApplicationAsync()
        {
            var response = await clsLocalDrivingLicenseApplications.GetByIDAsync(_localDrivingLicenseApplicationID);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            LocalDrivingLicenseApplicationDetailsDTO application = response.Data;
            await ctrlPersonFilter.LoadPersonAsync(application.ApplicantPersonID);
            cmbLicenseClass.SelectedValue = application.LicenseClassID;
            lblApplicationDate.Text = application.ApplicationDate.ToString(clsGlobal.DateFormat);
            lblFees.Text = application.PaidFees.ToString("0.00");
            lblCreatedBy.Text = application.CreatedByUserName;
            ShowEditMode();
        }

        private void ShowEditMode()
        {
            Text = "Update Local Driving License Application";
            lblLocalAppID.Text = _localDrivingLicenseApplicationID.ToString();
            ctrlPersonFilter.DisableFilter();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (ctrlPersonFilter.PersonID == 0)
            {
                clsGlobal.ShowMessage("Please select a person first.");
                return;
            }

            if (_localDrivingLicenseApplicationID == -1)
            {
                Enabled = false;
                var response = await clsLocalDrivingLicenseApplications.AddAsync(new AddLocalDrivingLicenseApplicationDTO
                {
                    ApplicantPersonID = ctrlPersonFilter.PersonID,
                    LicenseClassID = (int)cmbLicenseClass.SelectedValue,
                    CreatedByUserID = clsGlobal.CurrentUserID
                });
                Enabled = true;

                if (!clsGlobal.IsSuccess(response))
                    return;

                _localDrivingLicenseApplicationID = response.Data;
                ShowEditMode();
            }
            else
            {
                Enabled = false;
                var response = await clsLocalDrivingLicenseApplications.UpdateAsync(new UpdateLocalDrivingLicenseApplicationDTO
                {
                    LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                    LicenseClassID = (int)cmbLicenseClass.SelectedValue
                });
                Enabled = true;

                if (!clsGlobal.IsSuccess(response))
                    return;
            }

            clsGlobal.ShowMessage("Application saved successfully.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
