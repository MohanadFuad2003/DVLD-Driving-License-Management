namespace WindowsForms_DVLD.FRM_LocalDrivingLicenseApplicationMenuScreen
{
    partial class frmIndexScreenLocalDrivingLicense
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle alternatingRowsStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle numberStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle statusStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvLocalDrivingLicenseApplications = new System.Windows.Forms.DataGridView();
            this.colLocalDrivingLicenseApplicationID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClassName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNationalNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApplicationDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPassedTestCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseApplications)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLocalDrivingLicenseApplications
            // 
            this.dgvLocalDrivingLicenseApplications.AllowUserToAddRows = false;
            this.dgvLocalDrivingLicenseApplications.AllowUserToDeleteRows = false;
            this.dgvLocalDrivingLicenseApplications.AllowUserToResizeRows = false;
            alternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(249, 252, 253);
            this.dgvLocalDrivingLicenseApplications.AlternatingRowsDefaultCellStyle = alternatingRowsStyle;
            this.dgvLocalDrivingLicenseApplications.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLocalDrivingLicenseApplications.AutoGenerateColumns = false;
            this.dgvLocalDrivingLicenseApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLocalDrivingLicenseApplications.BackgroundColor = System.Drawing.Color.White;
            this.dgvLocalDrivingLicenseApplications.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLocalDrivingLicenseApplications.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLocalDrivingLicenseApplications.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(20, 50, 69);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(20, 50, 69);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLocalDrivingLicenseApplications.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvLocalDrivingLicenseApplications.ColumnHeadersHeight = 46;
            this.dgvLocalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLocalDrivingLicenseApplications.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colLocalDrivingLicenseApplicationID,
                this.colClassName,
                this.colNationalNo,
                this.colFullName,
                this.colApplicationDate,
                this.colPassedTestCount,
                this.colStatus});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(211, 239, 235);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLocalDrivingLicenseApplications.DefaultCellStyle = cellStyle;
            this.dgvLocalDrivingLicenseApplications.EnableHeadersVisualStyles = false;
            this.dgvLocalDrivingLicenseApplications.GridColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.dgvLocalDrivingLicenseApplications.Location = new System.Drawing.Point(20, 22);
            this.dgvLocalDrivingLicenseApplications.MultiSelect = false;
            this.dgvLocalDrivingLicenseApplications.Name = "dgvLocalDrivingLicenseApplications";
            this.dgvLocalDrivingLicenseApplications.ReadOnly = true;
            this.dgvLocalDrivingLicenseApplications.RowHeadersVisible = false;
            this.dgvLocalDrivingLicenseApplications.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.dgvLocalDrivingLicenseApplications.RowTemplate.Height = 40;
            this.dgvLocalDrivingLicenseApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLocalDrivingLicenseApplications.Size = new System.Drawing.Size(1120, 554);
            this.dgvLocalDrivingLicenseApplications.TabIndex = 0;
            // 
            // colLocalDrivingLicenseApplicationID
            // 
            this.colLocalDrivingLicenseApplicationID.DataPropertyName = "LocalDrivingLicenseApplicationID";
            this.colLocalDrivingLicenseApplicationID.FillWeight = 95F;
            this.colLocalDrivingLicenseApplicationID.HeaderText = "L.D.L.AppID";
            this.colLocalDrivingLicenseApplicationID.MinimumWidth = 88;
            this.colLocalDrivingLicenseApplicationID.Name = "colLocalDrivingLicenseApplicationID";
            this.colLocalDrivingLicenseApplicationID.ReadOnly = true;
            // 
            // colClassName
            // 
            this.colClassName.DataPropertyName = "ClassName";
            this.colClassName.FillWeight = 220F;
            this.colClassName.HeaderText = "Driving Class";
            this.colClassName.MinimumWidth = 165;
            this.colClassName.Name = "colClassName";
            this.colClassName.ReadOnly = true;
            // 
            // colNationalNo
            // 
            this.colNationalNo.DataPropertyName = "NationalNo";
            this.colNationalNo.FillWeight = 105F;
            this.colNationalNo.HeaderText = "National No.";
            this.colNationalNo.MinimumWidth = 96;
            this.colNationalNo.Name = "colNationalNo";
            this.colNationalNo.ReadOnly = true;
            // 
            // colFullName
            // 
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.FillWeight = 225F;
            this.colFullName.HeaderText = "Full Name";
            this.colFullName.MinimumWidth = 185;
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            // 
            // colApplicationDate
            // 
            this.colApplicationDate.DataPropertyName = "ApplicationDate";
            dateStyle.Format = "dd/MM/yyyy hh:mm tt";
            this.colApplicationDate.DefaultCellStyle = dateStyle;
            this.colApplicationDate.FillWeight = 148F;
            this.colApplicationDate.HeaderText = "Application Date";
            this.colApplicationDate.MinimumWidth = 148;
            this.colApplicationDate.Name = "colApplicationDate";
            this.colApplicationDate.ReadOnly = true;
            // 
            // colPassedTestCount
            // 
            this.colPassedTestCount.DataPropertyName = "PassedTestCount";
            numberStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPassedTestCount.DefaultCellStyle = numberStyle;
            this.colPassedTestCount.FillWeight = 100F;
            this.colPassedTestCount.HeaderText = "Passed Tests";
            this.colPassedTestCount.MinimumWidth = 95;
            this.colPassedTestCount.Name = "colPassedTestCount";
            this.colPassedTestCount.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Status";
            statusStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colStatus.DefaultCellStyle = statusStyle;
            this.colStatus.FillWeight = 105F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 100;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // frmIndexScreenLocalDrivingLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.ClientSize = new System.Drawing.Size(1160, 598);
            this.Controls.Add(this.dgvLocalDrivingLicenseApplications);
            this.MinimumSize = new System.Drawing.Size(950, 480);
            this.Name = "frmIndexScreenLocalDrivingLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Local Driving License Applications";
            this.Load += new System.EventHandler(this.frmIndexScreenLocalDrivingLicense_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseApplications)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLocalDrivingLicenseApplications;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocalDrivingLicenseApplicationID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClassName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNationalNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApplicationDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPassedTestCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
