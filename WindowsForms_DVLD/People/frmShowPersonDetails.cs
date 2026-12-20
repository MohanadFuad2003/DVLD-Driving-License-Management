using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowPersonDetails : Form
    {
        private readonly int _personID;

        public frmShowPersonDetails(int personID)
        {
            InitializeComponent();
            _personID = personID;
        }

        private async void frmShowPersonDetails_Load(object sender, EventArgs e)
        {
            await ctrlPersonDetails1.LoadPersonAsync(_personID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
