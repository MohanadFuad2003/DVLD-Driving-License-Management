using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowApplication : Form
    {
        private readonly int _applicationID;

        public frmShowApplication(int applicationID)
        {
            InitializeComponent();
            _applicationID = applicationID;
        }

        private async void frmShowApplication_Load(object sender, EventArgs e)
        {
            await ctrlApplicationInfo1.LoadApplicationAsync(_applicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
