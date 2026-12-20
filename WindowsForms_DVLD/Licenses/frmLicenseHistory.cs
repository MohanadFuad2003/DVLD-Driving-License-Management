using DVLD_Business.BusinessInternationalLicenses;
using DVLD_Business.BusinessLicenses;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.InternationalLicensesDTO;
using DVLD_Domain.LicensesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // All the local and international licenses of a person.
    public partial class frmLicenseHistory : Form
    {
        private readonly int _personID;

        public frmLicenseHistory(int personID)
        {
            InitializeComponent();
            _personID = personID;
        }

        private async void frmLicenseHistory_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvLocalLicenses);
            clsGlobal.SelectRowOnRightClick(dgvInternationalLicenses);

            await ctrlPersonDetails1.LoadPersonAsync(_personID);
            await clsGlobal.ShowListAsync(dgvLocalLicenses, null, clsLicenses.GetPersonLicensesAsync(_personID));

            var search = new clsGenericSearch { FilterBy = "Person ID", SearchValue = _personID.ToString() };
            await clsGlobal.ShowListAsync(dgvInternationalLicenses, null, clsInternationalLicenses.SearchAsync(search),
                "NationalNo", "FullName", "PersonID");
        }

        private void tsmShowLocalLicense_Click(object sender, EventArgs e)
        {
            var license = clsGlobal.GetSelected<LicenseListDTO>(dgvLocalLicenses);
            if (license != null)
                clsGlobal.OpenDialog(new frmShowLicense(license.LicenseID));
        }

        private void tsmShowInternationalLicense_Click(object sender, EventArgs e)
        {
            var license = clsGlobal.GetSelected<InternationalLicenseListDTO>(dgvInternationalLicenses);
            if (license != null)
                clsGlobal.OpenDialog(new frmShowInternationalLicense(license.InternationalLicenseID));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
