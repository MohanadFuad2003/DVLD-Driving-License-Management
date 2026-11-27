using DVLD_Business.BusinessTests;
using DVLD_Business.BusinessTestTypes;
using DVLD_Domain.TestsDTO;
using DVLD_Domain.TestTypesDTO;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // The appointments of one test type for a local application.
    public partial class frmTestAppointments : Form
    {
        private readonly int _localDrivingLicenseApplicationID;
        private readonly enTestType _testType;

        public frmTestAppointments(int localDrivingLicenseApplicationID, enTestType testType)
        {
            InitializeComponent();
            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _testType = testType;
        }

        private TestAppointmentListDTO SelectedAppointment
        {
            get { return clsGlobal.GetSelected<TestAppointmentListDTO>(dgvAppointments); }
        }

        private void frmTestAppointments_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvAppointments);

            var testType = clsTestTypes.GetByID((int)_testType);
            if (clsGlobal.IsSuccess(testType))
                Text = lblTitle.Text = testType.Data.TestTypeTitle + " Appointments";

            LoadAppointments();
        }

        private void LoadAppointments()
        {
            ctrlLocalApplicationInfo1.LoadApplication(_localDrivingLicenseApplicationID);

            var key = new TestAppointmentKeyDTO
            {
                LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                TestTypeID = (int)_testType
            };
            clsGlobal.ShowList(dgvAppointments, lblRecords, clsTests.GetAppointments(key), "IsLocked");
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmScheduleTest(_localDrivingLicenseApplicationID, _testType, -1));
            LoadAppointments();
        }

        // A taken test cannot be changed.
        private void cmsAppointments_Opening(object sender, CancelEventArgs e)
        {
            if (SelectedAppointment == null)
            {
                e.Cancel = true;
                return;
            }

            tsmEditAppointment.Enabled = !SelectedAppointment.IsLocked;
            tsmTakeTest.Enabled = !SelectedAppointment.IsLocked;
        }

        private void tsmEditAppointment_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmScheduleTest(_localDrivingLicenseApplicationID, _testType,
                SelectedAppointment.TestAppointmentID));
            LoadAppointments();
        }

        private void tsmTakeTest_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmTakeTest(SelectedAppointment.TestAppointmentID));
            LoadAppointments();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
