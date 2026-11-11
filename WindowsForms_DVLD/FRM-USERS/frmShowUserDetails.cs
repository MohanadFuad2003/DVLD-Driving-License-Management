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

        private void frmShowUserDetails_Load(object sender, EventArgs e)
        {
            ctrlUserDetails1.LoadUserDetails(_userID);
        }
    }
}
