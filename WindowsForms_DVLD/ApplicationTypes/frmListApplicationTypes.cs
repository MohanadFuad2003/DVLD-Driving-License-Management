using DVLD_Business.BusinessApplicationTypes;
using DVLD_Domain.ApplicationTypesDTO;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmListApplicationTypes : Form
    {
        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private async void frmListApplicationTypes_Load(object sender, EventArgs e)
        {
            clsGlobal.SelectRowOnRightClick(dgvTypes);
            await LoadTypesAsync();
        }

        private async Task LoadTypesAsync()
        {
            await clsGlobal.ShowListAsync(dgvTypes, lblRecords, clsApplicationTypes.GetAllAsync());
        }

        private async void tsmEdit_Click(object sender, EventArgs e)
        {
            var type = clsGlobal.GetSelected<ApplicationTypeDTO>(dgvTypes);
            if (type == null)
                return;

            clsGlobal.OpenDialog(new frmEditApplicationType((enApplicationType)type.ApplicationTypeID));
            await LoadTypesAsync();
        }
    }
}
