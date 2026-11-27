using DVLD_Business.BusinessDetainedLicenses;
using DVLD_Domain.DetainedLicensesDTO;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListDetainedLicenses : Form
    {
        public frmListDetainedLicenses()
        {
            InitializeComponent();
        }

        private DetainedLicenseListDTO SelectedDetain
        {
            get { return clsGlobal.GetSelected<DetainedLicenseListDTO>(dgvDetained); }
        }

        private void frmListDetainedLicenses_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvDetained);
            ctrlFilter.SetChoices("Is Released", "Yes", "No");
            ctrlFilter.SetFilters("Detain ID", "License ID", "National No", "Full Name", "Is Released");
        }

        private void LoadDetainedLicenses()
        {
            clsGlobal.ShowList(dgvDetained, lblRecords, clsDetainedLicenses.Search(ctrlFilter.GetSearch()), "PersonID");
        }

        private void ctrlFilter_Search(object sender, EventArgs e)
        {
            LoadDetainedLicenses();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmDetainLicense());
            LoadDetainedLicenses();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmReleaseDetainedLicense(0));
            LoadDetainedLicenses();
        }

        private void cmsDetained_Opening(object sender, CancelEventArgs e)
        {
            if (SelectedDetain == null)
            {
                e.Cancel = true;
                return;
            }

            tsmRelease.Enabled = !SelectedDetain.IsReleased;
        }

        private void tsmShowPerson_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowPersonDetails(SelectedDetain.PersonID));
        }

        private void tsmShowLicense_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmShowLicense(SelectedDetain.LicenseID));
        }

        private void tsmLicenseHistory_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmLicenseHistory(SelectedDetain.PersonID));
        }

        private void tsmRelease_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmReleaseDetainedLicense(SelectedDetain.LicenseID));
            LoadDetainedLicenses();
        }
    }
}
