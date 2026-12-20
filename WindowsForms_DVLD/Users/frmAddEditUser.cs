using DVLD_Business.BusinessUsers;
using DVLD_Domain.UserDTO;
using System;
using System.Threading.Tasks;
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

        private async void frmAddEditUser_Load(object sender, EventArgs e)
        {
            if (_userID == -1)
                return;

            btnSave.Enabled = false;
            var response = await clsUsers.GetByIDAsync(_userID);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            await ctrlPersonFilter.LoadPersonAsync(response.Data.PersonID);
            txtUserName.Text = response.Data.UserName;
            chkIsActive.Checked = response.Data.IsActive;
            ShowEditMode();
            btnSave.Enabled = true;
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

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (ctrlPersonFilter.PersonID == 0)
            {
                clsGlobal.ShowMessage("Please select a person first.");
                return;
            }

            if (_userID == -1)
                await AddUserAsync();
            else
                await UpdateUserAsync();
        }

        private async Task AddUserAsync()
        {
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                clsGlobal.ShowMessage("The password confirmation does not match.");
                return;
            }

            Enabled = false;
            var response = await clsUsers.AddAsync(new UserDTO
            {
                PersonID = ctrlPersonFilter.PersonID,
                UserName = txtUserName.Text.Trim(),
                Password = txtPassword.Text,
                IsActive = chkIsActive.Checked
            });
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            _userID = response.Data;
            ShowEditMode();
            clsGlobal.ShowMessage("User saved successfully.");
        }

        private async Task UpdateUserAsync()
        {
            Enabled = false;
            var response = await clsUsers.UpdateAsync(new UpdateUserDTO
            {
                UserID = _userID,
                PersonID = ctrlPersonFilter.PersonID,
                UserName = txtUserName.Text.Trim(),
                IsActive = chkIsActive.Checked,
                ActionByUserID = clsGlobal.CurrentUserID
            });
            Enabled = true;

            if (clsGlobal.IsSuccess(response))
                clsGlobal.ShowMessage("User saved successfully.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
