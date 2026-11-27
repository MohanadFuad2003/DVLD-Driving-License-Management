using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowPersonDetails : Form
    {
        public frmShowPersonDetails(int personID)
        {
            InitializeComponent();
            ctrlPersonDetails1.LoadPerson(personID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
