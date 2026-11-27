namespace WindowsForms_DVLD
{
    partial class ctrlLocalApplicationInfo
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbLocal = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblLocalAppID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblClassName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPassedTests = new System.Windows.Forms.Label();
            this.lnkShowLicense = new System.Windows.Forms.LinkLabel();
            this.ctrlApplicationInfo1 = new WindowsForms_DVLD.ctrlApplicationInfo();
            this.gbLocal.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbLocal
            // 
            this.gbLocal.Controls.Add(this.label1);
            this.gbLocal.Controls.Add(this.lblLocalAppID);
            this.gbLocal.Controls.Add(this.label2);
            this.gbLocal.Controls.Add(this.lblClassName);
            this.gbLocal.Controls.Add(this.label3);
            this.gbLocal.Controls.Add(this.lblPassedTests);
            this.gbLocal.Controls.Add(this.lnkShowLicense);
            this.gbLocal.Location = new System.Drawing.Point(0, 0);
            this.gbLocal.Name = "gbLocal";
            this.gbLocal.Size = new System.Drawing.Size(760, 80);
            this.gbLocal.TabStop = false;
            this.gbLocal.Text = "Driving License Application Info";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "D.L.App ID:";
            // 
            // lblLocalAppID
            // 
            this.lblLocalAppID.AutoSize = true;
            this.lblLocalAppID.Location = new System.Drawing.Point(90, 25);
            this.lblLocalAppID.Name = "lblLocalAppID";
            this.lblLocalAppID.Size = new System.Drawing.Size(22, 13);
            this.lblLocalAppID.TabIndex = 1;
            this.lblLocalAppID.Text = "N/A";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(200, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Applied For License:";
            // 
            // lblClassName
            // 
            this.lblClassName.AutoSize = true;
            this.lblClassName.Location = new System.Drawing.Point(315, 25);
            this.lblClassName.Name = "lblClassName";
            this.lblClassName.Size = new System.Drawing.Size(22, 13);
            this.lblClassName.TabIndex = 3;
            this.lblClassName.Text = "N/A";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(560, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Passed Tests:";
            // 
            // lblPassedTests
            // 
            this.lblPassedTests.AutoSize = true;
            this.lblPassedTests.Location = new System.Drawing.Point(640, 25);
            this.lblPassedTests.Name = "lblPassedTests";
            this.lblPassedTests.Size = new System.Drawing.Size(22, 13);
            this.lblPassedTests.TabIndex = 5;
            this.lblPassedTests.Text = "N/A";
            // 
            // lnkShowLicense
            // 
            this.lnkShowLicense.AutoSize = true;
            this.lnkShowLicense.Location = new System.Drawing.Point(15, 52);
            this.lnkShowLicense.Name = "lnkShowLicense";
            this.lnkShowLicense.Size = new System.Drawing.Size(106, 13);
            this.lnkShowLicense.TabIndex = 6;
            this.lnkShowLicense.TabStop = true;
            this.lnkShowLicense.Text = "Show License Info";
            this.lnkShowLicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkShowLicense_LinkClicked);
            // 
            // ctrlApplicationInfo1
            // 
            this.ctrlApplicationInfo1.Location = new System.Drawing.Point(0, 85);
            this.ctrlApplicationInfo1.Name = "ctrlApplicationInfo1";
            this.ctrlApplicationInfo1.Size = new System.Drawing.Size(760, 150);
            this.ctrlApplicationInfo1.TabIndex = 1;
            // 
            // ctrlLocalApplicationInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ctrlApplicationInfo1);
            this.Controls.Add(this.gbLocal);
            this.Name = "ctrlLocalApplicationInfo";
            this.Size = new System.Drawing.Size(760, 235);
            this.gbLocal.ResumeLayout(false);
            this.gbLocal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbLocal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblLocalAppID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblClassName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPassedTests;
        private System.Windows.Forms.LinkLabel lnkShowLicense;
        private WindowsForms_DVLD.ctrlApplicationInfo ctrlApplicationInfo1;
    }
}
