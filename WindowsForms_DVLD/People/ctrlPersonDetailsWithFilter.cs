using DVLD_Business.BusinessPeople;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlPersonDetailsWithFilter : UserControl
    {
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

        public void LoadPerson(int personID)
        {
            ctrlPersonDetails1.LoadPerson(personID);
        }

        // The person of a saved record cannot be changed.
        public void DisableFilter()
        {
            gbFilter.Enabled = false;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string value = txtFindValue.Text.Trim();

            if (cmbFindBy.Text == "Person ID")
            {
                int.TryParse(value, out int personID);
                LoadPerson(personID);
                return;
            }

            var response = clsPeople.GetPersonIDByNationalNo(value);
            if (clsGlobal.IsSuccess(response))
                LoadPerson(response.Data);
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
        private void OnPersonAdded(int personID)
        {
            LoadPerson(personID);
        }
    }
}
