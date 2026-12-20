using DVLD_Business.BusinessUsers;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlUserDetails : UserControl
    {
        public ctrlUserDetails()
        {
            InitializeComponent();
        }

        public async Task<bool> LoadUserAsync(int userID)
        {
            var response = await clsUsers.GetByIDAsync(userID);
            if (!clsGlobal.IsSuccess(response))
                return false;

            lblUserID.Text = response.Data.UserID.ToString();
            lblUserName.Text = response.Data.UserName;
            lblIsActive.Text = response.Data.IsActive ? "Yes" : "No";
            return await ctrlPersonDetails1.LoadPersonAsync(response.Data.PersonID);
        }
    }
}
