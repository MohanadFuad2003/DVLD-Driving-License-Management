using DVLD_Business.BusinessLicenseClasses;
using DVLD_Domain.LicenseClassesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListLicenseClasses : Form
    {
        public frmListLicenseClasses()
        {
            InitializeComponent();
        }

        private void frmListLicenseClasses_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvClasses);
            LoadClasses();
        }

        private void LoadClasses()
        {
            clsGlobal.ShowList(dgvClasses, lblRecords, clsLicenseClasses.GetAll());
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            var licenseClass = clsGlobal.GetSelected<LicenseClassDTO>(dgvClasses);
            if (licenseClass == null)
                return;

            clsGlobal.OpenDialog(new frmEditLicenseClass(licenseClass.LicenseClassID));
            LoadClasses();
        }
    }
}
