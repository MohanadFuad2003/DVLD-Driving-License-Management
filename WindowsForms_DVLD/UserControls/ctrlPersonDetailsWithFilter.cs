using DVLD_Business.BusinessPersons;
using DVLD_Domain.PeopleDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD.UserControls
{
    public partial class ctrlPersonDetailsWithFilter : UserControl
    {
        public int SelectedPersonID { get; private set; } = -1;

        public ctrlPersonDetailsWithFilter()
        {
            InitializeComponent();
            cmbFindBy.SelectedIndex = 0;
        }

        // Other forms can display an already known person without searching again.
        public bool LoadPerson(int personID)
        {
            ClearSelection();
            if (!ctrlPersonDetails1.LoadPerson(personID))
                return false;

            SelectedPersonID = personID;
            return true;
        }

        public void ClearSelection()
        {
            SelectedPersonID = -1;
            ctrlPersonDetails1.ClearPerson();
        }

        private void cmbFindBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Clear();
            ClearSelection();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            // Changed search text is not an accepted person selection.
            ClearSelection();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cmbFindBy.SelectedIndex == 0 && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void btnFindPerson_Click(object sender, EventArgs e)
        {
            ClearSelection();
            string searchValue = txtFilterValue.Text.Trim();
            if (searchValue.Length == 0)
            {
                MessageBox.Show("Please enter a search value.");
                return;
            }

            int personID;
            if (cmbFindBy.SelectedIndex == 0)
            {
                if (!int.TryParse(searchValue, out personID) || personID <= 0)
                {
                    MessageBox.Show("Please enter a valid Person ID.");
                    return;
                }
            }
            else if (cmbFindBy.SelectedIndex == 1)
            {
                if (searchValue.Length > 20)
                {
                    MessageBox.Show("National No cannot exceed 20 characters.");
                    return;
                }

                var result = clsFindPerson.GetPersonIDByNationalNo(new NationalNoDTO
                {
                    NationalNo = searchValue
                });

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.OutputMessage);
                    return;
                }

                personID = result.Data;
                if (personID <= 0)
                {
                    MessageBox.Show("Person not found.");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please choose a search filter.");
                return;
            }

            LoadPerson(personID);
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.PersonAdded += OnPersonAdded;
            frm.ShowDialog();
            
        }

        private void OnPersonAdded(int personID)
        {
            LoadPerson(personID);
        }



        public void HideFilters()
        {
            grpFilter.Visible = false;

        }
    }
}
