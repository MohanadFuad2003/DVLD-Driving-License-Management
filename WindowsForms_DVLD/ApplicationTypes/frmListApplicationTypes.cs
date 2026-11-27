using DVLD_Business.BusinessApplicationTypes;
using DVLD_Domain.ApplicationTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListApplicationTypes : Form
    {
        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void frmListApplicationTypes_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvTypes);
            LoadTypes();
        }

        private void LoadTypes()
        {
            clsGlobal.ShowList(dgvTypes, lblRecords, clsApplicationTypes.GetAll());
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            var type = clsGlobal.GetSelected<ApplicationTypeDTO>(dgvTypes);
            if (type == null)
                return;

            clsGlobal.OpenDialog(new frmEditApplicationType((enApplicationType)type.ApplicationTypeID));
            LoadTypes();
        }
    }
}
