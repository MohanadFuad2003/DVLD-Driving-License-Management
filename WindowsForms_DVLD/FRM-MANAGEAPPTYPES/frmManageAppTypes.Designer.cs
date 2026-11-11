namespace WindowsForms_DVLD.FRM_MANAGEAPPTYPES
{
    partial class frmManageAppTypes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmsApplicationTypes = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editApplicationTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlGridArea = new System.Windows.Forms.Panel();
            this.dgvManageTypes = new System.Windows.Forms.DataGridView();
            this.lblNoData = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooterLine = new System.Windows.Forms.Panel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblSection = new System.Windows.Forms.Label();
            this.lblSectionHint = new System.Windows.Forms.Label();
            this.pnlToolbarLine = new System.Windows.Forms.Panel();
            this.cmsApplicationTypes.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.pnlGridArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageTypes)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmsApplicationTypes
            // 
            this.cmsApplicationTypes.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsApplicationTypes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editApplicationTypeToolStripMenuItem});
            this.cmsApplicationTypes.Name = "cmsApplicationTypes";
            this.cmsApplicationTypes.Size = new System.Drawing.Size(109, 30);
            // 
            // editApplicationTypeToolStripMenuItem
            // 
            this.editApplicationTypeToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.Blue_Document_with_Yellow_Pencil;
            this.editApplicationTypeToolStripMenuItem.Name = "editApplicationTypeToolStripMenuItem";
            this.editApplicationTypeToolStripMenuItem.Size = new System.Drawing.Size(108, 26);
            this.editApplicationTypeToolStripMenuItem.Text = "Edit";
            this.editApplicationTypeToolStripMenuItem.Click += new System.EventHandler(this.editApplicationTypeToolStripMenuItem_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.pictureBox1);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblPageDescription);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1060, 116);
            this.pnlHeader.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsForms_DVLD.Properties.Resources.ManageTypes;
            this.pictureBox1.Location = new System.Drawing.Point(10, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(115, 95);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.lblTitle.Location = new System.Drawing.Point(131, 23);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(426, 46);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Manage Application Types";
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.AutoSize = true;
            this.lblPageDescription.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(124)))), ((int)(((byte)(136)))));
            this.lblPageDescription.Location = new System.Drawing.Point(135, 78);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Size = new System.Drawing.Size(342, 20);
            this.lblPageDescription.TabIndex = 2;
            this.lblPageDescription.Text = "APPLICATION SERVICES   /   Types and current fees";
            // 
            // pnlHeaderAccent
            // 
            this.pnlHeaderAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Location = new System.Drawing.Point(0, 113);
            this.pnlHeaderAccent.Name = "pnlHeaderAccent";
            this.pnlHeaderAccent.Size = new System.Drawing.Size(1060, 3);
            this.pnlHeaderAccent.TabIndex = 3;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.pnlBody.Controls.Add(this.pnlGridArea);
            this.pnlBody.Controls.Add(this.pnlFooter);
            this.pnlBody.Controls.Add(this.pnlToolbar);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 116);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1060, 534);
            this.pnlBody.TabIndex = 1;
            // 
            // pnlGridArea
            // 
            this.pnlGridArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.pnlGridArea.Controls.Add(this.dgvManageTypes);
            this.pnlGridArea.Controls.Add(this.lblNoData);
            this.pnlGridArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridArea.Location = new System.Drawing.Point(0, 72);
            this.pnlGridArea.Name = "pnlGridArea";
            this.pnlGridArea.Padding = new System.Windows.Forms.Padding(22, 16, 22, 16);
            this.pnlGridArea.Size = new System.Drawing.Size(1060, 400);
            this.pnlGridArea.TabIndex = 1;
            // 
            // dgvManageTypes
            // 
            this.dgvManageTypes.AllowUserToAddRows = false;
            this.dgvManageTypes.AllowUserToDeleteRows = false;
            this.dgvManageTypes.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.dgvManageTypes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvManageTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvManageTypes.BackgroundColor = System.Drawing.Color.White;
            this.dgvManageTypes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvManageTypes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvManageTypes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvManageTypes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvManageTypes.ColumnHeadersHeight = 48;
            this.dgvManageTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvManageTypes.ContextMenuStrip = this.cmsApplicationTypes;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(74)))), ((int)(((byte)(88)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(239)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvManageTypes.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvManageTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvManageTypes.EnableHeadersVisualStyles = false;
            this.dgvManageTypes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(232)))));
            this.dgvManageTypes.Location = new System.Drawing.Point(22, 16);
            this.dgvManageTypes.MultiSelect = false;
            this.dgvManageTypes.Name = "dgvManageTypes";
            this.dgvManageTypes.ReadOnly = true;
            this.dgvManageTypes.RowHeadersVisible = false;
            this.dgvManageTypes.RowHeadersWidth = 51;
            this.dgvManageTypes.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.dgvManageTypes.RowTemplate.Height = 42;
            this.dgvManageTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvManageTypes.Size = new System.Drawing.Size(1016, 368);
            this.dgvManageTypes.TabIndex = 0;
            // 
            // lblNoData
            // 
            this.lblNoData.BackColor = System.Drawing.Color.White;
            this.lblNoData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNoData.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblNoData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(124)))), ((int)(((byte)(136)))));
            this.lblNoData.Location = new System.Drawing.Point(22, 16);
            this.lblNoData.Name = "lblNoData";
            this.lblNoData.Size = new System.Drawing.Size(1016, 368);
            this.lblNoData.TabIndex = 1;
            this.lblNoData.Text = "No data found";
            this.lblNoData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoData.Visible = false;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.lblRecordsCount);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.pnlFooterLine);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 472);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1060, 62);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(124)))), ((int)(((byte)(136)))));
            this.lblRecordsCount.Location = new System.Drawing.Point(24, 21);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(100, 21);
            this.lblRecordsCount.TabIndex = 0;
            this.lblRecordsCount.Text = "# Records: 0";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(232)))));
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.btnClose.Location = new System.Drawing.Point(917, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 38);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlFooterLine
            // 
            this.pnlFooterLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(232)))));
            this.pnlFooterLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFooterLine.Location = new System.Drawing.Point(0, 0);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(1060, 1);
            this.pnlFooterLine.TabIndex = 2;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.lblSection);
            this.pnlToolbar.Controls.Add(this.lblSectionHint);
            this.pnlToolbar.Controls.Add(this.pnlToolbarLine);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1060, 72);
            this.pnlToolbar.TabIndex = 0;
            // 
            // lblSection
            // 
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.lblSection.Location = new System.Drawing.Point(24, 11);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(142, 23);
            this.lblSection.TabIndex = 0;
            this.lblSection.Text = "Application types";
            // 
            // lblSectionHint
            // 
            this.lblSectionHint.AutoSize = true;
            this.lblSectionHint.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblSectionHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(124)))), ((int)(((byte)(136)))));
            this.lblSectionHint.Location = new System.Drawing.Point(24, 38);
            this.lblSectionHint.Name = "lblSectionHint";
            this.lblSectionHint.Size = new System.Drawing.Size(296, 20);
            this.lblSectionHint.TabIndex = 1;
            this.lblSectionHint.Text = "Available services and their configured fees";
            // 
            // pnlToolbarLine
            // 
            this.pnlToolbarLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(232)))));
            this.pnlToolbarLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlToolbarLine.Location = new System.Drawing.Point(0, 71);
            this.pnlToolbarLine.Name = "pnlToolbarLine";
            this.pnlToolbarLine.Size = new System.Drawing.Size(1060, 1);
            this.pnlToolbarLine.TabIndex = 2;
            // 
            // frmManageAppTypes
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1060, 650);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmManageAppTypes";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Application Types";
            this.Load += new System.EventHandler(this.frmManageAppTypes_Load);
            this.cmsApplicationTypes.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlGridArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageTypes)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.ContextMenuStrip cmsApplicationTypes;
        private System.Windows.Forms.ToolStripMenuItem editApplicationTypeToolStripMenuItem;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPageDescription;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlGridArea;
        private System.Windows.Forms.DataGridView dgvManageTypes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApplicationTypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApplicationTypeTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApplicationFees;
        private System.Windows.Forms.Label lblNoData;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Label lblSectionHint;
        private System.Windows.Forms.Panel pnlToolbarLine;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooterLine;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
