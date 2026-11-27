namespace WindowsForms_DVLD
{
    partial class frmListDetainedLicenses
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
            this.btnDetain = new System.Windows.Forms.Button();
            this.btnRelease = new System.Windows.Forms.Button();
            this.dgvDetained = new System.Windows.Forms.DataGridView();
            this.lblRecords = new System.Windows.Forms.Label();
            this.cmsDetained = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowPerson = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmLicenseHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmRelease = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsDetained.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetained)).BeginInit();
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
            // btnDetain
            // 
            this.btnDetain.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnDetain.Location = new System.Drawing.Point(818, 10);
            this.btnDetain.Name = "btnDetain";
            this.btnDetain.Size = new System.Drawing.Size(130, 28);
            this.btnDetain.TabIndex = 1;
            this.btnDetain.Text = "Detain License";
            this.btnDetain.UseVisualStyleBackColor = true;
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);
            // 
            // btnRelease
            // 
            this.btnRelease.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnRelease.Location = new System.Drawing.Point(958, 10);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(130, 28);
            this.btnRelease.TabIndex = 2;
            this.btnRelease.Text = "Release License";
            this.btnRelease.UseVisualStyleBackColor = true;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            // 
            // dgvDetained
            // 
            this.dgvDetained.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.dgvDetained.AllowUserToAddRows = false;
            this.dgvDetained.AllowUserToDeleteRows = false;
            this.dgvDetained.AllowUserToResizeRows = false;
            this.dgvDetained.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetained.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetained.ContextMenuStrip = this.cmsDetained;
            this.dgvDetained.Location = new System.Drawing.Point(12, 48);
            this.dgvDetained.MultiSelect = false;
            this.dgvDetained.Name = "dgvDetained";
            this.dgvDetained.ReadOnly = true;
            this.dgvDetained.RowHeadersVisible = false;
            this.dgvDetained.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetained.Size = new System.Drawing.Size(1076, 475);
            this.dgvDetained.TabIndex = 3;
            // 
            // lblRecords
            // 
            this.lblRecords.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblRecords.AutoSize = true;
            this.lblRecords.Location = new System.Drawing.Point(12, 532);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(76, 13);
            this.lblRecords.TabIndex = 4;
            this.lblRecords.Text = "# Records: 0";
            // 
            // cmsDetained
            // 
            this.cmsDetained.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmShowPerson,
            this.tsmShowLicense,
            this.tsmLicenseHistory,
            this.sep1,
            this.tsmRelease});
            this.cmsDetained.Name = "cmsDetained";
            this.cmsDetained.Size = new System.Drawing.Size(200, 114);
            this.cmsDetained.Opening += new System.ComponentModel.CancelEventHandler(this.cmsDetained_Opening);
            // 
            // tsmShowPerson
            // 
            this.tsmShowPerson.Name = "tsmShowPerson";
            this.tsmShowPerson.Size = new System.Drawing.Size(180, 22);
            this.tsmShowPerson.Text = "Show Person Details";
            this.tsmShowPerson.Click += new System.EventHandler(this.tsmShowPerson_Click);
            // 
            // tsmShowLicense
            // 
            this.tsmShowLicense.Name = "tsmShowLicense";
            this.tsmShowLicense.Size = new System.Drawing.Size(180, 22);
            this.tsmShowLicense.Text = "Show License Info";
            this.tsmShowLicense.Click += new System.EventHandler(this.tsmShowLicense_Click);
            // 
            // tsmLicenseHistory
            // 
            this.tsmLicenseHistory.Name = "tsmLicenseHistory";
            this.tsmLicenseHistory.Size = new System.Drawing.Size(180, 22);
            this.tsmLicenseHistory.Text = "Show Person License History";
            this.tsmLicenseHistory.Click += new System.EventHandler(this.tsmLicenseHistory_Click);
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(177, 6);
            // 
            // tsmRelease
            // 
            this.tsmRelease.Name = "tsmRelease";
            this.tsmRelease.Size = new System.Drawing.Size(180, 22);
            this.tsmRelease.Text = "Release Detained License";
            this.tsmRelease.Click += new System.EventHandler(this.tsmRelease_Click);
            // 
            // frmListDetainedLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 560);
            this.Controls.Add(this.lblRecords);
            this.Controls.Add(this.dgvDetained);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.btnDetain);
            this.Controls.Add(this.ctrlFilter);
            this.Name = "frmListDetainedLicenses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Detained Licenses";
            this.Load += new System.EventHandler(this.frmListDetainedLicenses_Load);
            this.cmsDetained.ResumeLayout(false);
            this.cmsDetained.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetained)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private WindowsForms_DVLD.ctrlSearchFilter ctrlFilter;
        private System.Windows.Forms.Button btnDetain;
        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.DataGridView dgvDetained;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.ContextMenuStrip cmsDetained;
        private System.Windows.Forms.ToolStripMenuItem tsmShowPerson;
        private System.Windows.Forms.ToolStripMenuItem tsmShowLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmLicenseHistory;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripMenuItem tsmRelease;
    }
}
