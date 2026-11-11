using DVLD_Business.BusinessUsers;
using DVLD_Domain.UserDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmAddEditUser : Form
    {
        private  int _userID;

        public frmAddEditUser(int userID)
        {
            InitializeComponent();
            _userID = userID;
        }


        private void _LoadUser()
        {
            var response = clsGetUserByID.GetUserByID(_userID);
            if (!response.IsSuccess || response.Data == null)
            {
                MessageBox.Show(response.IsSuccess ? "User not found." : response.OutputMessage);
                Close();
                return;
            }

            lblFormTitle.Text = "Update User";
            lblUserIDValue.Text = response.Data.UserID.ToString();
            txtUserName.Text = response.Data.UserName;
            chkIsActive.Checked = response.Data.IsActive;
            ctrlPersonDetailsWithFilter1.HideFilters();

            if (!ctrlPersonDetailsWithFilter1.LoadPerson(response.Data.PersonID))
                Close();

        }
        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            if (_userID == -1)
                return;




            _LoadUser();
        }

        // Check the selected person when opening the Login Info tab.
        private void tabControlAddEditUsers_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage != tabLoginInfo)
                return;

            int personID = ctrlPersonDetailsWithFilter1.SelectedPersonID;
            if (personID <= 0)
            {
                MessageBox.Show("Please find a person first.");
                e.Cancel = true;
                return;
            }

            var response = clsUserPersonLink.IsPersonUsedByAnotherUser(personID, _userID);
            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage);
                e.Cancel = true;
                return;
            }

            if (response.Data)
            {
                MessageBox.Show("This person already has a user account.");
                e.Cancel = true;
            }
        }

private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text.Trim()))
            {
                errorProviderUser.SetError(txtUserName, "User Name is required.");
                e.Cancel = true;
                return;
            }

            errorProviderUser.SetError(txtUserName, "");
            e.Cancel = false;
        }

        private void txtPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text.Trim()))
            {
                errorProviderUser.SetError(txtPassword, "Password is required.");
                e.Cancel = true;
                return;
            }

            errorProviderUser.SetError(txtPassword, "");
            e.Cancel = false;
        }

        private void txtConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text.Trim()))
            {
                errorProviderUser.SetError(txtConfirmPassword, "Confirm Password is required.");
                e.Cancel = true;
                return;
            }

            if (txtConfirmPassword.Text != txtPassword.Text)
            {
                errorProviderUser.SetError(txtConfirmPassword, "Passwords do not match.");
                e.Cancel = true;
                return;
            }

            errorProviderUser.SetError(txtConfirmPassword, "");
            e.Cancel = false;
        }



        private void _UpdateUser()
        {
            UpdateUserDTO UserUpdate = new UpdateUserDTO(_userID,ctrlPersonDetailsWithFilter1.SelectedPersonID,
               txtUserName.Text.Trim(),txtPassword.Text,chkIsActive.Checked );



            var response = clsUpdateUsersBussines.UpdateUser(UserUpdate);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage,"Update Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            _LoadUser();

            MessageBox.Show("User updated successfully.","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void _AddNewUser() {
            UserDTO User = new UserDTO(ctrlPersonDetailsWithFilter1.SelectedPersonID,
                txtUserName.Text.Trim(),txtPassword.Text, chkIsActive.Checked);



            var resposne  = clsAddNewUser.AddNewUser(User);

            if(!resposne.IsSuccess)
            {
                MessageBox.Show(resposne.OutputMessage);
                return;

            }


            _userID = resposne.Data;
            MessageBox.Show("User added successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            _LoadUser();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!ValidateChildren())
            {
                return;
            }

            if(_userID == -1)
            {

                _AddNewUser();

                return;
            }

           
            _UpdateUser();

        }
    }
}
