using DVLD_Business.BusinessUsers;
using DVLD_Domain.UserDTO;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListUsers : Form
    {
        public frmListUsers()
        {
            InitializeComponent();
        }

        private UserListDTO SelectedUser
        {
            get { return clsGlobal.GetSelected<UserListDTO>(dgvUsers); }
        }

        private void frmListUsers_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvUsers);
            ctrlFilter.SetChoices("Is Active", "Yes", "No");
            ctrlFilter.SetFilters("User ID", "Person ID", "Full Name", "User Name", "Is Active");
        }

        private async Task LoadUsersAsync()
        {
            await clsGlobal.ShowListAsync(dgvUsers, lblRecords, clsUsers.SearchAsync(ctrlFilter.GetSearch()));
        }

        private async void ctrlFilter_Search(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmAddEditUser(-1));
            await LoadUsersAsync();
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            if (SelectedUser != null)
                clsGlobal.OpenDialog(new frmShowUserDetails(SelectedUser.UserID));
        }

        private async void tsmEdit_Click(object sender, EventArgs e)
        {
            if (SelectedUser == null)
                return;

            clsGlobal.OpenDialog(new frmAddEditUser(SelectedUser.UserID));
            await LoadUsersAsync();
        }

        private async void tsmDelete_Click(object sender, EventArgs e)
        {
            UserListDTO user = SelectedUser;
            if (user == null || !clsGlobal.Confirm("Delete user [" + user.UserName + "]?"))
                return;

            var response = await clsUsers.DeleteAsync(user.UserID, clsGlobal.CurrentUserID);
            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("User deleted successfully.");
            await LoadUsersAsync();
        }
    }
}
