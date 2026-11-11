using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD {
    public partial class frmShowPersonDetails : Form
    {
        private int _personID;  
        public frmShowPersonDetails(int personID)
        {
            InitializeComponent();
            _personID = personID;
        }

        private void frmShowPersonDetails_Load(object sender, EventArgs e)
        {
            ctrlPersonDetails1.LoadPerson(_personID);

        }

      
    }
}
