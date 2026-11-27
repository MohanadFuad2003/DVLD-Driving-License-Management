using DVLD_Business.BusinessPeople;
using DVLD_Domain.PeopleDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListPeople : Form
    {
        public frmListPeople()
        {
            InitializeComponent();
        }

        private PersonListDTO SelectedPerson
        {
            get { return clsGlobal.GetSelected<PersonListDTO>(dgvPeople); }
        }

        private void frmListPeople_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvPeople);
            ctrlFilter.SetChoices("Gender", "Male", "Female");
            ctrlFilter.SetFilters("Person ID", "National No", "First Name", "Second Name", "Third Name", "Last Name",
                "Gender", "Nationality", "Phone", "Email");
        }

        private void LoadPeople()
        {
            clsGlobal.ShowList(dgvPeople, lblRecords, clsPeople.Search(ctrlFilter.GetSearch()));
        }

        private void ctrlFilter_Search(object sender, EventArgs e)
        {
            LoadPeople();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmAddEditPerson(-1));
            LoadPeople();
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            if (SelectedPerson == null)
                return;

            clsGlobal.OpenDialog(new frmShowPersonDetails(SelectedPerson.PersonID));
            LoadPeople();
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            if (SelectedPerson == null)
                return;

            clsGlobal.OpenDialog(new frmAddEditPerson(SelectedPerson.PersonID));
            LoadPeople();
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            PersonListDTO person = SelectedPerson;
            if (person == null || !clsGlobal.Confirm("Delete person [" + person.PersonID + "]?"))
                return;

            var response = clsPeople.Delete(person.PersonID);
            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.DeleteImage(response.Data);
            clsGlobal.ShowMessage("Person deleted successfully.");
            LoadPeople();
        }
    }
}
