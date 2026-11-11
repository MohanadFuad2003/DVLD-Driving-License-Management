using DVLD_Business.BusinessPersons;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListPeople : Form
    {
        public frmListPeople()
        {
            InitializeComponent();
        }

        private void DisplayPeople(List<PersonListDTO> people)
        {
            people = people ?? new List<PersonListDTO>();
            lblNoData.Text = "No data found.";
            dgvPeople.DataSource = people;
            dgvPeople.Visible = people.Count > 0;
            lblNoData.Visible = people.Count == 0;
            lblListTitle.Text ="# Records: " + people.Count;
        }

        private void LoadPeople()
        {
            var response = clsGetAllPersons.GetAllPersons();

            if (!response.IsSuccess)
            {
                DisplayPeople(null);
                lblNoData.Text = "Unable to load people.";
                MessageBox.Show(response.OutputMessage, "Load Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DisplayPeople(response.Data);
        }

        private bool TryGetSelectedPersonID(out int personID)
        {
            personID = 0;

            if (dgvPeople.CurrentRow == null)
                return false;

            object value =dgvPeople.CurrentRow.Cells["PersonID"].Value;

            if (value == null)
                return false;

            return int.TryParse(value.ToString(),out personID);
        }

        private void OpenPersonForm(int personID)
        {
            frmAddEditPerson frm =new frmAddEditPerson(personID);

            frm.ShowDialog();

            LoadPeople();
        }

        private void frmListPeople_Load(object sender,EventArgs e)
        {
            cmbFilterBy.SelectedIndex = 0;
        }

        private void btnAddPerson_Click(object sender,EventArgs e)
        {
            OpenPersonForm(-1);
        }

        private void tsmiEditPerson_Click(object sender,EventArgs e)
        {
            if (!TryGetSelectedPersonID(out int personID))
                return;

            OpenPersonForm(personID);
        }

        private void deleteToolStripMenuItem_Click(object sender,EventArgs e)
        {
            if (!TryGetSelectedPersonID(out int personID))
                return;

            DialogResult result = MessageBox.Show("Are you sure you want to delete this person?",
                "Confirm Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            GenericResponse<string> response = clsDeletePerson.DeletePerson(personID);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage, "Delete Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrWhiteSpace(response.Data))
            {
                try
                {
                    if (File.Exists(response.Data))
                        File.Delete(response.Data);
                }
                catch (IOException)
                {
                    MessageBox.Show("Person deleted, but the image could not be removed.",
                        "Image Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show("Person deleted, but access to the image was denied.",
                        "Image Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            MessageBox.Show("Person deleted successfully.", "Deleted",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadPeople();
        }

        private void detailsToolStripMenuItem_Click(object sender,EventArgs e)
        {
            if (!TryGetSelectedPersonID(out int personID))
                return;

            frmShowPersonDetails frm = new frmShowPersonDetails(personID);

            frm.ShowDialog();

            LoadPeople();
        }

        private void txtFilterValue_KeyPress(object sender,KeyPressEventArgs e)
        {
            if (cmbFilterBy.SelectedIndex == 1)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void cmbFilterBy_SelectedIndexChanged(object sender,EventArgs e)
        {
            txtFilterValue.Clear();

            if (cmbFilterBy.SelectedIndex == 0)
            {
                txtFilterValue.Enabled = false; 
                LoadPeople();
                return;
            }

            txtFilterValue.Enabled = true;
        }

        private void btnSearch_Click(object sender,EventArgs e)
        {
            if (cmbFilterBy.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a filter.");

                return;
            }

            if (string.IsNullOrWhiteSpace(txtFilterValue.Text))
            {
                MessageBox.Show("Please enter a search value.");

                return;
            }

            var response = clsGetAllPeopleByFilter.GetAllPeopleByFilter(cmbFilterBy.Text.Trim(),txtFilterValue.Text.Trim());

            if (!response.IsSuccess)
            {
                DisplayPeople(null);
                lblNoData.Text = "Unable to search people.";
                MessageBox.Show(response.OutputMessage, "Search Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DisplayPeople(response.Data);
        }
    }
}