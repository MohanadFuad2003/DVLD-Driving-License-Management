namespace WindowsForms_DVLD.UserControls
{
    partial class ctrlPersonDetailsWithFilter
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
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.lblSearchHint = new System.Windows.Forms.Label();
            this.btnAddNewPerson = new System.Windows.Forms.Button();
            this.btnFindPerson = new System.Windows.Forms.Button();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cmbFindBy = new System.Windows.Forms.ComboBox();
            this.lblFindBy = new System.Windows.Forms.Label();
            this.ctrlPersonDetails1 = new WindowsForms_DVLD.UserControls.ctrlPersonDetails();
            this.pnlSearchDivider = new System.Windows.Forms.Panel();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFilter
            // 
            this.grpFilter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.grpFilter.Controls.Add(this.lblSearchHint);
            this.grpFilter.Controls.Add(this.btnAddNewPerson);
            this.grpFilter.Controls.Add(this.btnFindPerson);
            this.grpFilter.Controls.Add(this.txtFilterValue);
            this.grpFilter.Controls.Add(this.cmbFindBy);
            this.grpFilter.Controls.Add(this.lblFindBy);
            this.grpFilter.Controls.Add(this.pnlSearchDivider);
            this.grpFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilter.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(900, 105);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Filter";
            // 
            // lblSearchHint
            // 
            this.lblSearchHint.AutoSize = true;
            this.lblSearchHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchHint.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblSearchHint.Location = new System.Drawing.Point(108, 76);
            this.lblSearchHint.Name = "lblSearchHint";
            this.lblSearchHint.Size = new System.Drawing.Size(242, 19);
            this.lblSearchHint.TabIndex = 5;
            this.lblSearchHint.Text = "Search for a person before continuing.";
            // 
            // btnAddNewPerson
            // 
            this.btnAddNewPerson.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAddNewPerson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewPerson.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.btnAddNewPerson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewPerson.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewPerson.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.btnAddNewPerson.Location = new System.Drawing.Point(731, 34);
            this.btnAddNewPerson.FlatAppearance.BorderSize = 1;
            this.btnAddNewPerson.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.btnAddNewPerson.Name = "btnAddNewPerson";
            this.btnAddNewPerson.Size = new System.Drawing.Size(145, 38);
            this.btnAddNewPerson.TabIndex = 4;
            this.btnAddNewPerson.Text = "Add New Person";
            this.btnAddNewPerson.UseVisualStyleBackColor = false;
            this.btnAddNewPerson.Click += new System.EventHandler(this.btnAddNewPerson_Click);
            // 
            // btnFindPerson
            // 
            this.btnFindPerson.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.btnFindPerson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFindPerson.FlatAppearance.BorderSize = 0;
            this.btnFindPerson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindPerson.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindPerson.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnFindPerson.Location = new System.Drawing.Point(620, 34);
            this.btnFindPerson.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(9, 113, 111);
            this.btnFindPerson.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(7, 96, 94);
            this.btnFindPerson.Name = "btnFindPerson";
            this.btnFindPerson.Size = new System.Drawing.Size(100, 38);
            this.btnFindPerson.TabIndex = 3;
            this.btnFindPerson.Text = "Find";
            this.btnFindPerson.UseVisualStyleBackColor = false;
            this.btnFindPerson.Click += new System.EventHandler(this.btnFindPerson_Click);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilterValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilterValue.Location = new System.Drawing.Point(316, 39);
            this.txtFilterValue.MaxLength = 20;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtFilterValue.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(289, 29);
            this.txtFilterValue.TabIndex = 2;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cmbFindBy
            // 
            this.cmbFindBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFindBy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFindBy.FormattingEnabled = true;
            this.cmbFindBy.Items.AddRange(new object[] {
            "Person ID",
            "National No"});
            this.cmbFindBy.Location = new System.Drawing.Point(108, 39);
            this.cmbFindBy.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbFindBy.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.cmbFindBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFindBy.Name = "cmbFindBy";
            this.cmbFindBy.Size = new System.Drawing.Size(192, 29);
            this.cmbFindBy.TabIndex = 1;
            this.cmbFindBy.SelectedIndexChanged += new System.EventHandler(this.cmbFindBy_SelectedIndexChanged);
            // 
            // lblFindBy
            // 
            this.lblFindBy.AutoSize = true;
            this.lblFindBy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFindBy.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblFindBy.Location = new System.Drawing.Point(24, 42);
            this.lblFindBy.Name = "lblFindBy";
            this.lblFindBy.Size = new System.Drawing.Size(67, 21);
            this.lblFindBy.TabIndex = 0;
            this.lblFindBy.Text = "Find By:";
            // 
            // 
            // pnlSearchDivider
            // 
            this.pnlSearchDivider.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlSearchDivider.Location = new System.Drawing.Point(108, 74);
            this.pnlSearchDivider.Name = "pnlSearchDivider";
            this.pnlSearchDivider.Size = new System.Drawing.Size(505, 1);
            this.pnlSearchDivider.TabIndex = 0;
            // ctrlPersonDetails1
            // 
            this.ctrlPersonDetails1.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.ctrlPersonDetails1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlPersonDetails1.Location = new System.Drawing.Point(12, 130);
            this.ctrlPersonDetails1.Name = "ctrlPersonDetails1";
            this.ctrlPersonDetails1.Size = new System.Drawing.Size(900, 350);
            this.ctrlPersonDetails1.TabIndex = 1;
            // 
            // ctrlPersonDetailsWithFilter
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.Controls.Add(this.ctrlPersonDetails1);
            this.Controls.Add(this.grpFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ctrlPersonDetailsWithFilter";
            this.Size = new System.Drawing.Size(924, 492);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSearchDivider;

        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.Label lblFindBy;
        private System.Windows.Forms.ComboBox cmbFindBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Button btnFindPerson;
        private System.Windows.Forms.Button btnAddNewPerson;
        private System.Windows.Forms.Label lblSearchHint;
        private ctrlPersonDetails ctrlPersonDetails1;
    }
}
