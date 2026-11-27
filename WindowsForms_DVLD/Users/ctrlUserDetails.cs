using DVLD_Business.BusinessUsers;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlUserDetails : UserControl
    {
        public ctrlUserDetails()
        {
            InitializeComponent();
        }

        public bool LoadUser(int userID)
        {
            var response = clsUsers.GetByID(userID);
            if (!clsGlobal.IsSuccess(response))
                return false;

            lblUserID.Text = response.Data.UserID.ToString();
            lblUserName.Text = response.Data.UserName;
            lblIsActive.Text = response.Data.IsActive ? "Yes" : "No";
            return ctrlPersonDetails1.LoadPerson(response.Data.PersonID);
        }
    }
}
