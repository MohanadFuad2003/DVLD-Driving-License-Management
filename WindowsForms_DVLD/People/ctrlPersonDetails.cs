using DVLD_Business.BusinessPeople;
using DVLD_Domain.PeopleDTO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlPersonDetails : UserControl
    {
        // 0 when no person is shown.
        public int PersonID { get; private set; }

        public ctrlPersonDetails()
        {
            InitializeComponent();
            lnkEditPerson.Enabled = false;
        }

        public async Task<bool> LoadPersonAsync(int personID)
        {
            var response = await clsPeople.GetByIDAsync(personID);
            if (!clsGlobal.IsSuccess(response))
            {
                Clear();
                return false;
            }

            PersonDetailsDTO person = response.Data;
            PersonID = person.PersonID;
            lblPersonID.Text = person.PersonID.ToString();
            lblNationalNo.Text = person.NationalNo;
            lblFullName.Text = person.FullName;
            lblGender.Text = person.Gendor == 0 ? "Male" : "Female";
            lblDateOfBirth.Text = person.DateOfBirth.ToString(clsGlobal.DateFormat);
            lblPhone.Text = person.Phone;
            lblEmail.Text = person.Email ?? "N/A";
            lblCountry.Text = person.CountryName;
            lblAddress.Text = person.Address;
            clsGlobal.ShowPersonImage(picPerson, person.ImagePath, person.Gendor);
            lnkEditPerson.Enabled = true;
            return true;
        }

        public void Clear()
        {
            PersonID = 0;

            foreach (Label label in new[] { lblPersonID, lblNationalNo, lblFullName, lblGender, lblDateOfBirth,
                                            lblPhone, lblEmail, lblCountry, lblAddress })
                label.Text = "N/A";

            clsGlobal.ShowPersonImage(picPerson, null, 0);
            lnkEditPerson.Enabled = false;
        }

        private async void lnkEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.OpenDialog(new frmAddEditPerson(PersonID));
            await LoadPersonAsync(PersonID);
        }
    }
}
