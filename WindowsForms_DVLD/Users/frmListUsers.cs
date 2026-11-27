using DVLD_Business.BusinessUsers;
using DVLD_Domain.UserDTO;
using System;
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

        private void LoadUsers()
        {
            clsGlobal.ShowList(dgvUsers, lblRecords, clsUsers.Search(ctrlFilter.GetSearch()));
        }

        private void ctrlFilter_Search(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            clsGlobal.OpenDialog(new frmAddEditUser(-1));
            LoadUsers();
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            if (SelectedUser != null)
                clsGlobal.OpenDialog(new frmShowUserDetails(SelectedUser.UserID));
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            if (SelectedUser == null)
                return;

            clsGlobal.OpenDialog(new frmAddEditUser(SelectedUser.UserID));
            LoadUsers();
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            UserListDTO user = SelectedUser;
            if (user == null || !clsGlobal.Confirm("Delete user [" + user.UserName + "]?"))
                return;

            var response = clsUsers.Delete(user.UserID, clsGlobal.CurrentUserID);
            if (!clsGlobal.IsSuccess(response))
                return;

            clsGlobal.ShowMessage("User deleted successfully.");
            LoadUsers();
        }
    }
}
