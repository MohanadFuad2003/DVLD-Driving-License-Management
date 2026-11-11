using DVLD_Business.BusinessApplcationTypes;
using DVLD_Business.BusinessLocalDrivingLicenseApplications;
using DVLD_Business.BussinessLicenseClasses;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using System;
using System.Windows.Forms;
using WindowsForms_DVLD.Global;

namespace WindowsForms_DVLD.FRM_LOCALLISENCE
{
    public partial class frmLocalLiscense : Form
    {
        private int _localDrivingLicenseApplicationID;
        private bool _applicationInfoLoaded;

        public frmLocalLiscense(int val)
        {
            InitializeComponent();
            _localDrivingLicenseApplicationID = val;
            lblCreatedByValue.Text = clsGlobal.CurrentUserName ?? "???";
            Load += frmLocalLiscense_Load;
        }

        private void frmLocalLiscense_Load(object sender, EventArgs e)
        {
            if (_localDrivingLicenseApplicationID == -1)
                return;

            if (_localDrivingLicenseApplicationID <= 0 || !LoadExistingApplication())
                Close();
        }

        private bool LoadApplicationInfo()
        {
            if (ctrlPersonDetailsWithFilter1.SelectedPersonID <= 0)
            {
                MessageBox.Show("Please select a person first.", "Person Required",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (_applicationInfoLoaded)
                return true;

            var classesResponse = clsLicensessClasses.GetAllLicenseClasses();
            if (!classesResponse.IsSuccess)
            {
                MessageBox.Show(classesResponse.OutputMessage, "Load License Classes Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (classesResponse.Data == null || classesResponse.Data.Count == 0)
            {
                MessageBox.Show("No license classes found.", "License Classes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            var feeResponse = clsManageTypes.GetApplicationTypeByID(1);
            if (!feeResponse.IsSuccess || feeResponse.Data == null)
            {
                MessageBox.Show(feeResponse.IsSuccess ? "Application fee not found." : feeResponse.OutputMessage,
                    "Load Application Fee Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            cmbLicenseClasses.DisplayMember = "ClassName";
            cmbLicenseClasses.ValueMember = "LicenseClassID";
            cmbLicenseClasses.DataSource = classesResponse.Data;
            lblVlaueDateApplication.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblApplicationFeesValue.Text = feeResponse.Data.ApplicationFees.ToString("0.00");
            _applicationInfoLoaded = true;
            return true;
        }

        private bool LoadExistingApplication()
        {
            var response = clsLocalDrivingLicenseApplications.GetByID(_localDrivingLicenseApplicationID);
            if (!response.IsSuccess || response.Data == null)
            {
                MessageBox.Show(response.IsSuccess ? "Application not found." : response.OutputMessage,
                    "Load Application Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            var application = response.Data;
            if (!ctrlPersonDetailsWithFilter1.LoadPerson(application.ApplicantPersonID) ||
                !LoadApplicationInfo())
                return false;

            cmbLicenseClasses.SelectedValue = application.LicenseClassID;
            if (cmbLicenseClasses.SelectedIndex < 0)
            {
                MessageBox.Show("The application's license class was not found.", "Load Application Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            lblValueApplcationID.Text = application.LocalDrivingLicenseApplicationID.ToString();
            lblVlaueDateApplication.Text = application.ApplicationDate.ToString("dd/MM/yyyy");
            lblApplicationFeesValue.Text = application.PaidFees.ToString("0.00");
            lblCreatedByValue.Text = application.CreatedByUserName;
            lblPageTitle.Text = "Edit Local Driving License Application";
            lblPageDescription.Text = "LOCAL DRIVING LICENSE   /   Edit application";

            // Editing an existing application must not change its applicant.
            ctrlPersonDetailsWithFilter1.HideFilters();

            // Only a New application can be edited.
            bool canEdit = application.ApplicationStatus == 1;
            cmbLicenseClasses.Enabled = canEdit;
            btnSave.Enabled = canEdit;

            return true;
        }

        private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == ApplcationInfoTabPage2 && !LoadApplicationInfo())
            {
                e.Cancel = true;
                return;
            }

            bool personalInfo = e.TabPage == PersonalInfoTabPage1;
            lblStepNumber.Text = personalInfo ? "STEP 01 / 02" : "STEP 02 / 02";
            lblStepDescription.Text = personalInfo ? "Applicant details" : "Application details";
            lblFooterHint.Text = personalInfo
                ? "STEP 1 OF 2    /    Select a person, then open Application Info"
                : "STEP 2 OF 2    /    Application details";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (TabControl1.SelectedTab != ApplcationInfoTabPage2)
            {
                MessageBox.Show("Please open Application Info before saving.");
                return;
            }

            if (!(cmbLicenseClasses.SelectedValue is int))
            {
                MessageBox.Show("Please select a valid license class.");
                return;
            }

            int licenseClassID = (int)cmbLicenseClasses.SelectedValue;
            if (licenseClassID <= 0)
            {
                MessageBox.Show("Please select a valid license class.");
                return;
            }

            if (_localDrivingLicenseApplicationID == -1)
            {
                int personID = ctrlPersonDetailsWithFilter1.SelectedPersonID;
                if (personID <= 0)
                {
                    MessageBox.Show("Please select a person first.");
                    return;
                }

                if (clsGlobal.CurrentUserID <= 0)
                {
                    MessageBox.Show("No logged-in user found.");
                    return;
                }

                var dto = new AddLocalDrivingLicenseApplicationDTO
                {
                    ApplicantPersonID = personID,
                    LicenseClassID = licenseClassID,
                    CreatedByUserID = clsGlobal.CurrentUserID
                };

                var response = clsLocalDrivingLicenseApplications.AddNewLocalDrivingLicenseApplication(dto);
                if (!response.IsSuccess)
                {
                    MessageBox.Show(response.OutputMessage, "Save Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _localDrivingLicenseApplicationID = response.Data;
                lblValueApplcationID.Text = response.Data.ToString();
                if (!LoadExistingApplication())
                {
                    btnSave.Enabled = false;
                    MessageBox.Show("The application was saved, but its details could not be reloaded. Please reopen it by its ID.",
                        "Application Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Application added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var updateDTO = new UpdateLocalDrivingLicenseApplicationDTO
            {
                LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                LicenseClassID = licenseClassID
            };

            var updateResponse = clsLocalDrivingLicenseApplications.UpdateLocalDrivingLicenseApplication(updateDTO);
            if (!updateResponse.IsSuccess)
            {
                MessageBox.Show(updateResponse.OutputMessage, "Update Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!LoadExistingApplication())
            {
                btnSave.Enabled = false;
                MessageBox.Show("The application was updated, but its details could not be reloaded. Please reopen it by its ID.",
                    "Application Updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Application updated successfully.", "Success",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
