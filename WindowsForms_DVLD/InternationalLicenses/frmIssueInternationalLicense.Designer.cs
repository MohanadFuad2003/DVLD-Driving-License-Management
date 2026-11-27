namespace WindowsForms_DVLD
{
    partial class frmIssueInternationalLicense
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
            this.ctrlLicenseFilter = new WindowsForms_DVLD.ctrlLicenseCardWithFilter();
            this.gbApplication = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblValidity = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblLocalLicenseID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblInternationalLicenseID = new System.Windows.Forms.Label();
            this.lnkLicenseHistory = new System.Windows.Forms.LinkLabel();
            this.lnkShowInternationalLicense = new System.Windows.Forms.LinkLabel();
            this.btnIssue = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbApplication.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrlLicenseFilter
            // 
            this.ctrlLicenseFilter.Location = new System.Drawing.Point(12, 12);
            this.ctrlLicenseFilter.Name = "ctrlLicenseFilter";
            this.ctrlLicenseFilter.Size = new System.Drawing.Size(760, 325);
            this.ctrlLicenseFilter.TabIndex = 0;
            this.ctrlLicenseFilter.LicenseSelected += new System.EventHandler(this.ctrlLicenseFilter_LicenseSelected);
            // 
            // gbApplication
            // 
            this.gbApplication.Controls.Add(this.label1);
            this.gbApplication.Controls.Add(this.lblApplicationFees);
            this.gbApplication.Controls.Add(this.label2);
            this.gbApplication.Controls.Add(this.lblValidity);
            this.gbApplication.Controls.Add(this.label3);
            this.gbApplication.Controls.Add(this.lblLocalLicenseID);
            this.gbApplication.Controls.Add(this.label4);
            this.gbApplication.Controls.Add(this.lblInternationalLicenseID);
            this.gbApplication.Location = new System.Drawing.Point(12, 342);
            this.gbApplication.Name = "gbApplication";
            this.gbApplication.Size = new System.Drawing.Size(760, 80);
            this.gbApplication.TabStop = false;
            this.gbApplication.Text = "Application Info";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Application Fees:";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.Location = new System.Drawing.Point(140, 25);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(22, 13);
            this.lblApplicationFees.TabIndex = 1;
            this.lblApplicationFees.Text = "N/A";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Validity (Years):";
            // 
            // lblValidity
            // 
            this.lblValidity.AutoSize = true;
            this.lblValidity.Location = new System.Drawing.Point(140, 50);
            this.lblValidity.Name = "lblValidity";
            this.lblValidity.Size = new System.Drawing.Size(22, 13);
            this.lblValidity.TabIndex = 3;
            this.lblValidity.Text = "N/A";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(400, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Local License ID:";
            // 
            // lblLocalLicenseID
            // 
            this.lblLocalLicenseID.AutoSize = true;
            this.lblLocalLicenseID.Location = new System.Drawing.Point(540, 25);
            this.lblLocalLicenseID.Name = "lblLocalLicenseID";
            this.lblLocalLicenseID.Size = new System.Drawing.Size(22, 13);
            this.lblLocalLicenseID.TabIndex = 5;
            this.lblLocalLicenseID.Text = "N/A";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(400, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(154, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "International License ID:";
            // 
            // lblInternationalLicenseID
            // 
            this.lblInternationalLicenseID.AutoSize = true;
            this.lblInternationalLicenseID.Location = new System.Drawing.Point(540, 50);
            this.lblInternationalLicenseID.Name = "lblInternationalLicenseID";
            this.lblInternationalLicenseID.Size = new System.Drawing.Size(22, 13);
            this.lblInternationalLicenseID.TabIndex = 7;
            this.lblInternationalLicenseID.Text = "N/A";
            // 
            // lnkLicenseHistory
            // 
            this.lnkLicenseHistory.AutoSize = true;
            this.lnkLicenseHistory.Location = new System.Drawing.Point(12, 442);
            this.lnkLicenseHistory.Name = "lnkLicenseHistory";
            this.lnkLicenseHistory.Size = new System.Drawing.Size(124, 13);
            this.lnkLicenseHistory.TabIndex = 2;
            this.lnkLicenseHistory.TabStop = true;
            this.lnkLicenseHistory.Text = "Show License History";
            this.lnkLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLicenseHistory_LinkClicked);
            // 
            // lnkShowInternationalLicense
            // 
            this.lnkShowInternationalLicense.AutoSize = true;
            this.lnkShowInternationalLicense.Location = new System.Drawing.Point(160, 442);
            this.lnkShowInternationalLicense.Name = "lnkShowInternationalLicense";
            this.lnkShowInternationalLicense.Size = new System.Drawing.Size(190, 13);
            this.lnkShowInternationalLicense.TabIndex = 3;
            this.lnkShowInternationalLicense.TabStop = true;
            this.lnkShowInternationalLicense.Text = "Show International License Info";
            this.lnkShowInternationalLicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkShowInternationalLicense_LinkClicked);
            // 
            // btnIssue
            // 
            this.btnIssue.Location = new System.Drawing.Point(577, 435);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(95, 30);
            this.btnIssue.TabIndex = 4;
            this.btnIssue.Text = "Issue";
            this.btnIssue.UseVisualStyleBackColor = true;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(682, 435);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 30);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmIssueInternationalLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 475);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.lnkShowInternationalLicense);
            this.Controls.Add(this.lnkLicenseHistory);
            this.Controls.Add(this.gbApplication);
            this.Controls.Add(this.ctrlLicenseFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmIssueInternationalLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "International License Application";
            this.Load += new System.EventHandler(this.frmIssueInternationalLicense_Load);
            this.gbApplication.ResumeLayout(false);
            this.gbApplication.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private WindowsForms_DVLD.ctrlLicenseCardWithFilter ctrlLicenseFilter;
        private System.Windows.Forms.GroupBox gbApplication;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblValidity;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblLocalLicenseID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblInternationalLicenseID;
        private System.Windows.Forms.LinkLabel lnkLicenseHistory;
        private System.Windows.Forms.LinkLabel lnkShowInternationalLicense;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Button btnClose;
    }
}
