using DVLD_Business.BusinessCountries;
using DVLD_Business.BusinessPersons;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;
using System;
using System.ComponentModel;
using System.IO;
using System.Net.Mail;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmAddEditPerson : Form
    {

        public event Action<int> PersonAdded;
        private int _personId;
        private string _oldImagePath;

        private const string PeopleImagesFolder = @"C:\DVLD_PeopleImages";


        public frmAddEditPerson(int personId)
        {
            InitializeComponent();
            _personId = personId;
        }


        // =========================
        // Form Load
        // =========================

        private void FrmAddNewPerson_Load(object sender, EventArgs e)
        {
            SetDateOfBirthMaxAge18();

            if (!LoadCountries())
                return;

            if (_personId == -1)
            {
                SetDefaultPersonImage();

                this.Text = "Add New Person";
                cmbCountry.SelectedValue = 90;
                return;
            }

            LoadPersonData();
        }


        private void SetDateOfBirthMaxAge18()
        {
            dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
        }


        private bool LoadCountries()
        {
            var response = clsGetAllCountries.GetAllCountries();

            if (!response.IsSuccess)
            {
                cmbCountry.Enabled = false;
                MessageBox.Show(response.OutputMessage);
                return false;
            }

            if (response.Data == null || response.Data.Count == 0)
            {
                cmbCountry.DataSource = null;
                cmbCountry.Enabled = false;
                lblCountry.Text = "Country (No countries available)";
                return false;
            }

            lblCountry.Text = "Country";
            cmbCountry.Enabled = true;
            cmbCountry.DisplayMember = "CountryName";
            cmbCountry.ValueMember = "CountryID";
            cmbCountry.DataSource = response.Data;
            return true;
        }


        private void LoadPersonData()
        {
            this.Text = "Update Person";    
            GenericResponse<UpdatePersonDTO> response = clsUpdateAndGetByIdPerson.GetPersonByID(_personId);

            if (!response.IsSuccess) {
                MessageBox.Show(response.OutputMessage);
                return;
            }

            UpdatePersonDTO person = response.Data;
            _oldImagePath = person.ImagePath;
            FillPersonControls(person);
            LoadPersonImage(person.ImagePath, person.Gendor);
        }


        private void FillPersonControls(UpdatePersonDTO person)
        {
            lblPersonIDValue.Text = person.PersonID.ToString();
            lblFormTitle.Text = "Update Person";
            txtNationalNo.Text = person.NationalNo;
            txtFirstName.Text = person.FirstName;
            txtSecondName.Text = person.SecondName;
            txtThirdName.Text = person.ThirdName;
            txtLastName.Text = person.LastName;
            dtpDateOfBirth.Value = person.DateOfBirth;
            txtAddress.Text = person.Address;
            txtPhone.Text = person.Phone;
            txtEmail.Text = person.Email;
            cmbCountry.SelectedValue = person.NationalityCountryID;
            rbMale.Checked = person.Gendor == 0;
            rbFemale.Checked = person.Gendor == 1;
        }


        // =========================
        // Image
        // =========================

        private void LoadPersonImage(string imagePath, byte gender)
        {
            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath)) {
                picPersonImage.ImageLocation = imagePath;
                return;
            }

            picPersonImage.ImageLocation = null;
            picPersonImage.Image = gender == 0? Properties.Resources.MaleDefault: Properties.Resources.FemaleDefault;
        }


        private void SetDefaultPersonImage()
        {
            picPersonImage.Image =rbMale.Checked? Properties.Resources.MaleDefault: Properties.Resources.FemaleDefault;
        }


        private string CopyImageToPeopleFolder(string sourcePath)
        {
            try
            {
                Directory.CreateDirectory(PeopleImagesFolder);

                string extension = Path.GetExtension(sourcePath);
                string imageName = Guid.NewGuid().ToString() + extension;
                string destinationPath = Path.Combine(PeopleImagesFolder, imageName);

                File.Copy(sourcePath, destinationPath);

                return destinationPath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Unable to copy the selected image. Please check the file and try again.",
                    "Image Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return string.Empty;
            }
        }


        private void DeleteImageIfExists(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return;

            try
            {
                if (File.Exists(imagePath))
                    File.Delete(imagePath);
            }
            catch (IOException)
            {
                MessageBox.Show("The image file could not be removed.",
                    "Image Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("The image could not be removed because access was denied.",
                    "Image Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private string GetImagePathForAdd()
        {
            if (string.IsNullOrWhiteSpace(picPersonImage.ImageLocation))
                return null;

            return CopyImageToPeopleFolder(picPersonImage.ImageLocation);
        }


        private string GetImagePathForUpdate()
        {
            // Remove Image
            if (string.IsNullOrWhiteSpace(picPersonImage.ImageLocation))
                return null;

            // Image did not change
            if (picPersonImage.ImageLocation == _oldImagePath)
                return _oldImagePath;

            // New Image
            return CopyImageToPeopleFolder(picPersonImage.ImageLocation);
        }


        private void btnSetImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                picPersonImage.ImageLocation =openFile.FileName;
            }
        }


        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            picPersonImage.ImageLocation = null;
            SetDefaultPersonImage();
        }


        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMale.Checked &&string.IsNullOrWhiteSpace(picPersonImage.ImageLocation)){SetDefaultPersonImage(); }
        }


        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFemale.Checked &&string.IsNullOrWhiteSpace(picPersonImage.ImageLocation)){SetDefaultPersonImage(); }
        }


        // =========================
        // Validation
        // =========================

        private void ValidateRequiredTextBox(TextBox textBox,string errorMessage,CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                errorProviderPerson.SetError(textBox,errorMessage);
                e.Cancel = true;
                return;
            }

            errorProviderPerson.SetError(textBox,string.Empty);
            e.Cancel = false;
        }


        private GenericResponse<bool> CheckNationalNoExists(string nationalNo)
        {
            if (_personId == -1)
            {
                NationalNoDTO national =new NationalNoDTO{NationalNo = nationalNo };
                return clsAddNewPerson.IsNationalNoExists(national);
            }

            NationalNoForUpdateDTO nationalForUpdate = new NationalNoForUpdateDTO { PersonID = _personId, NationalNo = nationalNo };

            return clsUpdateAndGetByIdPerson.IsNationalNoExistsForUpdate(nationalForUpdate);
        }


        private void txtNationalNo_Validating(object sender,CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                errorProviderPerson.SetError(txtNationalNo,"National No is required.");
                e.Cancel = true;
                return;
            }

            string nationalNo = txtNationalNo.Text.Trim();

            GenericResponse<bool> response =CheckNationalNoExists(nationalNo);

            if (!response.IsSuccess)
            {
                errorProviderPerson.SetError(txtNationalNo,response.OutputMessage);
                e.Cancel = true;
                return;
            }

            if (response.Data)
            {
                errorProviderPerson.SetError(txtNationalNo,"National No already exists.");
                e.Cancel = true;
                return;
            }

            errorProviderPerson.SetError(txtNationalNo,string.Empty);

            e.Cancel = false;
        }


        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            ValidateRequiredTextBox(txtFirstName,"First Name is required.",e);
        }


        private void txtSecondName_Validating(object sender,CancelEventArgs e)
        {
            ValidateRequiredTextBox(txtSecondName,"Second Name is required.",e);
        }


        private void txtLastName_Validating(object sender,CancelEventArgs e)
        {
            ValidateRequiredTextBox(txtLastName,"Last Name is required.",e);
        }


        private void txtAddress_Validating(object sender,CancelEventArgs e)
        {
            ValidateRequiredTextBox(txtAddress,"Address is required.",e);
        }


        private void txtPhone_Validating(object sender,CancelEventArgs e)
        {
            ValidateRequiredTextBox(txtPhone,"Phone is required.",e);
        }


        private void txtEmail_Validating(object sender,CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errorProviderPerson.SetError(txtEmail,string.Empty);
                e.Cancel = false;
                return;
            }

            try
            {
                new MailAddress(txtEmail.Text.Trim());
                errorProviderPerson.SetError(txtEmail,string.Empty);
                e.Cancel = false;
            }
            catch (FormatException)
            {
                errorProviderPerson.SetError(txtEmail,"Invalid email format.");
                e.Cancel = true;
            }
        }


        // =========================
        // DTO
        // =========================

        private void FillCommonPersonData(PersonDTO person,string imagePath)
        {
            person.NationalNo =txtNationalNo.Text.Trim();
            person.FirstName =txtFirstName.Text.Trim();
            person.SecondName =txtSecondName.Text.Trim();
            person.ThirdName =txtThirdName.Text.Trim();
            person.LastName = txtLastName.Text.Trim();
            person.DateOfBirth =dtpDateOfBirth.Value.Date;
            person.Gendor =rbMale.Checked ? (byte)0 : (byte)1;
            person.Address = txtAddress.Text.Trim();
            person.Phone = txtPhone.Text.Trim();
            person.Email = txtEmail.Text.Trim();
            person.NationalityCountryID = Convert.ToInt32(cmbCountry.SelectedValue);
            person.ImagePath = imagePath;
        }


        private AddNewPersonDTO CreateAddPersonDTO(string imagePath)
        {
            AddNewPersonDTO person =new AddNewPersonDTO();
            FillCommonPersonData(person,imagePath);
            return person;
        }


        private UpdatePersonDTO CreateUpdatePersonDTO(string imagePath)
        {
            UpdatePersonDTO person =new UpdatePersonDTO();
            person.PersonID = _personId;
            FillCommonPersonData(person,imagePath);
            return person;
        }


        // =========================
        // Save
        // =========================

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;

            if (cmbCountry.SelectedValue == null)
            {
                MessageBox.Show("Please select a country.");
                return;
            }

            if (_personId == -1)
            {
                AddPerson();
                return;
            }

            UpdatePerson();
        }


        private void AddPerson()
        {
            string imagePath = GetImagePathForAdd();
            if (!string.IsNullOrWhiteSpace(picPersonImage.ImageLocation) &&
                string.IsNullOrWhiteSpace(imagePath))
                return;

            AddNewPersonDTO person =CreateAddPersonDTO(imagePath);

            GenericResponse<int> response =clsAddNewPerson.AddNewPerson(person);

            if (!response.IsSuccess)
            {
                DeleteImageIfExists(imagePath);

                MessageBox.Show(response.OutputMessage);

                return;
            }

            _personId = response.Data;
            _oldImagePath = imagePath;

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                picPersonImage.ImageLocation =imagePath;
            }

            lblPersonIDValue.Text =_personId.ToString();

            PersonAdded?.Invoke(_personId);

            lblFormTitle.Text ="Update Person";

            MessageBox.Show("Person added successfully with ID: "+ _personId);
        }


        private void UpdatePerson()
        {
            string imagePath = GetImagePathForUpdate();
            if (!string.IsNullOrWhiteSpace(picPersonImage.ImageLocation) &&
                string.IsNullOrWhiteSpace(imagePath))
                return;

            UpdatePersonDTO person =CreateUpdatePersonDTO(imagePath);

            GenericResponse<int> response =clsUpdateAndGetByIdPerson.UpdatePerson(person);

            if (!response.IsSuccess)
            {
                if (imagePath != _oldImagePath)
                {
                    DeleteImageIfExists(imagePath);
                }

                MessageBox.Show(response.OutputMessage);

                return;
            }

            HandleImageAfterSuccessfulUpdate(imagePath);

            MessageBox.Show("Person updated successfully.");
        }


        private void HandleImageAfterSuccessfulUpdate(
            string imagePath)
        {
            if (imagePath == _oldImagePath)
                return;

            DeleteImageIfExists(_oldImagePath);

            _oldImagePath = imagePath;
            picPersonImage.ImageLocation = imagePath;

            if (string.IsNullOrWhiteSpace(imagePath))
            {
                SetDefaultPersonImage();
            }
        }


        // =========================
        // Close
        // =========================

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}