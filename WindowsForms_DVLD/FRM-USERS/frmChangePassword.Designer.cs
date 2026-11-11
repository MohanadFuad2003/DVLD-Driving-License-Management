namespace WindowsForms_DVLD
{
    partial class frmChangePassword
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
            this.grpPasswordInformation = new System.Windows.Forms.GroupBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.EpChangePassword = new System.Windows.Forms.ErrorProvider(this.components);
            this.ctrlUserDetails1 = new WindowsForms_DVLD.UserControls.ctrlUserDetails();
            this.pnlPasswordSectionDivider = new System.Windows.Forms.Panel();
            this.pnlChangePageDivider = new System.Windows.Forms.Panel();
            this.grpPasswordInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EpChangePassword)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPasswordInformation
            // 
            this.grpPasswordInformation.BackColor = System.Drawing.Color.White;
            this.grpPasswordInformation.Controls.Add(this.txtConfirmPassword);
            this.grpPasswordInformation.Controls.Add(this.txtNewPassword);
            this.grpPasswordInformation.Controls.Add(this.txtCurrentPassword);
            this.grpPasswordInformation.Controls.Add(this.lblConfirmPassword);
            this.grpPasswordInformation.Controls.Add(this.lblNewPassword);
            this.grpPasswordInformation.Controls.Add(this.lblCurrentPassword);
            this.grpPasswordInformation.Controls.Add(this.pnlPasswordSectionDivider);
            this.grpPasswordInformation.Controls.Add(this.pnlChangePageDivider);
            this.grpPasswordInformation.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPasswordInformation.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.grpPasswordInformation.Location = new System.Drawing.Point(32, 520);
            this.grpPasswordInformation.Name = "grpPasswordInformation";
            this.grpPasswordInformation.Size = new System.Drawing.Size(876, 135);
            this.grpPasswordInformation.TabIndex = 1;
            this.grpPasswordInformation.TabStop = false;
            this.grpPasswordInformation.Text = "Password Information";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmPassword.Location = new System.Drawing.Point(220, 94);
            this.txtConfirmPassword.MaxLength = 20;
            this.txtConfirmPassword.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(285, 29);
            this.txtConfirmPassword.TabIndex = 2;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtConfirmPassword_Validating);
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPassword.Location = new System.Drawing.Point(220, 61);
            this.txtNewPassword.MaxLength = 20;
            this.txtNewPassword.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtNewPassword.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(285, 29);
            this.txtNewPassword.TabIndex = 1;
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtNewPassword_Validating);
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentPassword.Location = new System.Drawing.Point(220, 28);
            this.txtCurrentPassword.MaxLength = 20;
            this.txtCurrentPassword.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(285, 29);
            this.txtCurrentPassword.TabIndex = 0;
            this.txtCurrentPassword.UseSystemPasswordChar = true;
            this.txtCurrentPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtCurrentPassword_Validating);
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmPassword.Location = new System.Drawing.Point(53, 97);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(146, 21);
            this.lblConfirmPassword.TabIndex = 5;
            this.lblConfirmPassword.Text = "Confirm Password:";
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPassword.Location = new System.Drawing.Point(53, 64);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(120, 21);
            this.lblNewPassword.TabIndex = 4;
            this.lblNewPassword.Text = "New Password:";
            // 
            // lblCurrentPassword
            // 
            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentPassword.Location = new System.Drawing.Point(53, 31);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Size = new System.Drawing.Size(142, 21);
            this.lblCurrentPassword.TabIndex = 3;
            this.lblCurrentPassword.Text = "Current Password:";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSave.Location = new System.Drawing.Point(830, 669);
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(9, 113, 111);
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(7, 96, 94);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 40);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnClose.CausesValidation = false;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.btnClose.Location = new System.Drawing.Point(686, 669);
            this.btnClose.FlatAppearance.BorderSize = 1;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 40);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // EpChangePassword
            // 
            this.EpChangePassword.ContainerControl = this;
            // 
            // 
            // pnlPasswordSectionDivider
            // 
            this.pnlPasswordSectionDivider.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPasswordSectionDivider.Location = new System.Drawing.Point(198, 24);
            this.pnlPasswordSectionDivider.Name = "pnlPasswordSectionDivider";
            this.pnlPasswordSectionDivider.Size = new System.Drawing.Size(1, 93);
            this.pnlPasswordSectionDivider.TabIndex = 0;
            // 
            // pnlChangePageDivider
            // 
            this.pnlChangePageDivider.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlChangePageDivider.Location = new System.Drawing.Point(18, 120);
            this.pnlChangePageDivider.Name = "pnlChangePageDivider";
            this.pnlChangePageDivider.Size = new System.Drawing.Size(835, 1);
            this.pnlChangePageDivider.TabIndex = 0;
            // ctrlUserDetails1
            // 
            this.ctrlUserDetails1.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.ctrlUserDetails1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlUserDetails1.Location = new System.Drawing.Point(20, 18);
            this.ctrlUserDetails1.Name = "ctrlUserDetails1";
            this.ctrlUserDetails1.Size = new System.Drawing.Size(940, 490);
            this.ctrlUserDetails1.TabIndex = 0;
            // 
            // frmChangePassword
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnClose;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.ClientSize = new System.Drawing.Size(980, 728);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpPasswordInformation);
            this.Controls.Add(this.ctrlUserDetails1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChangePassword";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Change Password";
            this.Load += new System.EventHandler(this.frmChangePassword_Load);
            this.grpPasswordInformation.ResumeLayout(false);
            this.grpPasswordInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EpChangePassword)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlChangePageDivider;

        private System.Windows.Forms.Panel pnlPasswordSectionDivider;

        private UserControls.ctrlUserDetails ctrlUserDetails1;
        private System.Windows.Forms.GroupBox grpPasswordInformation;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ErrorProvider EpChangePassword;
    }
}
