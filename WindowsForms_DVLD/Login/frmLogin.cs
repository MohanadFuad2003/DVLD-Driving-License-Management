using DVLD_Business.BusinessUsers;
using DVLD_Domain.LoginDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var login = new LoginDTO(txtUserName.Text.Trim(), txtPassword.Text);

            Enabled = false;
            var response = await clsUsers.LoginAsync(login);
            Enabled = true;

            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.CurrentUserID = response.Data;
            clsGlobal.CurrentUserName = login.UserName;
            txtPassword.Clear();

            Hide();
            clsGlobal.OpenDialog(new frmMain());

            // Signed out: back to the login screen.
            clsGlobal.CurrentUserID = 0;
            clsGlobal.CurrentUserName = null;
            Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
