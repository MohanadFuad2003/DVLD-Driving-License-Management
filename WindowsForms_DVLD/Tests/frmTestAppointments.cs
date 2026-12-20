using DVLD_Business.BusinessTests;
using DVLD_Business.BusinessTestTypes;
using DVLD_Domain.TestsDTO;
using DVLD_Domain.TestTypesDTO;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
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

        private async void frmTestAppointments_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvAppointments);

            var testType = await clsTestTypes.GetByIDAsync((int)_testType);
            if (clsGlobal.IsSuccess(testType))
                Text = lblTitle.Text = testType.Data.TestTypeTitle + " Appointments";

            await LoadAppointmentsAsync();
        }

        private async Task LoadAppointmentsAsync()
        {
            await ctrlLocalApplicationInfo1.LoadApplicationAsync(_localDrivingLicenseApplicationID);

            var key = new TestAppointmentKeyDTO
            {
                LocalDrivingLicenseApplicationID = _localDrivingLicenseApplicationID,
                TestTypeID = (int)_testType
            };
            await clsGlobal.ShowListAsync(dgvAppointments, lblRecords, clsTests.GetAppointmentsAsync(key), "IsLocked");
        }

        private async void btnAddAppointment_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmScheduleTest(_localDrivingLicenseApplicationID, _testType, -1));
            await LoadAppointmentsAsync();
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

        private async void tsmEditAppointment_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmScheduleTest(_localDrivingLicenseApplicationID, _testType,
                SelectedAppointment.TestAppointmentID));
            await LoadAppointmentsAsync();
        }

        private async void tsmTakeTest_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmTakeTest(SelectedAppointment.TestAppointmentID));
            await LoadAppointmentsAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
