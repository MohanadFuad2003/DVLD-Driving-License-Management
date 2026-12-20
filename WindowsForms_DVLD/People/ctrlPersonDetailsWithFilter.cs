using DVLD_Business.BusinessPeople;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlPersonDetailsWithFilter : UserControl
    {
        private bool _isSearching;

        // 0 when no person is selected.
        public int PersonID
        {
            get { return ctrlPersonDetails1.PersonID; }
        }

        public ctrlPersonDetailsWithFilter()
        {
            InitializeComponent();
            cmbFindBy.SelectedIndex = 0;
        }

        public async Task LoadPersonAsync(int personID)
        {
            await ctrlPersonDetails1.LoadPersonAsync(personID);
        }

        // The person of a saved record cannot be changed.
        public void DisableFilter()
        {
            gbFilter.Enabled = false;
        }

        private async void btnFind_Click(object sender, EventArgs e)
        {
            if (_isSearching)
                return;

            _isSearching = true;
            await FindPersonAsync();
            _isSearching = false;
        }

        private async Task FindPersonAsync()
        {
            string value = txtFindValue.Text.Trim();

            if (cmbFindBy.Text == "Person ID")
            {
                int.TryParse(value, out int personID);
                await LoadPersonAsync(personID);
                return;
            }

            var response = await clsPeople.GetPersonIDByNationalNoAsync(value);
            if (clsGlobal.IsSuccess(response))
                await LoadPersonAsync(response.Data);
        }

        private void txtFindValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            btnFind.PerformClick();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            using (var frm = new frmAddEditPerson(-1))
            {
                frm.PersonAdded += OnPersonAdded;
                frm.ShowDialog();
            }
        }

        // Called by frmAddEditPerson after the new person is saved.
        private async void OnPersonAdded(int personID)
        {
            await LoadPersonAsync(personID);
        }
    }
}
