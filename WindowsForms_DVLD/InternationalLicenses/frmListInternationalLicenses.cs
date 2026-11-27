using DVLD_Business.BusinessInternationalLicenses;
using DVLD_Domain.InternationalLicensesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListInternationalLicenses : Form
    {
        public frmListInternationalLicenses()
        {
            InitializeComponent();
        }

        private InternationalLicenseListDTO SelectedLicense
        {
            get { return clsGlobal.GetSelected<InternationalLicenseListDTO>(dgvLicenses); }
        }

        private void frmListInternationalLicenses_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvLicenses);
            ctrlFilter.SetChoices("Is Active", "Yes", "No");
            ctrlFilter.SetFilters("International License ID", "Local License ID", "Person ID", "National No", "Is Active");
        }

        private void LoadLicenses()
        {
            clsGlobal.ShowList(dgvLicenses, lblRecords, clsInternationalLicenses.Search(ctrlFilter.GetSearch()), "PersonID");
        }

        private void ctrlFilter_Search(object sender, EventArgs e)
        {
            LoadLicenses();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmIssueInternationalLicense());
            LoadLicenses();
        }

        private void tsmShowPerson_Click(object sender, EventArgs e)
        {
            if (SelectedLicense != null)
                clsGlobal.OpenDialog(new frmShowPersonDetails(SelectedLicense.PersonID));
        }

        private void tsmShowLicense_Click(object sender, EventArgs e)
        {
            if (SelectedLicense != null)
                clsGlobal.OpenDialog(new frmShowInternationalLicense(SelectedLicense.InternationalLicenseID));
        }

        private void tsmLicenseHistory_Click(object sender, EventArgs e)
        {
            if (SelectedLicense != null)
                clsGlobal.OpenDialog(new frmLicenseHistory(SelectedLicense.PersonID));
        }
    }
}
