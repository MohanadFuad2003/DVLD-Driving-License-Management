using DVLD_Business.BusinessUsers;
using DVLD_Domain.UserDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmAddEditUser : Form
    {
        // -1 until a new user is saved.
        private int _userID;

        public frmAddEditUser(int userID)
        {
            InitializeComponent();
            _userID = userID;
        }

        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            if (_userID == -1)
                return;

            var response = clsUsers.GetByID(_userID);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            ctrlPersonFilter.LoadPerson(response.Data.PersonID);
            txtUserName.Text = response.Data.UserName;
            chkIsActive.Checked = response.Data.IsActive;
            ShowEditMode();
        }

        // The password is changed from its own screen.
        private void ShowEditMode()
        {
            Text = "Update User";
            lblUserID.Text = _userID.ToString();
            ctrlPersonFilter.DisableFilter();
            lblPassword.Visible = txtPassword.Visible = false;
            lblConfirmPassword.Visible = txtConfirmPassword.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ctrlPersonFilter.PersonID == 0)
            {
                clsGlobal.ShowMessage("Please select a person first.");
                return;
            }

            if (_userID == -1)
                AddUser();
            else
                UpdateUser();
        }

        private void AddUser()
        {
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                clsGlobal.ShowMessage("The password confirmation does not match.");
                return;
            }

            var response = clsUsers.Add(new UserDTO
            {
                PersonID = ctrlPersonFilter.PersonID,
                UserName = txtUserName.Text.Trim(),
                Password = txtPassword.Text,
                IsActive = chkIsActive.Checked
            });

            if (!clsGlobal.IsSuccess(response))
                return;

            _userID = response.Data;
            ShowEditMode();
            clsGlobal.ShowMessage("User saved successfully.");
        }

        private void UpdateUser()
        {
            var response = clsUsers.Update(new UpdateUserDTO
            {
                UserID = _userID,
                PersonID = ctrlPersonFilter.PersonID,
                UserName = txtUserName.Text.Trim(),
                IsActive = chkIsActive.Checked,
                ActionByUserID = clsGlobal.CurrentUserID
            });

            if (clsGlobal.IsSuccess(response))
                clsGlobal.ShowMessage("User saved successfully.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
