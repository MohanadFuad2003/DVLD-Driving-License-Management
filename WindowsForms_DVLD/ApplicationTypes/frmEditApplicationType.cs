using DVLD_Business.BusinessApplicationTypes;
using DVLD_Domain.ApplicationTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmEditApplicationType : Form
    {
        private readonly enApplicationType _type;

        public frmEditApplicationType(enApplicationType type)
        {
            InitializeComponent();
            _type = type;
        }

        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            var response = clsApplicationTypes.GetByID(_type);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            lblID.Text = response.Data.ApplicationTypeID.ToString();
            txtTitle.Text = response.Data.ApplicationTypeTitle;
            nudFees.Value = response.Data.ApplicationFees;

            // Only the international license has a validity.
            nudValidity.Enabled = _type == enApplicationType.NewInternationalLicense;
            nudValidity.Value = response.Data.ValidityLength ?? 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var response = clsApplicationTypes.Update(new ApplicationTypeDTO
            {
                ApplicationTypeID = (int)_type,
                ApplicationTypeTitle = txtTitle.Text.Trim(),
                ApplicationFees = nudFees.Value,
                ValidityLength = nudValidity.Enabled ? (byte?)nudValidity.Value : null
            });

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("Application type saved successfully.");
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
