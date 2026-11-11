namespace WindowsForms_DVLD.UserControls
{
    partial class ctrlUserDetails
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.ctrlPersonDetails1 = new WindowsForms_DVLD.UserControls.ctrlPersonDetails();
            this.grpLoginInformation = new System.Windows.Forms.GroupBox();
            this.lblIsActiveValue = new System.Windows.Forms.Label();
            this.lblUserNameValue = new System.Windows.Forms.Label();
            this.lblUserIDValue = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserID = new System.Windows.Forms.Label();
            this.pnlUserInfoDivider1 = new System.Windows.Forms.Panel();
            this.pnlUserInfoDivider2 = new System.Windows.Forms.Panel();
            this.grpLoginInformation.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrlPersonDetails1
            // 
            this.ctrlPersonDetails1.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.ctrlPersonDetails1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlPersonDetails1.Location = new System.Drawing.Point(20, 16);
            this.ctrlPersonDetails1.Name = "ctrlPersonDetails1";
            this.ctrlPersonDetails1.Size = new System.Drawing.Size(900, 350);
            this.ctrlPersonDetails1.TabIndex = 0;
            // 
            // grpLoginInformation
            // 
            this.grpLoginInformation.BackColor = System.Drawing.Color.White;
            this.grpLoginInformation.Controls.Add(this.lblIsActiveValue);
            this.grpLoginInformation.Controls.Add(this.lblUserNameValue);
            this.grpLoginInformation.Controls.Add(this.lblUserIDValue);
            this.grpLoginInformation.Controls.Add(this.lblIsActive);
            this.grpLoginInformation.Controls.Add(this.lblUserName);
            this.grpLoginInformation.Controls.Add(this.lblUserID);
            this.grpLoginInformation.Controls.Add(this.pnlUserInfoDivider1);
            this.grpLoginInformation.Controls.Add(this.pnlUserInfoDivider2);
            this.grpLoginInformation.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLoginInformation.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.grpLoginInformation.Location = new System.Drawing.Point(32, 382);
            this.grpLoginInformation.Name = "grpLoginInformation";
            this.grpLoginInformation.Size = new System.Drawing.Size(876, 88);
            this.grpLoginInformation.TabIndex = 1;
            this.grpLoginInformation.TabStop = false;
            this.grpLoginInformation.Text = "Login Information";
            // 
            // lblIsActiveValue
            // 
            this.lblIsActiveValue.AutoSize = true;
            this.lblIsActiveValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIsActiveValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblIsActiveValue.Location = new System.Drawing.Point(733, 38);
            this.lblIsActiveValue.Name = "lblIsActiveValue";
            this.lblIsActiveValue.Size = new System.Drawing.Size(34, 21);
            this.lblIsActiveValue.TabIndex = 5;
            this.lblIsActiveValue.Text = "N/A";
            // 
            // lblUserNameValue
            // 
            this.lblUserNameValue.AutoSize = true;
            this.lblUserNameValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserNameValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblUserNameValue.Location = new System.Drawing.Point(397, 38);
            this.lblUserNameValue.Name = "lblUserNameValue";
            this.lblUserNameValue.Size = new System.Drawing.Size(34, 21);
            this.lblUserNameValue.TabIndex = 4;
            this.lblUserNameValue.Text = "N/A";
            // 
            // lblUserIDValue
            // 
            this.lblUserIDValue.AutoSize = true;
            this.lblUserIDValue.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserIDValue.ForeColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.lblUserIDValue.Location = new System.Drawing.Point(127, 38);
            this.lblUserIDValue.Name = "lblUserIDValue";
            this.lblUserIDValue.Size = new System.Drawing.Size(34, 21);
            this.lblUserIDValue.TabIndex = 3;
            this.lblUserIDValue.Text = "N/A";
            // 
            // lblIsActive
            // 
            this.lblIsActive.AutoSize = true;
            this.lblIsActive.Location = new System.Drawing.Point(656, 38);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(71, 21);
            this.lblIsActive.TabIndex = 2;
            this.lblIsActive.Text = "Is Active:";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(294, 38);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(97, 21);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "User Name:";
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.Location = new System.Drawing.Point(53, 38);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(68, 21);
            this.lblUserID.TabIndex = 0;
            this.lblUserID.Text = "User ID:";
            // 
            // ctrlUserDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.Controls.Add(this.grpLoginInformation);
            this.Controls.Add(this.ctrlPersonDetails1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ctrlUserDetails";
            this.Size = new System.Drawing.Size(940, 490);
            // 
            // pnlUserInfoDivider1
            // 
            this.pnlUserInfoDivider1.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlUserInfoDivider1.Location = new System.Drawing.Point(261, 31);
            this.pnlUserInfoDivider1.Name = "pnlUserInfoDivider1";
            this.pnlUserInfoDivider1.Size = new System.Drawing.Size(1, 37);
            this.pnlUserInfoDivider1.TabIndex = 0;
            // 
            // pnlUserInfoDivider2
            // 
            this.pnlUserInfoDivider2.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlUserInfoDivider2.Location = new System.Drawing.Point(619, 31);
            this.pnlUserInfoDivider2.Name = "pnlUserInfoDivider2";
            this.pnlUserInfoDivider2.Size = new System.Drawing.Size(1, 37);
            this.pnlUserInfoDivider2.TabIndex = 0;
            this.grpLoginInformation.ResumeLayout(false);
            this.grpLoginInformation.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUserInfoDivider2;

        private System.Windows.Forms.Panel pnlUserInfoDivider1;

        private ctrlPersonDetails ctrlPersonDetails1;
        private System.Windows.Forms.GroupBox grpLoginInformation;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.Label lblIsActiveValue;
        private System.Windows.Forms.Label lblUserNameValue;
        private System.Windows.Forms.Label lblUserIDValue;
    }
}
