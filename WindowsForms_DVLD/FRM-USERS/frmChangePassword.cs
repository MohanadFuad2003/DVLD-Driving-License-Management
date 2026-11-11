using DVLD_Business.BusinessUsers;
using DVLD_Domain.UserDTO;
using System.ComponentModel;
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

      
        private void frmChangePassword_Load(object sender, System.EventArgs e)
        {
            ctrlUserDetails1.LoadUserDetails(_userID);

        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
            {
                EpChangePassword.SetError(txtCurrentPassword, "Current Password is required.");
                e.Cancel = true;
                return;
            }

            var response = clsUserPassword.GetUserPassword(_userID);

            if (!response.IsSuccess)
            {
                EpChangePassword.SetError(txtCurrentPassword, response.OutputMessage);
                e.Cancel = true;
                return;
            }

            if (txtCurrentPassword.Text != response.Data)
            {
                EpChangePassword.SetError(txtCurrentPassword, "Current Password is incorrect.");
                e.Cancel = true;
                return;
            }

            EpChangePassword.SetError(txtCurrentPassword, string.Empty);
            e.Cancel = false;
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                EpChangePassword.SetError(txtNewPassword, "New Password is required.");
                e.Cancel = true;
                return;
            }

            EpChangePassword.SetError(txtNewPassword, string.Empty);
            e.Cancel = false;
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                EpChangePassword.SetError(txtConfirmPassword, "Confirm Password is required.");
                e.Cancel = true;
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                EpChangePassword.SetError(txtConfirmPassword,"Confirm Password does not match New Password.");
                e.Cancel = true;
                return;
            }

            EpChangePassword.SetError(txtConfirmPassword, string.Empty);
            e.Cancel = false;
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            if (!ValidateChildren())
                return;

            ChangePasswordDTO request = new ChangePasswordDTO
            {
                UserID = _userID,
                NewPassword = txtNewPassword.Text
            };

            var response = clsUserPassword.ChangeUserPassword(request);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage, "Update Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Password changed successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
