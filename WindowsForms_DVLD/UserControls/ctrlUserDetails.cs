using DVLD_Business.BusinessUsers;
using System.Windows.Forms;

namespace WindowsForms_DVLD.UserControls
{
    public partial class ctrlUserDetails : UserControl
    {
        public ctrlUserDetails()
        {
            InitializeComponent();
        }

        public void LoadUserDetails(int userID)
        {
            var response = clsGetUserByID.GetUserByID(userID);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage);
                return;
            }

            ctrlPersonDetails1.LoadPerson(response.Data.PersonID);
            lblUserIDValue.Text = response.Data.UserID.ToString();
            lblUserNameValue.Text = response.Data.UserName;
            lblIsActiveValue.Text = response.Data.IsActive ? "Yes" : "No";
        }
    }
}
