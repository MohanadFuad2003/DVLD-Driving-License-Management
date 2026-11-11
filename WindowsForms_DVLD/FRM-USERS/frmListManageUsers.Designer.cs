namespace WindowsForms_DVLD
{
    partial class frmListManageUsers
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picUserManageList = new System.Windows.Forms.PictureBox();
            this.lblUserManage = new System.Windows.Forms.Label();
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlGridArea = new System.Windows.Forms.Panel();
            this.dgvUserManage = new System.Windows.Forms.DataGridView();
            this.lblNoData = new System.Windows.Forms.Label();
            this.cmsUsers = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.sepUsersDanger = new System.Windows.Forms.ToolStripSeparator();
            this.detailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnAddNewUser = new System.Windows.Forms.Button();
            this.btnSearchUser = new System.Windows.Forms.Button();
            this.cmbFilterIsActive = new System.Windows.Forms.ComboBox();
            this.txtSearchUsers = new System.Windows.Forms.TextBox();
            this.cmbUsersFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterBy = new System.Windows.Forms.Label();
            this.pnlUserToolbarLine = new System.Windows.Forms.Panel();
            this.pnlUserFooterLine = new System.Windows.Forms.Panel();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserManageList)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.pnlGridArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserManage)).BeginInit();
            this.cmsUsers.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.picUserManageList);
            this.pnlHeader.Controls.Add(this.lblUserManage);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);
            this.pnlHeader.Controls.Add(this.lblPageDescription);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1146, 112);
            this.pnlHeader.TabIndex = 0;
            // 
            // picUserManageList
            // 
            this.picUserManageList.Image = global::WindowsForms_DVLD.Properties.Resources.UserImageLogoManage;
            this.picUserManageList.Location = new System.Drawing.Point(24, 18);
            this.picUserManageList.Name = "picUserManageList";
            this.picUserManageList.Size = new System.Drawing.Size(72, 72);
            this.picUserManageList.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUserManageList.TabIndex = 0;
            this.picUserManageList.TabStop = false;
            // 
            // lblUserManage
            // 
            this.lblUserManage.AutoSize = true;
            this.lblUserManage.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserManage.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblUserManage.Location = new System.Drawing.Point(112, 31);
            this.lblUserManage.Name = "lblUserManage";
            this.lblUserManage.Size = new System.Drawing.Size(239, 46);
            this.lblUserManage.TabIndex = 1;
            this.lblUserManage.Text = "Manage Users";
            // 
            // pnlHeaderAccent
            // 
            this.pnlHeaderAccent.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Location = new System.Drawing.Point(0, 109);
            this.pnlHeaderAccent.Name = "pnlHeaderAccent";
            this.pnlHeaderAccent.Size = new System.Drawing.Size(1146, 3);
            this.pnlHeaderAccent.TabIndex = 2;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.pnlBody.Controls.Add(this.pnlGridArea);
            this.pnlBody.Controls.Add(this.pnlFooter);
            this.pnlBody.Controls.Add(this.pnlToolbar);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 112);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1146, 528);
            this.pnlBody.TabIndex = 1;
            // 
            // pnlGridArea
            // 
            this.pnlGridArea.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.pnlGridArea.Controls.Add(this.dgvUserManage);
            this.pnlGridArea.Controls.Add(this.lblNoData);
            this.pnlGridArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridArea.Location = new System.Drawing.Point(0, 72);
            this.pnlGridArea.Name = "pnlGridArea";
            this.pnlGridArea.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            this.pnlGridArea.Size = new System.Drawing.Size(1146, 396);
            this.pnlGridArea.TabIndex = 1;
            // 
            // lblNoData
            // 
            this.lblNoData.BackColor = System.Drawing.Color.White;
            this.lblNoData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNoData.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblNoData.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblNoData.Name = "lblNoData";
            this.lblNoData.TabIndex = 6;
            this.lblNoData.Text = "No data found";
            this.lblNoData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoData.Visible = false;
            // 
            // dgvUserManage
            // 
            this.dgvUserManage.AllowUserToAddRows = false;
            this.dgvUserManage.AllowUserToDeleteRows = false;
            this.dgvUserManage.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(249, 252, 253);
            this.dgvUserManage.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUserManage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUserManage.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvUserManage.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUserManage.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(20, 50, 69);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(20, 50, 69);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUserManage.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUserManage.ColumnHeadersHeight = 46;
            this.dgvUserManage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUserManage.ContextMenuStrip = this.cmsUsers;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(211, 239, 235);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUserManage.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUserManage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUserManage.EnableHeadersVisualStyles = false;
            this.dgvUserManage.GridColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.dgvUserManage.Location = new System.Drawing.Point(20, 12);
            this.dgvUserManage.MultiSelect = false;
            this.dgvUserManage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUserManage.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.dgvUserManage.Name = "dgvUserManage";
            this.dgvUserManage.ReadOnly = true;
            this.dgvUserManage.RowHeadersVisible = false;
            this.dgvUserManage.RowHeadersWidth = 51;
            this.dgvUserManage.RowTemplate.Height = 40;
            this.dgvUserManage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUserManage.Size = new System.Drawing.Size(1106, 372);
            this.dgvUserManage.TabIndex = 0;
            // 
            // cmsUsers
            // 
            this.cmsUsers.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsUsers.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.detailsToolStripMenuItem,
            this.editUserToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.sepUsersDanger,
            this.deleteUserToolStripMenuItem});
            this.cmsUsers.BackColor = System.Drawing.Color.White;
            this.cmsUsers.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.cmsUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmsUsers.Name = "contextMenuStrip1";
            this.cmsUsers.Size = new System.Drawing.Size(215, 136);
            this.cmsUsers.Text = "cmsUsers";
            // 
            // 
            // sepUsersDanger
            // 
            this.sepUsersDanger.Name = "sepUsersDanger";
            this.sepUsersDanger.Size = new System.Drawing.Size(210, 6);
            // 
            // detailsToolStripMenuItem
            // 
            this.detailsToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.ShowDetailsIconPerson;
            this.detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            this.detailsToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.detailsToolStripMenuItem.Text = "Show Details";
            this.detailsToolStripMenuItem.Click += new System.EventHandler(this.detailsToolStripMenuItem_Click);
            // 
            // deleteUserToolStripMenuItem
            // 
            this.deleteUserToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.DeleteIcon;
            this.deleteUserToolStripMenuItem.Name = "deleteUserToolStripMenuItem";
            this.deleteUserToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.deleteUserToolStripMenuItem.Text = "Delete User";
            this.deleteUserToolStripMenuItem.Click += new System.EventHandler(this.deleteUserToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.ChangeImageLogo;
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // editUserToolStripMenuItem
            // 
            this.editUserToolStripMenuItem.Image = global::WindowsForms_DVLD.Properties.Resources.Blue_Document_with_Yellow_Pencil;
            this.editUserToolStripMenuItem.Name = "editUserToolStripMenuItem";
            this.editUserToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.editUserToolStripMenuItem.Text = "Edit User";
            this.editUserToolStripMenuItem.Click += new System.EventHandler(this.editUserToolStripMenuItem_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.lblRecordsCount);
            this.pnlFooter.Controls.Add(this.pnlUserFooterLine);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 468);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1146, 60);
            this.pnlFooter.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.btnClose.Location = new System.Drawing.Point(1009, 11);
            this.btnClose.FlatAppearance.BorderSize = 1;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 38);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblRecordsCount.Location = new System.Drawing.Point(20, 20);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(100, 21);
            this.lblRecordsCount.TabIndex = 0;
            this.lblRecordsCount.Text = "# Records: 0";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlToolbar.Controls.Add(this.btnAddNewUser);
            this.pnlToolbar.Controls.Add(this.btnSearchUser);
            this.pnlToolbar.Controls.Add(this.cmbFilterIsActive);
            this.pnlToolbar.Controls.Add(this.txtSearchUsers);
            this.pnlToolbar.Controls.Add(this.cmbUsersFilter);
            this.pnlToolbar.Controls.Add(this.lblFilterBy);
            this.pnlToolbar.Controls.Add(this.pnlUserToolbarLine);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1146, 72);
            this.pnlToolbar.TabIndex = 0;
            // 
            // btnAddNewUser
            // 
            this.btnAddNewUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddNewUser.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.btnAddNewUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewUser.FlatAppearance.BorderSize = 0;
            this.btnAddNewUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewUser.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewUser.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAddNewUser.Location = new System.Drawing.Point(979, 17);
            this.btnAddNewUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(9, 113, 111);
            this.btnAddNewUser.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(7, 96, 94);
            this.btnAddNewUser.Name = "btnAddNewUser";
            this.btnAddNewUser.Size = new System.Drawing.Size(147, 38);
            this.btnAddNewUser.TabIndex = 5;
            this.btnAddNewUser.Text = "+  Add User";
            this.btnAddNewUser.UseVisualStyleBackColor = false;
            this.btnAddNewUser.Click += new System.EventHandler(this.btnAddNewUser_Click);
            // 
            // btnSearchUser
            // 
            this.btnSearchUser.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.btnSearchUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchUser.Enabled = false;
            this.btnSearchUser.FlatAppearance.BorderSize = 0;
            this.btnSearchUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchUser.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchUser.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSearchUser.Location = new System.Drawing.Point(610, 20);
            this.btnSearchUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(9, 113, 111);
            this.btnSearchUser.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(7, 96, 94);
            this.btnSearchUser.Name = "btnSearchUser";
            this.btnSearchUser.Size = new System.Drawing.Size(105, 32);
            this.btnSearchUser.TabIndex = 4;
            this.btnSearchUser.Text = "Search";
            this.btnSearchUser.UseVisualStyleBackColor = false;
            this.btnSearchUser.Click += new System.EventHandler(this.btnSearchUser_Click);
            // 
            // cmbFilterIsActive
            // 
            this.cmbFilterIsActive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterIsActive.FormattingEnabled = true;
            this.cmbFilterIsActive.Items.AddRange(new object[] {
            "yes",
            "no"});
            this.cmbFilterIsActive.Location = new System.Drawing.Point(344, 22);
            this.cmbFilterIsActive.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbFilterIsActive.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.cmbFilterIsActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFilterIsActive.Name = "cmbFilterIsActive";
            this.cmbFilterIsActive.Size = new System.Drawing.Size(240, 28);
            this.cmbFilterIsActive.TabIndex = 3;
            this.cmbFilterIsActive.Visible = false;
            // 
            // txtSearchUsers
            // 
            this.txtSearchUsers.Enabled = false;
            this.txtSearchUsers.Location = new System.Drawing.Point(344, 22);
            this.txtSearchUsers.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtSearchUsers.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtSearchUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchUsers.Name = "txtSearchUsers";
            this.txtSearchUsers.Size = new System.Drawing.Size(240, 27);
            this.txtSearchUsers.TabIndex = 2;
            this.txtSearchUsers.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearchUsers_KeyPress);
            // 
            // cmbUsersFilter
            // 
            this.cmbUsersFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsersFilter.FormattingEnabled = true;
            this.cmbUsersFilter.Items.AddRange(new object[] {
            "None",
            "User ID",
            "Person ID",
            "Full Name",
            "UserName",
            "IsActive"});
            this.cmbUsersFilter.Location = new System.Drawing.Point(137, 22);
            this.cmbUsersFilter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbUsersFilter.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.cmbUsersFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbUsersFilter.Name = "cmbUsersFilter";
            this.cmbUsersFilter.Size = new System.Drawing.Size(181, 28);
            this.cmbUsersFilter.TabIndex = 1;
            this.cmbUsersFilter.SelectedIndexChanged += new System.EventHandler(this.cmbUsersFilter_SelectedIndexChanged);
            // 
            // lblFilterBy
            // 
            this.lblFilterBy.AutoSize = true;
            this.lblFilterBy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterBy.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblFilterBy.Location = new System.Drawing.Point(20, 24);
            this.lblFilterBy.Name = "lblFilterBy";
            this.lblFilterBy.Size = new System.Drawing.Size(73, 21);
            this.lblFilterBy.TabIndex = 0;
            this.lblFilterBy.Text = "Filter By:";
            // 
            // 
            // pnlUserToolbarLine
            // 
            this.pnlUserToolbarLine.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlUserToolbarLine.Location = new System.Drawing.Point(20, 71);
            this.pnlUserToolbarLine.Name = "pnlUserToolbarLine";
            this.pnlUserToolbarLine.Size = new System.Drawing.Size(1106, 1);
            this.pnlUserToolbarLine.TabIndex = 0;
            // 
            // pnlUserFooterLine
            // 
            this.pnlUserFooterLine.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlUserFooterLine.Location = new System.Drawing.Point(20, 0);
            this.pnlUserFooterLine.Name = "pnlUserFooterLine";
            this.pnlUserFooterLine.Size = new System.Drawing.Size(1106, 1);
            this.pnlUserFooterLine.TabIndex = 0;
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.AutoSize = false;
            this.lblPageDescription.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblPageDescription.Location = new System.Drawing.Point(115, 82);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Size = new System.Drawing.Size(530, 21);
            this.lblPageDescription.TabIndex = 0;
            this.lblPageDescription.Text = "USER DIRECTORY   /   Accounts and access management";
            // frmListManageUsers
            // 
            this.AcceptButton = this.btnSearchUser;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1146, 640);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmListManageUsers";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Users";
            this.Load += new System.EventHandler(this.frmListManageUsers_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserManageList)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlGridArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserManage)).EndInit();
            this.cmsUsers.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStripSeparator sepUsersDanger;

        private System.Windows.Forms.Label lblPageDescription;

        private System.Windows.Forms.Panel pnlUserFooterLine;

        private System.Windows.Forms.Panel pnlUserToolbarLine;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picUserManageList;
        private System.Windows.Forms.Label lblUserManage;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlGridArea;
        private System.Windows.Forms.DataGridView dgvUserManage;
        private System.Windows.Forms.Label lblNoData;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Button btnAddNewUser;
        private System.Windows.Forms.Button btnSearchUser;
        private System.Windows.Forms.ComboBox cmbFilterIsActive;
        private System.Windows.Forms.TextBox txtSearchUsers;
        private System.Windows.Forms.ComboBox cmbUsersFilter;
        private System.Windows.Forms.Label lblFilterBy;
        private System.Windows.Forms.ContextMenuStrip cmsUsers;
        private System.Windows.Forms.ToolStripMenuItem detailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editUserToolStripMenuItem;
    }
}
