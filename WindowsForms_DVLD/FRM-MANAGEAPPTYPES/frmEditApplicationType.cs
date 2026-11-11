
using DVLD_Business.BusinessApplcationTypes;
using DVLD_Domain.ApplicationTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD.FRM_MANAGEAPPTYPES
{
    public partial class frmEditApplicationType : Form
    {
        private readonly int _applicationTypeID;

        public frmEditApplicationType(int applicationTypeID)
        {
            InitializeComponent();
            _applicationTypeID = applicationTypeID;
        }

        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            var response = clsManageTypes.GetApplicationTypeByID(_applicationTypeID);

            if (!response.IsSuccess || response.Data == null)
            {
                MessageBox.Show(response.OutputMessage, "Load Failed",MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            lblIDValue.Text = response.Data.ApplicationTypeID.ToString();
            txtTitle.Text = response.Data.ApplicationTypeTitle;
            txtFees.Text = response.Data.ApplicationFees.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Title is required.", "Validation",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtFees.Text.Trim(), out decimal fees))
            {
                MessageBox.Show("Please enter valid fees.", "Validation",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UpdateApplicationTypeDTO type = new UpdateApplicationTypeDTO
            {
                ApplicationTypeID = _applicationTypeID,
                ApplicationTypeTitle = title,
                ApplicationFees = fees
            };

            var response = clsManageTypes.UpdateApplicationType(type);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage, "Update Failed",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Application type updated successfully.","Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
