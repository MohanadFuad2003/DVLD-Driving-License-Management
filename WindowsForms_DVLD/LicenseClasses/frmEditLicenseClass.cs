using DVLD_Business.BusinessLicenseClasses;
using DVLD_Domain.LicenseClassesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // The classes are fixed, only the age, the validity and the fees can change.
    public partial class frmEditLicenseClass : Form
    {
        private readonly int _licenseClassID;

        public frmEditLicenseClass(int licenseClassID)
        {
            InitializeComponent();
            _licenseClassID = licenseClassID;
        }

        private void frmEditLicenseClass_Load(object sender, EventArgs e)
        {
            var response = clsLicenseClasses.GetByID(_licenseClassID);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            lblID.Text = response.Data.LicenseClassID.ToString();
            lblClassName.Text = response.Data.ClassName;
            lblDescription.Text = response.Data.ClassDescription;
            nudMinimumAge.Value = response.Data.MinimumAllowedAge;
            nudValidity.Value = response.Data.DefaultValidityLength;
            nudFees.Value = response.Data.ClassFees;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var response = clsLicenseClasses.Update(new UpdateLicenseClassDTO
            {
                LicenseClassID = _licenseClassID,
                MinimumAllowedAge = (byte)nudMinimumAge.Value,
                DefaultValidityLength = (byte)nudValidity.Value,
                ClassFees = nudFees.Value
            });

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("License class saved successfully.");
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
