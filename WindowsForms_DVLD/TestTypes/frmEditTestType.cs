using DVLD_Business.BusinessTestTypes;
using DVLD_Domain.TestTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // The test types are fixed, only the fees can change.
    public partial class frmEditTestType : Form
    {
        private readonly int _testTypeID;

        public frmEditTestType(int testTypeID)
        {
            InitializeComponent();
            _testTypeID = testTypeID;
        }

        private async void frmEditTestType_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

            var response = await clsTestTypes.GetByIDAsync(_testTypeID);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            lblID.Text = response.Data.TestTypeID.ToString();
            lblTitle.Text = response.Data.TestTypeTitle;
            lblDescription.Text = response.Data.TestTypeDescription;
            nudFees.Value = response.Data.TestTypeFees;

            btnSave.Enabled = true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            Enabled = false;
            var response = await clsTestTypes.UpdateAsync(new UpdateTestTypeDTO
            {
                TestTypeID = _testTypeID,
                TestTypeFees = nudFees.Value
            });
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("Test type saved successfully.");
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
