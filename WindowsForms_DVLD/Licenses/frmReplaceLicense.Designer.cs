namespace WindowsForms_DVLD
{
    partial class frmReplaceLicense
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
            this.gbReplaceFor = new System.Windows.Forms.GroupBox();
            this.rbDamaged = new System.Windows.Forms.RadioButton();
            this.rbLost = new System.Windows.Forms.RadioButton();
            this.ctrlLicenseFilter = new WindowsForms_DVLD.ctrlLicenseCardWithFilter();
            this.gbApplication = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblOldLicenseID = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblNewLicenseID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lnkLicenseHistory = new System.Windows.Forms.LinkLabel();
            this.lnkShowNewLicense = new System.Windows.Forms.LinkLabel();
            this.btnIssue = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbReplaceFor.SuspendLayout();
            this.gbApplication.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbReplaceFor
            // 
            this.gbReplaceFor.Controls.Add(this.rbDamaged);
            this.gbReplaceFor.Controls.Add(this.rbLost);
            this.gbReplaceFor.Location = new System.Drawing.Point(12, 12);
            this.gbReplaceFor.Name = "gbReplaceFor";
            this.gbReplaceFor.Size = new System.Drawing.Size(760, 50);
            this.gbReplaceFor.TabStop = false;
            this.gbReplaceFor.Text = "Replacement For";
            // 
            // rbDamaged
            // 
            this.rbDamaged.AutoSize = true;
            this.rbDamaged.Checked = true;
            this.rbDamaged.Location = new System.Drawing.Point(15, 20);
            this.rbDamaged.Name = "rbDamaged";
            this.rbDamaged.Size = new System.Drawing.Size(114, 17);
            this.rbDamaged.TabIndex = 0;
            this.rbDamaged.Text = "Damaged License";
            this.rbDamaged.UseVisualStyleBackColor = true;
            this.rbDamaged.CheckedChanged += new System.EventHandler(this.rbReplaceFor_CheckedChanged);
            // 
            // rbLost
            // 
            this.rbLost.AutoSize = true;
            this.rbLost.Location = new System.Drawing.Point(180, 20);
            this.rbLost.Name = "rbLost";
            this.rbLost.Size = new System.Drawing.Size(96, 17);
            this.rbLost.TabIndex = 1;
            this.rbLost.Text = "Lost License";
            this.rbLost.UseVisualStyleBackColor = true;
            this.rbLost.CheckedChanged += new System.EventHandler(this.rbReplaceFor_CheckedChanged);
            // 
            // ctrlLicenseFilter
            // 
            this.ctrlLicenseFilter.Location = new System.Drawing.Point(12, 68);
            this.ctrlLicenseFilter.Name = "ctrlLicenseFilter";
            this.ctrlLicenseFilter.Size = new System.Drawing.Size(760, 325);
            this.ctrlLicenseFilter.TabIndex = 1;
            this.ctrlLicenseFilter.LicenseSelected += new System.EventHandler(this.ctrlLicenseFilter_LicenseSelected);
            // 
            // gbApplication
            // 
            this.gbApplication.Controls.Add(this.label1);
            this.gbApplication.Controls.Add(this.lblApplicationFees);
            this.gbApplication.Controls.Add(this.label2);
            this.gbApplication.Controls.Add(this.lblOldLicenseID);
            this.gbApplication.Controls.Add(this.label3);
            this.gbApplication.Controls.Add(this.lblNewLicenseID);
            this.gbApplication.Controls.Add(this.label4);
            this.gbApplication.Controls.Add(this.lblCreatedBy);
            this.gbApplication.Location = new System.Drawing.Point(12, 398);
            this.gbApplication.Name = "gbApplication";
            this.gbApplication.Size = new System.Drawing.Size(760, 75);
            this.gbApplication.TabStop = false;
            this.gbApplication.Text = "Application Info";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Application Fees:";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.Location = new System.Drawing.Point(140, 22);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(22, 13);
            this.lblApplicationFees.TabIndex = 1;
            this.lblApplicationFees.Text = "N/A";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Old License ID:";
            // 
            // lblOldLicenseID
            // 
            this.lblOldLicenseID.AutoSize = true;
            this.lblOldLicenseID.Location = new System.Drawing.Point(140, 46);
            this.lblOldLicenseID.Name = "lblOldLicenseID";
            this.lblOldLicenseID.Size = new System.Drawing.Size(22, 13);
            this.lblOldLicenseID.TabIndex = 3;
            this.lblOldLicenseID.Text = "N/A";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(400, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "New License ID:";
            // 
            // lblNewLicenseID
            // 
            this.lblNewLicenseID.AutoSize = true;
            this.lblNewLicenseID.Location = new System.Drawing.Point(520, 22);
            this.lblNewLicenseID.Name = "lblNewLicenseID";
            this.lblNewLicenseID.Size = new System.Drawing.Size(22, 13);
            this.lblNewLicenseID.TabIndex = 5;
            this.lblNewLicenseID.Text = "N/A";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(400, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Created By:";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Location = new System.Drawing.Point(520, 46);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(22, 13);
            this.lblCreatedBy.TabIndex = 7;
            this.lblCreatedBy.Text = "N/A";
            // 
            // lnkLicenseHistory
            // 
            this.lnkLicenseHistory.AutoSize = true;
            this.lnkLicenseHistory.Location = new System.Drawing.Point(12, 492);
            this.lnkLicenseHistory.Name = "lnkLicenseHistory";
            this.lnkLicenseHistory.Size = new System.Drawing.Size(124, 13);
            this.lnkLicenseHistory.TabIndex = 3;
            this.lnkLicenseHistory.TabStop = true;
            this.lnkLicenseHistory.Text = "Show License History";
            this.lnkLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLicenseHistory_LinkClicked);
            // 
            // lnkShowNewLicense
            // 
            this.lnkShowNewLicense.AutoSize = true;
            this.lnkShowNewLicense.Location = new System.Drawing.Point(160, 492);
            this.lnkShowNewLicense.Name = "lnkShowNewLicense";
            this.lnkShowNewLicense.Size = new System.Drawing.Size(130, 13);
            this.lnkShowNewLicense.TabIndex = 4;
            this.lnkShowNewLicense.TabStop = true;
            this.lnkShowNewLicense.Text = "Show New License Info";
            this.lnkShowNewLicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkShowNewLicense_LinkClicked);
            // 
            // btnIssue
            // 
            this.btnIssue.Location = new System.Drawing.Point(547, 485);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(125, 30);
            this.btnIssue.TabIndex = 5;
            this.btnIssue.Text = "Issue Replacement";
            this.btnIssue.UseVisualStyleBackColor = true;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(682, 485);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 30);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmReplaceLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 530);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.lnkShowNewLicense);
            this.Controls.Add(this.lnkLicenseHistory);
            this.Controls.Add(this.gbApplication);
            this.Controls.Add(this.ctrlLicenseFilter);
            this.Controls.Add(this.gbReplaceFor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReplaceLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Replacement for Lost or Damaged License";
            this.Load += new System.EventHandler(this.frmReplaceLicense_Load);
            this.gbApplication.ResumeLayout(false);
            this.gbApplication.PerformLayout();
            this.gbReplaceFor.ResumeLayout(false);
            this.gbReplaceFor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbReplaceFor;
        private System.Windows.Forms.RadioButton rbDamaged;
        private System.Windows.Forms.RadioButton rbLost;
        private WindowsForms_DVLD.ctrlLicenseCardWithFilter ctrlLicenseFilter;
        private System.Windows.Forms.GroupBox gbApplication;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblOldLicenseID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblNewLicenseID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.LinkLabel lnkLicenseHistory;
        private System.Windows.Forms.LinkLabel lnkShowNewLicense;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Button btnClose;
    }
}
