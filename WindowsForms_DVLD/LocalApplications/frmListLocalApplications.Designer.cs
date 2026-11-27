namespace WindowsForms_DVLD
{
    partial class frmListLocalApplications
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ctrlFilter = new WindowsForms_DVLD.ctrlSearchFilter();
            this.btnAddApplication = new System.Windows.Forms.Button();
            this.dgvApplications = new System.Windows.Forms.DataGridView();
            this.lblRecords = new System.Windows.Forms.Label();
            this.cmsApplications = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmEditApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCancelApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmScheduleTests = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmVisionTest = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmTheoryTest = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmPracticalTest = new System.Windows.Forms.ToolStripMenuItem();
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmIssueLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmLicenseHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).BeginInit();
            this.SuspendLayout();
            // 
            // ctrlFilter
            // 
            this.ctrlFilter.Location = new System.Drawing.Point(12, 12);
            this.ctrlFilter.Name = "ctrlFilter";
            this.ctrlFilter.Size = new System.Drawing.Size(500, 30);
            this.ctrlFilter.TabIndex = 0;
            this.ctrlFilter.Search += new System.EventHandler(this.ctrlFilter_Search);
            // 
            // btnAddApplication
            // 
            this.btnAddApplication.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnAddApplication.Location = new System.Drawing.Point(948, 10);
            this.btnAddApplication.Name = "btnAddApplication";
            this.btnAddApplication.Size = new System.Drawing.Size(140, 28);
            this.btnAddApplication.TabIndex = 1;
            this.btnAddApplication.Text = "New Application";
            this.btnAddApplication.UseVisualStyleBackColor = true;
            this.btnAddApplication.Click += new System.EventHandler(this.btnAddApplication_Click);
            // 
            // dgvApplications
            // 
            this.dgvApplications.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.dgvApplications.AllowUserToAddRows = false;
            this.dgvApplications.AllowUserToDeleteRows = false;
            this.dgvApplications.AllowUserToResizeRows = false;
            this.dgvApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApplications.ContextMenuStrip = this.cmsApplications;
            this.dgvApplications.Location = new System.Drawing.Point(12, 48);
            this.dgvApplications.MultiSelect = false;
            this.dgvApplications.Name = "dgvApplications";
            this.dgvApplications.ReadOnly = true;
            this.dgvApplications.RowHeadersVisible = false;
            this.dgvApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApplications.Size = new System.Drawing.Size(1076, 475);
            this.dgvApplications.TabIndex = 2;
            // 
            // lblRecords
            // 
            this.lblRecords.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblRecords.AutoSize = true;
            this.lblRecords.Location = new System.Drawing.Point(12, 532);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(76, 13);
            this.lblRecords.TabIndex = 3;
            this.lblRecords.Text = "# Records: 0";
            // 
            // cmsApplications
            // 
            this.cmsApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmShowApplication,
            this.tsmEditApplication,
            this.tsmCancelApplication,
            this.sep1,
            this.tsmScheduleTests,
            this.sep2,
            this.tsmIssueLicense,
            this.tsmShowLicense,
            this.tsmLicenseHistory});
            this.cmsApplications.Name = "cmsApplications";
            this.cmsApplications.Size = new System.Drawing.Size(200, 202);
            this.cmsApplications.Opening += new System.ComponentModel.CancelEventHandler(this.cmsApplications_Opening);
            // 
            // tsmShowApplication
            // 
            this.tsmShowApplication.Name = "tsmShowApplication";
            this.tsmShowApplication.Size = new System.Drawing.Size(180, 22);
            this.tsmShowApplication.Text = "Show Application Details";
            this.tsmShowApplication.Click += new System.EventHandler(this.tsmShowApplication_Click);
            // 
            // tsmEditApplication
            // 
            this.tsmEditApplication.Name = "tsmEditApplication";
            this.tsmEditApplication.Size = new System.Drawing.Size(180, 22);
            this.tsmEditApplication.Text = "Edit Application";
            this.tsmEditApplication.Click += new System.EventHandler(this.tsmEditApplication_Click);
            // 
            // tsmCancelApplication
            // 
            this.tsmCancelApplication.Name = "tsmCancelApplication";
            this.tsmCancelApplication.Size = new System.Drawing.Size(180, 22);
            this.tsmCancelApplication.Text = "Cancel Application";
            this.tsmCancelApplication.Click += new System.EventHandler(this.tsmCancelApplication_Click);
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(177, 6);
            // 
            // tsmScheduleTests
            // 
            this.tsmScheduleTests.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmVisionTest,
            this.tsmTheoryTest,
            this.tsmPracticalTest});
            this.tsmScheduleTests.Name = "tsmScheduleTests";
            this.tsmScheduleTests.Size = new System.Drawing.Size(180, 22);
            this.tsmScheduleTests.Text = "Schedule Tests";
            // 
            // tsmVisionTest
            // 
            this.tsmVisionTest.Name = "tsmVisionTest";
            this.tsmVisionTest.Size = new System.Drawing.Size(180, 22);
            this.tsmVisionTest.Text = "Vision Test";
            this.tsmVisionTest.Click += new System.EventHandler(this.tsmVisionTest_Click);
            // 
            // tsmTheoryTest
            // 
            this.tsmTheoryTest.Name = "tsmTheoryTest";
            this.tsmTheoryTest.Size = new System.Drawing.Size(180, 22);
            this.tsmTheoryTest.Text = "Written (Theory) Test";
            this.tsmTheoryTest.Click += new System.EventHandler(this.tsmTheoryTest_Click);
            // 
            // tsmPracticalTest
            // 
            this.tsmPracticalTest.Name = "tsmPracticalTest";
            this.tsmPracticalTest.Size = new System.Drawing.Size(180, 22);
            this.tsmPracticalTest.Text = "Practical (Street) Test";
            this.tsmPracticalTest.Click += new System.EventHandler(this.tsmPracticalTest_Click);
            // 
            // sep2
            // 
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(177, 6);
            // 
            // tsmIssueLicense
            // 
            this.tsmIssueLicense.Name = "tsmIssueLicense";
            this.tsmIssueLicense.Size = new System.Drawing.Size(180, 22);
            this.tsmIssueLicense.Text = "Issue Driving License";
            this.tsmIssueLicense.Click += new System.EventHandler(this.tsmIssueLicense_Click);
            // 
            // tsmShowLicense
            // 
            this.tsmShowLicense.Name = "tsmShowLicense";
            this.tsmShowLicense.Size = new System.Drawing.Size(180, 22);
            this.tsmShowLicense.Text = "Show License";
            this.tsmShowLicense.Click += new System.EventHandler(this.tsmShowLicense_Click);
            // 
            // tsmLicenseHistory
            // 
            this.tsmLicenseHistory.Name = "tsmLicenseHistory";
            this.tsmLicenseHistory.Size = new System.Drawing.Size(180, 22);
            this.tsmLicenseHistory.Text = "Show Person License History";
            this.tsmLicenseHistory.Click += new System.EventHandler(this.tsmLicenseHistory_Click);
            // 
            // frmListLocalApplications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 560);
            this.Controls.Add(this.lblRecords);
            this.Controls.Add(this.dgvApplications);
            this.Controls.Add(this.btnAddApplication);
            this.Controls.Add(this.ctrlFilter);
            this.Name = "frmListLocalApplications";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Local Driving License Applications";
            this.Load += new System.EventHandler(this.frmListLocalApplications_Load);
            this.cmsApplications.ResumeLayout(false);
            this.cmsApplications.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private WindowsForms_DVLD.ctrlSearchFilter ctrlFilter;
        private System.Windows.Forms.Button btnAddApplication;
        private System.Windows.Forms.DataGridView dgvApplications;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.ContextMenuStrip cmsApplications;
        private System.Windows.Forms.ToolStripMenuItem tsmShowApplication;
        private System.Windows.Forms.ToolStripMenuItem tsmEditApplication;
        private System.Windows.Forms.ToolStripMenuItem tsmCancelApplication;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripMenuItem tsmScheduleTests;
        private System.Windows.Forms.ToolStripMenuItem tsmVisionTest;
        private System.Windows.Forms.ToolStripMenuItem tsmTheoryTest;
        private System.Windows.Forms.ToolStripMenuItem tsmPracticalTest;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripMenuItem tsmIssueLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmShowLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmLicenseHistory;
    }
}
