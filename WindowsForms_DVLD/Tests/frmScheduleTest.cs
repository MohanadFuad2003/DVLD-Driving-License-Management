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

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            GenericResponse<TestDetailsDTO> response = _testAppointmentID == -1
                ? clsTests.GetNewAppointment(new TestAppointmentKeyDTO
                {
                    LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                    TestTypeID = (int)_testType
                })
                : clsTests.GetAppointmentByID(_testAppointmentID);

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
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            GenericResponse<int> response;

            if (_testAppointmentID == -1)
            {
                response = clsTests.AddAppointment(new AddTestAppointmentDTO
                {
                    LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                    TestTypeID = (int)_testType,
                    AppointmentDate = dtpAppointmentDate.Value.Date,
                    CreatedByUserID = clsGlobal.CurrentUserID
                });
            }
            else
            {
                response = clsTests.UpdateAppointment(new UpdateTestAppointmentDTO
                {
                    TestAppointmentID = _testAppointmentID,
                    AppointmentDate = dtpAppointmentDate.Value.Date
                });
            }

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
