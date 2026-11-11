using DVLD_Business.BusinessUsers;
using DVLD_Domain.UserDTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsForms_DVLD {
    public partial class frmListManageUsers : Form
    {
        public frmListManageUsers()
        {
            InitializeComponent();
        }

        private void DisplayUsers(List<UserListDTO> users)
        {
            users = users ?? new List<UserListDTO>();
            lblNoData.Text = "No data found.";
            dgvUserManage.DataSource = users;
            dgvUserManage.Visible = users.Count > 0;
            lblNoData.Visible = users.Count == 0;
            lblRecordsCount.Text = "# Records: " + users.Count;
        }

        private void LoadUsers()
        {
            var response = clsGetAllUsers.GetAllUsers();

            if (!response.IsSuccess)
            {
                DisplayUsers(null);
                lblNoData.Text = "Unable to load users.";
                MessageBox.Show(response.OutputMessage, "Load Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DisplayUsers(response.Data);
        }

        private bool TryGetSelectedUserID(out int userID)
        {
            userID = 0;

            if (dgvUserManage.CurrentRow == null)
                return false;

            object value = dgvUserManage.CurrentRow.Cells["UserID"].Value;

            if (value == null)
                return false;

            return int.TryParse(value.ToString(), out userID);
        }

        private void frmListManageUsers_Load(object sender, EventArgs e)
        {
            cmbUsersFilter.SelectedIndex = 0;
        }

        private void txtSearchUsers_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cmbUsersFilter.SelectedIndex == 1 ||
                cmbUsersFilter.SelectedIndex == 2)
            {
                if (!char.IsControl(e.KeyChar) &&
                    !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void cmbUsersFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearchUsers.Clear();

            if (cmbUsersFilter.SelectedIndex == 0)
            {
                txtSearchUsers.Visible = true;
                txtSearchUsers.Enabled = false;
                cmbFilterIsActive.Visible = false;
                btnSearchUser.Enabled = false;
                LoadUsers();
                return;
            }

            btnSearchUser.Enabled = true;

            if (cmbUsersFilter.SelectedIndex == 5)
            {
                txtSearchUsers.Visible = false;

                cmbFilterIsActive.Visible = true;
                cmbFilterIsActive.SelectedIndex = 0;

                return;
            }

            txtSearchUsers.Visible = true;
            txtSearchUsers.Enabled = true;
            cmbFilterIsActive.Visible = false;
        }

        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            string searchValue;

            if (cmbUsersFilter.SelectedIndex == 5)
            {
                searchValue = cmbFilterIsActive.Text;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtSearchUsers.Text))
                {
                    MessageBox.Show("Please enter a search value.");
                    return;
                }

                searchValue = txtSearchUsers.Text.Trim();
            }

            SearchUsersDTO searchData = new SearchUsersDTO { FilterBy = cmbUsersFilter.Text, SearchValue = searchValue };

            var response = clsSearchUsers.SearchUsers(searchData);

            if (!response.IsSuccess)
            {
                DisplayUsers(null);
                lblNoData.Text = "Unable to search users.";
                MessageBox.Show(response.OutputMessage, "Search Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DisplayUsers(response.Data);
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedUserID(out int userID))
                return;

            frmShowUserDetails frm = new frmShowUserDetails(userID);
            frm.ShowDialog();
        }

        private void deleteUserToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!TryGetSelectedUserID(out int userID))
                return;

            DialogResult result = MessageBox.Show("Are you sure you want to delete User ID: "+ userID + "?",
                "Confirm Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            var response =clsDeleteUser.DeleteUser(userID);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.OutputMessage,"Delete Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show("User deleted successfully.","Deleted",MessageBoxButtons.OK,MessageBoxIcon.Information);

            if (cmbUsersFilter.SelectedIndex == 0)
                LoadUsers();
            else
                cmbUsersFilter.SelectedIndex = 0;
        }

        private void changePasswordToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!TryGetSelectedUserID(out int userID))
                return;

            frmChangePassword frm =
                new frmChangePassword(userID);

            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser(-1);  
            frm.ShowDialog();

            LoadUsers();

        }

        private void editUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedUserID(out int userID))
                return;


            frmAddEditUser frm = new frmAddEditUser(userID);

            frm.ShowDialog();
            LoadUsers();
        }
    }
}