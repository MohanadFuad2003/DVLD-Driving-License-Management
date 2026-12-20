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

        private async void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

            var response = await clsApplicationTypes.GetByIDAsync(_type);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            lblID.Text = response.Data.ApplicationTypeID.ToString();
            txtTitle.Text = response.Data.ApplicationTypeTitle;
            nudFees.Value = response.Data.ApplicationFees;

            nudValidity.Value = response.Data.ValidityLength ?? 0;

            // Only the international license has a validity, one year or more.
            nudValidity.Enabled = _type == enApplicationType.NewInternationalLicense;
            if (nudValidity.Enabled)
                nudValidity.Minimum = 1;

            btnSave.Enabled = true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var type = new ApplicationTypeDTO
            {
                ApplicationTypeID = (int)_type,
                ApplicationTypeTitle = txtTitle.Text.Trim(),
                ApplicationFees = nudFees.Value,
                ValidityLength = nudValidity.Enabled ? (byte?)nudValidity.Value : null
            };

            Enabled = false;
            var response = await clsApplicationTypes.UpdateAsync(type);
            Enabled = true;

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
