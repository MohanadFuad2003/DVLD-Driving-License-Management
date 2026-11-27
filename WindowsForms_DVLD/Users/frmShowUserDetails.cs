using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowUserDetails : Form
    {
        public frmShowUserDetails(int userID)
        {
            InitializeComponent();
            ctrlUserDetails1.LoadUser(userID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
