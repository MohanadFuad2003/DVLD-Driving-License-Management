using DVLD_Business.BusinessApplicationTypes;
using DVLD_Business.BusinessLicenseClasses;
using DVLD_Business.BusinessLocalDrivingLicenseApplications;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using System;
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

        private void frmAddEditLocalApplication_Load(object sender, EventArgs e)
        {
            var classes = clsLicenseClasses.GetAll();
            if (!clsGlobal.IsSuccess(classes))
                return;

            cmbLicenseClass.DisplayMember = "ClassName";
            cmbLicenseClass.ValueMember = "LicenseClassID";
            cmbLicenseClass.DataSource = classes.Data;

            if (_localDrivingLicenseApplicationID == -1)
                ShowNewApplication();
            else
                LoadApplication();
        }

        private void ShowNewApplication()
        {
            var fees = clsApplicationTypes.GetByID(enApplicationType.NewLocalLicense);
            if (clsGlobal.IsSuccess(fees))
                lblFees.Text = fees.Data.ApplicationFees.ToString("0.00");

            lblApplicationDate.Text = DateTime.Today.ToString(clsGlobal.DateFormat);
            lblCreatedBy.Text = clsGlobal.CurrentUserName;
            cmbLicenseClass.SelectedValue = 3;
        }

        private void LoadApplication()
        {
            var response = clsLocalDrivingLicenseApplications.GetByID(_localDrivingLicenseApplicationID);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            LocalDrivingLicenseApplicationDetailsDTO application = response.Data;
            ctrlPersonFilter.LoadPerson(application.ApplicantPersonID);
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ctrlPersonFilter.PersonID == 0)
            {
                clsGlobal.ShowMessage("Please select a person first.");
                return;
            }

            if (_localDrivingLicenseApplicationID == -1)
            {
                var response = clsLocalDrivingLicenseApplications.Add(new AddLocalDrivingLicenseApplicationDTO
                {
                    ApplicantPersonID = ctrlPersonFilter.PersonID,
                    LicenseClassID = (int)cmbLicenseClass.SelectedValue,
                    CreatedByUserID = clsGlobal.CurrentUserID
                });

                if (!clsGlobal.IsSuccess(response))
                    return;

                _localDrivingLicenseApplicationID = response.Data;
                ShowEditMode();
            }
            else
            {
                var response = clsLocalDrivingLicenseApplications.Update(new UpdateLocalDrivingLicenseApplicationDTO
                {
                    LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                    LicenseClassID = (int)cmbLicenseClass.SelectedValue
                });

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
