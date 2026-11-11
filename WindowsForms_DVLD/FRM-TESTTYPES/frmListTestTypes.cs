using DVLD_Business.BusinessTestTypes;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD.FRM_TESTTYPES
{
    public partial class frmListTestTypes : Form
    {
        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void LoadTestTypes()
        {
            var response = clsTestTypes.GetAllTestTypes();

            if (!response.IsSuccess)
            {
                dgvTestTypes.DataSource = null;
                dgvTestTypes.Visible = false;
                lblRecordsCount.Text = "# Records: 0";
                lblNoData.Text = "Unable to load test types.";
                lblNoData.Visible = true;
                MessageBox.Show(response.OutputMessage, "Load Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblNoData.Text = "No data found.";
            dgvTestTypes.DataSource = response.Data;

            int recordsCount = response.Data?.Count ?? 0;

            lblRecordsCount.Text = "# Records: " + recordsCount;
            dgvTestTypes.Visible = recordsCount > 0;
            lblNoData.Visible = recordsCount == 0;
        }

        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            LoadTestTypes();
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvTestTypes.CurrentRow == null)
                return;

            int ID = Convert.ToInt32(dgvTestTypes.CurrentRow.Cells[0].Value);

            using (frmEditTestType frm = new frmEditTestType(ID))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadTestTypes();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
