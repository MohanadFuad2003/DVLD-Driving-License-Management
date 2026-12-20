using DVLD_Business.BusinessCountries;
using DVLD_Business.BusinessPeople;
using DVLD_Domain.PeopleDTO;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmAddEditPerson : Form
    {
        // Sends the ID of the new person back to the screen that opened this one.
        public event Action<int> PersonAdded;

        // -1 until a new person is saved.
        private int _personID;

        // The file name of the saved image in the people images folder.
        private string _savedImageName;

        public frmAddEditPerson(int personID)
        {
            InitializeComponent();
            _personID = personID;
        }

        private async void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

            dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;

            var countries = await clsCountries.GetAllAsync();
            if (!clsGlobal.IsSuccess(countries))
                return;

            cmbCountry.DisplayMember = "CountryName";
            cmbCountry.ValueMember = "CountryID";
            cmbCountry.DataSource = countries.Data;
            cmbCountry.Text = "Jordan";

            if (_personID != -1)
                await LoadPersonAsync();

            btnSave.Enabled = true;
        }

        private async Task LoadPersonAsync()
        {
            var response = await clsPeople.GetByIDAsync(_personID);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            PersonDetailsDTO person = response.Data;
            Text = "Update Person";
            lblPersonID.Text = person.PersonID.ToString();
            txtNationalNo.Text = person.NationalNo;
            txtFirstName.Text = person.FirstName;
            txtSecondName.Text = person.SecondName;
            txtThirdName.Text = person.ThirdName;
            txtLastName.Text = person.LastName;

            if (person.DateOfBirth > dtpDateOfBirth.MaxDate)
                dtpDateOfBirth.MaxDate = person.DateOfBirth;
            dtpDateOfBirth.Value = person.DateOfBirth;

            rbMale.Checked = person.Gendor == 0;
            rbFemale.Checked = person.Gendor == 1;
            txtPhone.Text = person.Phone;
            txtEmail.Text = person.Email;
            cmbCountry.SelectedValue = person.NationalityCountryID;
            txtAddress.Text = person.Address;

            _savedImageName = person.ImagePath;
            clsGlobal.ShowPersonImage(picPerson, person.ImagePath, person.Gendor);
        }

        // ---------------- Image ----------------

        private byte Gender
        {
            get { return rbMale.Checked ? (byte)0 : (byte)1; }
        }

        private void rbGender_CheckedChanged(object sender, EventArgs e)
        {
            if (picPerson.ImageLocation == null)
                clsGlobal.ShowPersonImage(picPerson, null, Gender);
        }

        private void lnkSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                    picPerson.ImageLocation = dialog.FileName;
            }
        }

        private void lnkRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsGlobal.ShowPersonImage(picPerson, null, Gender);
        }

        // A new image is copied to the images folder with a unique name. Returns the file name.
        private string CopyImage(string sourcePath)
        {
            Directory.CreateDirectory(clsGlobal.PeopleImagesFolder);
            string imageName = Guid.NewGuid() + Path.GetExtension(sourcePath);
            File.Copy(sourcePath, clsGlobal.GetImagePath(imageName));
            return imageName;
        }

        // ---------------- Save ----------------

        private void FillPerson(PersonDTO person, string imageName)
        {
            person.NationalNo = txtNationalNo.Text.Trim();
            person.FirstName = txtFirstName.Text.Trim();
            person.SecondName = txtSecondName.Text.Trim();
            person.ThirdName = clsGlobal.NullIfEmpty(txtThirdName.Text);
            person.LastName = txtLastName.Text.Trim();
            person.DateOfBirth = dtpDateOfBirth.Value.Date;
            person.Gendor = Gender;
            person.Address = txtAddress.Text.Trim();
            person.Phone = txtPhone.Text.Trim();
            person.Email = clsGlobal.NullIfEmpty(txtEmail.Text);
            person.NationalityCountryID = (int)cmbCountry.SelectedValue;
            person.ImagePath = imageName;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // The picture shows the saved image, a newly chosen image, or the default image (no location).
            string imageLocation = picPerson.ImageLocation;
            bool isNewImage = imageLocation != null && imageLocation != clsGlobal.GetImagePath(_savedImageName);
            string imageName = imageLocation == null ? null : _savedImageName;

            if (isNewImage)
            {
                try
                {
                    imageName = CopyImage(imageLocation);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to copy the image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            bool saved;
            bool isNewPerson = _personID == -1;

            if (isNewPerson)
            {
                var person = new PersonDTO();
                FillPerson(person, imageName);

                Enabled = false;
                var response = await clsPeople.AddAsync(person);
                Enabled = true;

                saved = clsGlobal.IsSuccess(response);
                if (saved)
                    _personID = response.Data;
            }
            else
            {
                var person = new UpdatePersonDTO { PersonID = _personID };
                FillPerson(person, imageName);

                Enabled = false;
                var response = await clsPeople.UpdateAsync(person);
                Enabled = true;

                saved = clsGlobal.IsSuccess(response);
            }

            if (!saved)
            {
                if (isNewImage)
                    clsGlobal.DeleteImage(imageName);
                return;
            }

            // The old image is not used any more.
            if (imageName != _savedImageName)
                clsGlobal.DeleteImage(_savedImageName);

            _savedImageName = imageName;
            clsGlobal.ShowPersonImage(picPerson, imageName, Gender);

            lblPersonID.Text = _personID.ToString();
            Text = "Update Person";
            clsGlobal.ShowMessage("Person saved successfully.");

            if (isNewPerson)
                PersonAdded?.Invoke(_personID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
