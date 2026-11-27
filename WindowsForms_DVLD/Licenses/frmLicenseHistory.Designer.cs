namespace WindowsForms_DVLD
{
    partial class frmLicenseHistory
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
            this.ctrlPersonDetails1 = new WindowsForms_DVLD.ctrlPersonDetails();
            this.tabLicenses = new System.Windows.Forms.TabControl();
            this.tabLocal = new System.Windows.Forms.TabPage();
            this.tabInternational = new System.Windows.Forms.TabPage();
            this.dgvLocalLicenses = new System.Windows.Forms.DataGridView();
            this.dgvInternationalLicenses = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsLocal = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowLocalLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsInternational = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmShowInternationalLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tabLicenses.SuspendLayout();
            this.tabLocal.SuspendLayout();
            this.tabInternational.SuspendLayout();
            this.cmsLocal.SuspendLayout();
            this.cmsInternational.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenses)).BeginInit();
            this.SuspendLayout();
            // 
            // ctrlPersonDetails1
            // 
            this.ctrlPersonDetails1.Location = new System.Drawing.Point(12, 12);
            this.ctrlPersonDetails1.Name = "ctrlPersonDetails1";
            this.ctrlPersonDetails1.Size = new System.Drawing.Size(760, 235);
            this.ctrlPersonDetails1.TabIndex = 0;
            // 
            // tabLicenses
            // 
            this.tabLicenses.Controls.Add(this.tabLocal);
            this.tabLicenses.Controls.Add(this.tabInternational);
            this.tabLicenses.Location = new System.Drawing.Point(12, 255);
            this.tabLicenses.Name = "tabLicenses";
            this.tabLicenses.Size = new System.Drawing.Size(760, 295);
            this.tabLicenses.TabIndex = 1;
            this.tabLicenses.SelectedIndex = 0;
            // 
            // tabLocal
            // 
            this.tabLocal.Controls.Add(this.dgvLocalLicenses);
            this.tabLocal.Location = new System.Drawing.Point(4, 22);
            this.tabLocal.Name = "tabLocal";
            this.tabLocal.Padding = new System.Windows.Forms.Padding(3);
            this.tabLocal.Size = new System.Drawing.Size(752, 269);
            this.tabLocal.TabIndex = 0;
            this.tabLocal.Text = "Local Licenses";
            this.tabLocal.UseVisualStyleBackColor = true;
            // 
            // tabInternational
            // 
            this.tabInternational.Controls.Add(this.dgvInternationalLicenses);
            this.tabInternational.Location = new System.Drawing.Point(4, 22);
            this.tabInternational.Name = "tabInternational";
            this.tabInternational.Padding = new System.Windows.Forms.Padding(3);
            this.tabInternational.Size = new System.Drawing.Size(752, 269);
            this.tabInternational.TabIndex = 1;
            this.tabInternational.Text = "International Licenses";
            this.tabInternational.UseVisualStyleBackColor = true;
            // 
            // dgvLocalLicenses
            // 
            this.dgvLocalLicenses.AllowUserToAddRows = false;
            this.dgvLocalLicenses.AllowUserToDeleteRows = false;
            this.dgvLocalLicenses.AllowUserToResizeRows = false;
            this.dgvLocalLicenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLocalLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocalLicenses.ContextMenuStrip = this.cmsLocal;
            this.dgvLocalLicenses.Location = new System.Drawing.Point(6, 6);
            this.dgvLocalLicenses.MultiSelect = false;
            this.dgvLocalLicenses.Name = "dgvLocalLicenses";
            this.dgvLocalLicenses.ReadOnly = true;
            this.dgvLocalLicenses.RowHeadersVisible = false;
            this.dgvLocalLicenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLocalLicenses.Size = new System.Drawing.Size(740, 257);
            this.dgvLocalLicenses.TabIndex = 0;
            // 
            // dgvInternationalLicenses
            // 
            this.dgvInternationalLicenses.AllowUserToAddRows = false;
            this.dgvInternationalLicenses.AllowUserToDeleteRows = false;
            this.dgvInternationalLicenses.AllowUserToResizeRows = false;
            this.dgvInternationalLicenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInternationalLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternationalLicenses.ContextMenuStrip = this.cmsInternational;
            this.dgvInternationalLicenses.Location = new System.Drawing.Point(6, 6);
            this.dgvInternationalLicenses.MultiSelect = false;
            this.dgvInternationalLicenses.Name = "dgvInternationalLicenses";
            this.dgvInternationalLicenses.ReadOnly = true;
            this.dgvInternationalLicenses.RowHeadersVisible = false;
            this.dgvInternationalLicenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInternationalLicenses.Size = new System.Drawing.Size(740, 257);
            this.dgvInternationalLicenses.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(682, 558);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cmsLocal
            // 
            this.cmsLocal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmShowLocalLicense});
            this.cmsLocal.Name = "cmsLocal";
            this.cmsLocal.Size = new System.Drawing.Size(200, 26);
            // 
            // tsmShowLocalLicense
            // 
            this.tsmShowLocalLicense.Name = "tsmShowLocalLicense";
            this.tsmShowLocalLicense.Size = new System.Drawing.Size(180, 22);
            this.tsmShowLocalLicense.Text = "Show License Info";
            this.tsmShowLocalLicense.Click += new System.EventHandler(this.tsmShowLocalLicense_Click);
            // 
            // cmsInternational
            // 
            this.cmsInternational.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmShowInternationalLicense});
            this.cmsInternational.Name = "cmsInternational";
            this.cmsInternational.Size = new System.Drawing.Size(200, 26);
            // 
            // tsmShowInternationalLicense
            // 
            this.tsmShowInternationalLicense.Name = "tsmShowInternationalLicense";
            this.tsmShowInternationalLicense.Size = new System.Drawing.Size(180, 22);
            this.tsmShowInternationalLicense.Text = "Show License Info";
            this.tsmShowInternationalLicense.Click += new System.EventHandler(this.tsmShowInternationalLicense_Click);
            // 
            // frmLicenseHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 600);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabLicenses);
            this.Controls.Add(this.ctrlPersonDetails1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLicenseHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "License History";
            this.Load += new System.EventHandler(this.frmLicenseHistory_Load);
            this.cmsInternational.ResumeLayout(false);
            this.cmsInternational.PerformLayout();
            this.cmsLocal.ResumeLayout(false);
            this.cmsLocal.PerformLayout();
            this.tabInternational.ResumeLayout(false);
            this.tabInternational.PerformLayout();
            this.tabLocal.ResumeLayout(false);
            this.tabLocal.PerformLayout();
            this.tabLicenses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private WindowsForms_DVLD.ctrlPersonDetails ctrlPersonDetails1;
        private System.Windows.Forms.TabControl tabLicenses;
        private System.Windows.Forms.TabPage tabLocal;
        private System.Windows.Forms.TabPage tabInternational;
        private System.Windows.Forms.DataGridView dgvLocalLicenses;
        private System.Windows.Forms.DataGridView dgvInternationalLicenses;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsLocal;
        private System.Windows.Forms.ToolStripMenuItem tsmShowLocalLicense;
        private System.Windows.Forms.ContextMenuStrip cmsInternational;
        private System.Windows.Forms.ToolStripMenuItem tsmShowInternationalLicense;
    }
}
