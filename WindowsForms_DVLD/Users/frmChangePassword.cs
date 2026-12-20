using DVLD_Business.BusinessUsers;
using DVLD_Domain.UserDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmChangePassword : Form
    {
        private readonly int _userID;

        public frmChangePassword(int userID)
        {
            InitializeComponent();
            _userID = userID;
        }

        private async void frmChangePassword_Load(object sender, EventArgs e)
        {
            if (!await ctrlUserDetails1.LoadUserAsync(_userID))
                Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                clsGlobal.ShowMessage("The password confirmation does not match.");
                return;
            }

            Enabled = false;
            var response = await clsUsers.ChangePasswordAsync(new ChangePasswordDTO
            {
                UserID = _userID,
                CurrentPassword = txtCurrentPassword.Text,
                NewPassword = txtNewPassword.Text
            });
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("Password changed successfully.");
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
