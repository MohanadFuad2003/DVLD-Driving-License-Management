using DVLD_Business.BusinessTestTypes;
using DVLD_Domain.TestTypesDTO;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListTestTypes : Form
    {
        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private async void frmListTestTypes_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvTypes);
            await LoadTypesAsync();
        }

        private async Task LoadTypesAsync()
        {
            await clsGlobal.ShowListAsync(dgvTypes, lblRecords, clsTestTypes.GetAllAsync());
        }

        private async void tsmEdit_Click(object sender, EventArgs e)
        {
            var type = clsGlobal.GetSelected<TestTypeDTO>(dgvTypes);
            if (type == null)
                return;

            clsGlobal.OpenDialog(new frmEditTestType(type.TestTypeID));
            await LoadTypesAsync();
        }
    }
}
