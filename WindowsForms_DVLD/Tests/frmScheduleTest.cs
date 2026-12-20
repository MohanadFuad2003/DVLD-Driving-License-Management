using DVLD_Business.BusinessTests;
using DVLD_Domain.Responses;
using DVLD_Domain.TestsDTO;
using DVLD_Domain.TestTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // Schedules a new test appointment (appointment ID -1) or changes the date of an open one.
    public partial class frmScheduleTest : Form
    {
        private readonly int _localDrivingLicenseApplicationID;
        private readonly enTestType _testType;
        private readonly int _testAppointmentID;

        public frmScheduleTest(int localDrivingLicenseApplicationID, enTestType testType, int testAppointmentID)
        {
            InitializeComponent();
            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _testType = testType;
            _testAppointmentID = testAppointmentID;
        }

        private async void frmScheduleTest_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

            GenericResponse<TestDetailsDTO> response = _testAppointmentID == -1
                ? await clsTests.GetNewAppointmentAsync(new TestAppointmentKeyDTO
                {
                    LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                    TestTypeID = (int)_testType
                })
                : await clsTests.GetAppointmentByIDAsync(_testAppointmentID);

            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            TestDetailsDTO test = response.Data;
            lblTestType.Text = test.TestTypeTitle;
            lblLocalAppID.Text = test.LocalDrivingLicenseApplicationID.ToString();
            lblClassName.Text = test.ClassName;
            lblFullName.Text = test.FullName;
            lblTrial.Text = test.Trial.ToString();
            lblTestFees.Text = test.TestFees.ToString("0.00");

            // A failed test is retaken through a paid Retake Test application.
            lblRetakeFees.Text = test.RetakeFees.ToString("0.00");
            lblTotalFees.Text = (test.TestFees + test.RetakeFees).ToString("0.00");
            gbRetake.Enabled = test.RetakeFees > 0;

            dtpAppointmentDate.MinDate = DateTime.Today;
            dtpAppointmentDate.Value = test.AppointmentDate < DateTime.Today ? DateTime.Today : test.AppointmentDate;

            if (_testAppointmentID != -1)
                Text = "Edit Test Appointment";

            btnSave.Enabled = true;
            btnSave.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            GenericResponse<int> response;

            Enabled = false;
            if (_testAppointmentID == -1)
            {
                response = await clsTests.AddAppointmentAsync(new AddTestAppointmentDTO
                {
                    LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                    TestTypeID = (int)_testType,
                    AppointmentDate = dtpAppointmentDate.Value.Date,
                    CreatedByUserID = clsGlobal.CurrentUserID
                });
            }
            else
            {
                response = await clsTests.UpdateAppointmentAsync(new UpdateTestAppointmentDTO
                {
                    TestAppointmentID = _testAppointmentID,
                    AppointmentDate = dtpAppointmentDate.Value.Date
                });
            }

            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("Appointment saved successfully.");
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
