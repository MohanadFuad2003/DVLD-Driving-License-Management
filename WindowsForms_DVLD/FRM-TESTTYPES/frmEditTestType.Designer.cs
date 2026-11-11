namespace WindowsForms_DVLD.FRM_TESTTYPES
{
    partial class frmEditTestType
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblID = new System.Windows.Forms.Label();
            this.lblIDValue = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblFees = new System.Windows.Forms.Label();
            this.txtFees = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlLine = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // Header
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(610, 115);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblHint);
            this.pnlHeader.Controls.Add(this.pnlAccent);
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 19F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblHeader.Location = new System.Drawing.Point(28, 20);
            this.lblHeader.Text = "Update Test Type";
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblHint.Location = new System.Drawing.Point(31, 78);
            this.lblHint.Text = "Change the fields below and save your updates";
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAccent.Size = new System.Drawing.Size(610, 3);
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            // ID
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblID.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblID.Location = new System.Drawing.Point(45, 153);
            this.lblID.Text = "ID";
            this.lblIDValue.AutoSize = true;
            this.lblIDValue.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblIDValue.ForeColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.lblIDValue.Location = new System.Drawing.Point(190, 150);
            this.lblIDValue.Name = "lblIDValue";
            this.lblIDValue.Text = "—";
            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblTitle.Location = new System.Drawing.Point(45, 190);
            this.lblTitle.Text = "Title";
            this.txtTitle.Location = new System.Drawing.Point(190, 183);
            this.txtTitle.Size = new System.Drawing.Size(360, 29);
            this.txtTitle.MaxLength = 100;
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.TabIndex = 0;

            // Description
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblDescription.Location = new System.Drawing.Point(45, 233);
            this.lblDescription.Text = "Description";
            this.txtDescription.Location = new System.Drawing.Point(190, 230);
            this.txtDescription.Size = new System.Drawing.Size(360, 95);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.MaxLength = 500;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 1;

            // Fees
            this.lblFees.AutoSize = true;
            this.lblFees.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblFees.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblFees.Location = new System.Drawing.Point(45, 352);
            this.lblFees.Text = "Fees";
            this.txtFees.Location = new System.Drawing.Point(190, 345);
            this.txtFees.Size = new System.Drawing.Size(180, 29);
            this.txtFees.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFees.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFees.Name = "txtFees";
            this.txtFees.MaxLength = 16;
            this.txtFees.TabIndex = 2;
            // Footer
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Size = new System.Drawing.Size(610, 73);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.pnlLine);
            this.pnlLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLine.Size = new System.Drawing.Size(610, 1);
            this.pnlLine.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.btnClose.Location = new System.Drawing.Point(302, 15);
            this.btnClose.Size = new System.Drawing.Size(116, 40);
            this.btnClose.Text = "Close";
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 4;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnSave.Location = new System.Drawing.Point(434, 15);
            this.btnSave.Size = new System.Drawing.Size(116, 40);
            this.btnSave.Text = "Save";
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 3;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 490);
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.lblIDValue);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblFees);
            this.Controls.Add(this.txtFees);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnClose;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "frmEditTestType";
            this.Text = "Update Test Type";
            this.Load += new System.EventHandler(this.frmEditTestType_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblIDValue;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.TextBox txtFees;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Panel pnlLine;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}
