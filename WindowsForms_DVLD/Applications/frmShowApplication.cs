using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowApplication : Form
    {
        public frmShowApplication(int applicationID)
        {
            InitializeComponent();
            ctrlApplicationInfo1.LoadApplication(applicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
