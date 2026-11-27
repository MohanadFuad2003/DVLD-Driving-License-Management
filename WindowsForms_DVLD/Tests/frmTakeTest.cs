using DVLD_Business.BusinessTests;
using DVLD_Domain.TestsDTO;
using DVLD_Domain.TestTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmTakeTest : Form
    {
        private readonly int _testAppointmentID;
        private bool _isTheoryTest;

        public frmTakeTest(int testAppointmentID)
        {
            InitializeComponent();
            _testAppointmentID = testAppointmentID;
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            var response = clsTests.GetAppointmentByID(_testAppointmentID);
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
            lblAppointmentDate.Text = test.AppointmentDate.ToString(clsGlobal.DateFormat);
            lblFees.Text = test.TestFees.ToString("0.00");

            // The theory test result is saved with its grade out of 100.
            _isTheoryTest = test.TestTypeID == (int)enTestType.Theory;
            lblGrade.Visible = nudGrade.Visible = _isTheoryTest;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.Confirm("The result cannot be changed after saving. Save the result?"))
                return;

            var response = clsTests.AddTest(new AddTestDTO
            {
                TestAppointmentID = _testAppointmentID,
                TestResult = rbPass.Checked,
                Grade = _isTheoryTest ? (byte?)nudGrade.Value : null,
                Notes = clsGlobal.NullIfEmpty(txtNotes.Text),
                CreatedByUserID = clsGlobal.CurrentUserID
            });

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("Test result saved successfully.");
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
