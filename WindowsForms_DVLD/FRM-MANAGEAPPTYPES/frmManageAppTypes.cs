
using DVLD_Business.BusinessApplcationTypes;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD.FRM_MANAGEAPPTYPES
{
    public partial class frmManageAppTypes : Form
    {
        public frmManageAppTypes()
        {
            InitializeComponent();
        }

        private void LoadTypes()
        {
            var response = clsManageTypes.GetAllManageTypes();

            if (!response.IsSuccess)
            {
                dgvManageTypes.DataSource = null;
                dgvManageTypes.Visible = false;
                lblRecordsCount.Text = "# Records: 0";
                lblNoData.Text = "Unable to load application types.";
                lblNoData.Visible = true;
                MessageBox.Show(response.OutputMessage, "Load Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblNoData.Text = "No data found.";
            dgvManageTypes.DataSource = response.Data;

            int recordsCount = response.Data?.Count ?? 0;

            lblRecordsCount.Text = "# Records: " + recordsCount;

            dgvManageTypes.Visible = recordsCount > 0;
            lblNoData.Visible = recordsCount == 0;
        }

        private void frmManageAppTypes_Load(object sender, EventArgs e)
        {
            LoadTypes();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvManageTypes.CurrentRow == null)
                return;

            int ID = Convert.ToInt32(dgvManageTypes.CurrentRow.Cells[0].Value);

            using (frmEditApplicationType frm = new frmEditApplicationType(ID))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadTypes();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
