using DVLD_Business.BusinessLogin;
using DVLD_Domain.LoginDTO;
using System.Windows.Forms;
using WindowsForms_DVLD.Global;

namespace WindowsForms_DVLD
{
    public partial class frmLogin : Form
    {
        public frmLogin() {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender,System.EventArgs e)
        {
            if (!ValidateChildren())
                return;

            LoginDTO login = new LoginDTO(txtUserName.Text.Trim(),txtPassword.Text);

            var response = clsLogin.ValidateLogin(login);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage);
                return;
            }

            clsGlobal.CurrentUserID = response.Data;
            clsGlobal.CurrentUserName = login.UserName;

            MainFormScreen mainForm = new MainFormScreen();

            Hide();
            mainForm.ShowDialog();

            clsGlobal.CurrentUserID = 0;
            clsGlobal.CurrentUserName = string.Empty;

            txtUserName.Clear();
            txtPassword.Clear();
            Show();
        }

        private void txtUserName_Validating(object sender,System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                errorProviderLogin.SetError(txtUserName,"User name is required");
                e.Cancel = true;
                return;
            }

            errorProviderLogin.SetError(txtUserName,string.Empty);
            e.Cancel = false;
        }

        private void txtPassword_Validating(object sender,System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProviderLogin.SetError(txtPassword,"Password is required");
                e.Cancel = true;
                return;
            }

            errorProviderLogin.SetError(txtPassword,string.Empty);
            e.Cancel = false;
        }
    }
}