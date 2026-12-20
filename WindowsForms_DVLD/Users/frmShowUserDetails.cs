using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowUserDetails : Form
    {
        private readonly int _userID;

        public frmShowUserDetails(int userID)
        {
            InitializeComponent();
            _userID = userID;
        }

        private async void frmShowUserDetails_Load(object sender, EventArgs e)
        {
            await ctrlUserDetails1.LoadUserAsync(_userID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
