using DVLD_Business.BusinessTestTypes;
using DVLD_Domain.TestTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD.FRM_TESTTYPES
{
    public partial class frmEditTestType : Form
    {
        private readonly int _testTypeID;

        public frmEditTestType(int testTypeID)
        {
            InitializeComponent();
            _testTypeID = testTypeID;
        }

        private void frmEditTestType_Load(object sender, EventArgs e)
        {
            var response = clsTestTypes.GetTestTypeByID(_testTypeID);

            if (!response.IsSuccess || response.Data == null)
            {
                MessageBox.Show(response.OutputMessage, "Load Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            lblIDValue.Text = response.Data.TestTypeID.ToString();
            txtTitle.Text = response.Data.TestTypeTitle;
            txtDescription.Text = response.Data.TestTypeDescription;
            txtFees.Text = response.Data.TestTypeFees.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Title is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Description is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtFees.Text.Trim(), out decimal fees))
            {
                MessageBox.Show("Please enter valid fees.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TestTypeDTO type = new TestTypeDTO
            {
                TestTypeID = _testTypeID,
                TestTypeTitle = title,
                TestTypeDescription = description,
                TestTypeFees = fees
            };

            var response = clsTestTypes.UpdateTestType(type);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage, "Update Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Test type updated successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
