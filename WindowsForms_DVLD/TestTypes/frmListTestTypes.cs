using DVLD_Business.BusinessTestTypes;
using DVLD_Domain.TestTypesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListTestTypes : Form
    {
        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvTypes);
            LoadTypes();
        }

        private void LoadTypes()
        {
            clsGlobal.ShowList(dgvTypes, lblRecords, clsTestTypes.GetAll());
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            var type = clsGlobal.GetSelected<TestTypeDTO>(dgvTypes);
            if (type == null)
                return;

            clsGlobal.OpenDialog(new frmEditTestType(type.TestTypeID));
            LoadTypes();
        }
    }
}
