using DVLD_Business.BusinessCountries;
using DVLD_Business.BusinessPersons;
using DVLD_Domain.PeopleDTO;
using System.IO;
using System.Windows.Forms;

namespace WindowsForms_DVLD.UserControls
{
    public partial class ctrlPersonDetails : UserControl
    {
        private int _personID = -1;

        public ctrlPersonDetails()
        {
            InitializeComponent();
            ClearPerson();
        }

        public void ClearPerson()
        {
            _personID = -1;
            lblPersonIDValue.Text = "N/A";
            lblNationalNoValue.Text = "N/A";
            lblNameValue.Text = "N/A";
            lblGenderValue.Text = "N/A";
            lblEmailValue.Text = "N/A";
            lblAddressValue.Text = "N/A";
            lblDateOfBirthValue.Text = "N/A";
            lblPhoneValue.Text = "N/A";
            lblCountryValue.Text = "N/A";
            picPersonImage.ImageLocation = null;
            picPersonImage.Image = Properties.Resources.MaleDefault;
            lnkEditPersonInfo.Enabled = false;
        }

        public bool LoadPerson(int personID)
        {
            ClearPerson();

            var response = clsUpdateAndGetByIdPerson.GetPersonByID(personID);
            if (!response.IsSuccess || response.Data == null)
            {
                MessageBox.Show(response.IsSuccess ? "Person not found." : response.OutputMessage);
                return false;
            }

            FillPersonData(response.Data);
            _personID = response.Data.PersonID;
            lnkEditPersonInfo.Enabled = true;
            return true;
        }

        private void FillPersonData(UpdatePersonDTO person)
        {
            lblPersonIDValue.Text = person.PersonID.ToString();
            lblNationalNoValue.Text = person.NationalNo;

            string fullName = person.FirstName + " " + person.SecondName;
            if (!string.IsNullOrWhiteSpace(person.ThirdName))
                fullName += " " + person.ThirdName;
            lblNameValue.Text = fullName + " " + person.LastName;

            lblGenderValue.Text = person.Gendor == 0 ? "Male" : "Female";
            lblEmailValue.Text = string.IsNullOrWhiteSpace(person.Email) ? "N/A" : person.Email;
            lblAddressValue.Text = person.Address;
            lblDateOfBirthValue.Text = person.DateOfBirth.ToString("dd/MM/yyyy");
            lblPhoneValue.Text = person.Phone;

            LoadCountry(person.NationalityCountryID);
            LoadPersonImage(person.ImagePath, person.Gendor);
        }

        private void LoadCountry(int countryID)
        {
            lblCountryValue.Text = "N/A";
            var response = clsGetAllCountries.GetAllCountries();
            if (!response.IsSuccess || response.Data == null)
                return;

            foreach (var country in response.Data)
            {
                if (country.CountryID == countryID)
                {
                    lblCountryValue.Text = country.CountryName;
                    return;
                }
            }
        }

        private void LoadPersonImage(string imagePath, byte gender)
        {
            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
            {
                picPersonImage.ImageLocation = imagePath;
                return;
            }

            picPersonImage.ImageLocation = null;
            picPersonImage.Image = gender == 0 ? Properties.Resources.MaleDefault : Properties.Resources.FemaleDefault;
        }

        private void lnkEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_personID <= 0)
                return;

            using (frmAddEditPerson form = new frmAddEditPerson(_personID))
                form.ShowDialog();

            LoadPerson(_personID);
        }
    }
}
