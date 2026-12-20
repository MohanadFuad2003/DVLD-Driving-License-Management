using DVLD_Business.BusinessDrivers;
using DVLD_Domain.DriversDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListDrivers : Form
    {
        public frmListDrivers()
        {
            InitializeComponent();
        }

        private DriverListDTO SelectedDriver
        {
            get { return clsGlobal.GetSelected<DriverListDTO>(dgvDrivers); }
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvDrivers);
            ctrlFilter.SetFilters("Driver ID", "Person ID", "National No", "Full Name");
        }

        private async void ctrlFilter_Search(object sender, EventArgs e)
        {
            await clsGlobal.ShowListAsync(dgvDrivers, lblRecords, clsDrivers.SearchAsync(ctrlFilter.GetSearch()));
        }

        private void tsmShowPerson_Click(object sender, EventArgs e)
        {
            if (SelectedDriver != null)
                clsGlobal.OpenDialog(new frmShowPersonDetails(SelectedDriver.PersonID));
        }

        private void tsmLicenseHistory_Click(object sender, EventArgs e)
        {
            if (SelectedDriver != null)
                clsGlobal.OpenDialog(new frmLicenseHistory(SelectedDriver.PersonID));
        }
    }
}
