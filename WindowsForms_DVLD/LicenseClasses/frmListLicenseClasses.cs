using DVLD_Business.BusinessLicenseClasses;
using DVLD_Domain.LicenseClassesDTO;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListLicenseClasses : Form
    {
        public frmListLicenseClasses()
        {
            InitializeComponent();
        }

        private async void frmListLicenseClasses_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvClasses);
            await LoadClassesAsync();
        }

        private async Task LoadClassesAsync()
        {
            await clsGlobal.ShowListAsync(dgvClasses, lblRecords, clsLicenseClasses.GetAllAsync());
        }

        private async void tsmEdit_Click(object sender, EventArgs e)
        {
            var licenseClass = clsGlobal.GetSelected<LicenseClassDTO>(dgvClasses);
            if (licenseClass == null)
                return;

            clsGlobal.OpenDialog(new frmEditLicenseClass(licenseClass.LicenseClassID));
            await LoadClassesAsync();
        }
    }
}
