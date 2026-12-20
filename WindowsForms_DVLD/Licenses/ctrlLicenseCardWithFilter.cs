using DVLD_Domain.LicensesDTO;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlLicenseCardWithFilter : UserControl
    {
        private bool _isSearching;

        // Raised after every search. License is null when it was not found.
        public event EventHandler LicenseSelected;

        public LicenseDetailsDTO License
        {
            get { return ctrlLicenseCard1.License; }
        }

        public ctrlLicenseCardWithFilter()
        {
            InitializeComponent();
        }

        public async Task LoadLicenseAsync(int licenseID)
        {
            txtLicenseID.Text = licenseID.ToString();
            await FindLicenseAsync();
        }

        // The license of a finished service cannot be changed.
        public void DisableFilter()
        {
            gbFilter.Enabled = false;
        }

        private async Task FindLicenseAsync()
        {
            if (_isSearching)
                return;

            int.TryParse(txtLicenseID.Text.Trim(), out int licenseID);

            _isSearching = true;
            await ctrlLicenseCard1.LoadLicenseAsync(licenseID);
            _isSearching = false;

            LicenseSelected?.Invoke(this, EventArgs.Empty);
        }

        private async void btnFind_Click(object sender, EventArgs e)
        {
            await FindLicenseAsync();
        }

        private async void txtLicenseID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            await FindLicenseAsync();
        }
    }
}
